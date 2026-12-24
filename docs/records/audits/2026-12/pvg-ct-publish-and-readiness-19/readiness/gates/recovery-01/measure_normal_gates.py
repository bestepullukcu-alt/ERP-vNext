import concurrent.futures
import datetime
import hashlib
import json
from pathlib import Path
import subprocess
import sys

ROOT = Path(r'C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git')
OUT = Path(__file__).resolve().parent
SOURCE = 'a556c652c9c96920897f42ac528d4206d4aa371f'
PYTHON = sys.executable

def now():
    return datetime.datetime.now(datetime.timezone.utc).isoformat()

def git(*args):
    p = subprocess.run(['git', '-C', str(ROOT), *args], capture_output=True)
    if p.returncode:
        raise RuntimeError(p.stderr.decode('utf-8', 'replace'))
    return p.stdout

def sha(b):
    return hashlib.sha256(b).hexdigest()

def save(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

def snapshot():
    return {'at_utc': now(), 'head': git('rev-parse', 'HEAD').decode().strip(),
            'branch': git('branch', '--show-current').decode().strip(),
            'origin_main': git('rev-parse', 'origin/main').decode().strip(),
            'status_porcelain': git('status', '--porcelain').decode(),
            'queue_working_sha256': sha((ROOT/'execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv').read_bytes()),
            'registry_working_sha256': sha((ROOT/'execution/delivery/ct-queue-registry.tsv').read_bytes())}

def measure(name, args):
    before = snapshot()
    if before['head'] != SOURCE or before['status_porcelain']:
        raise RuntimeError('Unexpected source/tree before gate; stop')
    command = [PYTHON, '-B', '-X', 'utf8', *args]
    start = now()
    p = subprocess.run(command, cwd=ROOT, capture_output=True)
    end = now()
    after = snapshot()
    (OUT/(name+'.stdout.txt')).write_bytes(p.stdout)
    (OUT/(name+'.stderr.txt')).write_bytes(p.stderr)
    record = {'schema': 'pvg-readiness-normal-gate-v1', 'name': name, 'source_commit': SOURCE,
              'argv': command, 'cwd': str(ROOT), 'started_at_utc': start, 'ended_at_utc': end,
              'actual_exit': p.returncode, 'before': before, 'after': after,
              'source_and_clean_unchanged': before['head'] == after['head'] == SOURCE and not after['status_porcelain'],
              'stdout': {'path': name+'.stdout.txt', 'sha256': sha(p.stdout), 'bytes': len(p.stdout)},
              'stderr': {'path': name+'.stderr.txt', 'sha256': sha(p.stderr), 'bytes': len(p.stderr)}}
    save(OUT/(name+'.json'), record)
    print(json.dumps({'name': name, 'actual_exit': p.returncode, 'stdout_bytes': len(p.stdout),
                      'stderr_bytes': len(p.stderr), 'source_clean': record['source_and_clean_unchanged']}), flush=True)
    if not record['source_and_clean_unchanged']:
        raise RuntimeError('Unexpected source/tree after gate; stop')
    return record

before = snapshot()
save(OUT/'INITIAL-SNAPSHOT.json', before)
if before['head'] != SOURCE or before['status_porcelain']:
    raise RuntimeError('Source/tree mismatch')
packs = [('mod0231','execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md'),
         ('mod0232','execution/domains/pharmacovigilance/module-packs/MOD-0232-meddra-coding.md')]
records = []
for name, pack in packs:
    records.append(measure(name+'-card', ['scripts/pack_approval.py','card',pack,'--ref',SOURCE,'--deferred']))
with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
    futures = [pool.submit(measure, name+'-check', ['scripts/pack_approval.py','check',pack,'--ref',SOURCE,'--deferred'])
               for name, pack in packs]
    for future in futures:
        records.append(future.result())
for name, wp in [('mod0231','PVG-M1-04'), ('mod0232','PVG-M1-05')]:
    records.append(measure(name+'-require', ['scripts/ct_queue.py','require',wp,'--queue','pvg','--in-force']))
save(OUT/'FINAL-SNAPSHOT.json', snapshot())
manifest = {'source_commit': SOURCE, 'actual_execution': 'six read-only normal commands; no prompt draft',
            'commands': [{'name': r['name'], 'actual_exit': r['actual_exit'], 'record': r['name']+'.json'} for r in records],
            'files': [{'path': p.name, 'sha256': sha(p.read_bytes()), 'bytes': p.stat().st_size}
                      for p in sorted(OUT.iterdir()) if p.is_file() and p.name != 'MANIFEST.json']}
save(OUT/'MANIFEST.json', manifest)
