"""CT-owned runner: preserves commands, source identity and actual xUnit outcomes."""
import argparse
import hashlib
import json
from pathlib import Path
import subprocess
import xml.etree.ElementTree as ET

p = argparse.ArgumentParser()
p.add_argument('--repo', required=True)
p.add_argument('--out', required=True)
p.add_argument('--expect', choices=['red', 'green'], required=True)
p.add_argument('--filter', default='FullyQualifiedName~DocsPathGuardTests')
a = p.parse_args()
root = Path(a.repo).resolve()
out = Path(a.out).resolve()
out.mkdir(parents=True, exist_ok=False)
guard = root / 'tests/architecture/TenantArchitecture.ArchitectureTests/DocsPathGuardTests.cs'
project = 'tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj'
sha = hashlib.sha256(guard.read_bytes()).hexdigest()
head = subprocess.check_output(['git', '-C', str(root), 'rev-parse', 'HEAD'], text=True).strip()
cmd = ['dotnet', 'test', project, '-c', 'Release', '--filter', a.filter,
       '--logger', 'trx;LogFileName=guard.trx', '--results-directory', str(out)]
r = subprocess.run(cmd, cwd=root, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
(out / 'dotnet.log').write_bytes(r.stdout)
ns = {'t': 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
trx = out / 'guard.trx'
cases = []
if trx.is_file():
    xml = ET.parse(trx)
    for case in xml.findall('.//t:UnitTestResult', ns):
        cases.append({'name': case.get('testName'), 'outcome': case.get('outcome'),
                      'message': case.findtext('.//t:Message', '', ns)})
failed = [c for c in cases if c['outcome'] == 'Failed']
if a.expect == 'red':
    valid = (r.returncode != 0 and len(failed) == 1
             and 'NoCodeFilePointsIntoDocsOutsideTheFiveFolders' in failed[0]['name']
             and 'SAP_S4HANA_ON-PREMISE' in failed[0]['message']
             and 'M1-05-SOURCES.json:338' in failed[0]['message']
             and 'M1-05-SOURCES.json:344' in failed[0]['message'])
else:
    valid = r.returncode == 0 and bool(cases) and all(c['outcome'] == 'Passed' for c in cases)
record = {'head': head, 'guard_sha256': sha, 'command': cmd, 'exit_code': r.returncode,
          'expected': a.expect, 'verified': valid, 'total': len(cases),
          'passed': sum(c['outcome'] == 'Passed' for c in cases), 'failed': len(failed),
          'cases': cases}
(out / 'record.json').write_text(json.dumps(record, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
print(json.dumps({k: record[k] for k in ['head', 'guard_sha256', 'exit_code', 'expected', 'verified', 'total', 'passed', 'failed']}))
raise SystemExit(0 if valid else 1)
