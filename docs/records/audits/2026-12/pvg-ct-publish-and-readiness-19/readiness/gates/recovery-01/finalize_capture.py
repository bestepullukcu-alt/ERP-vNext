import datetime,hashlib,json,subprocess
from pathlib import Path
G=Path(__file__).resolve().parent
R=Path('C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git')
S='a556c652c9c96920897f42ac528d4206d4aa371f'
def save(name,data):
    (G/name).write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
def git(*args):
    return subprocess.run(['git','-C',str(R),*args],capture_output=True,check=True).stdout
def sha(b):return hashlib.sha256(b).hexdigest()
now=datetime.datetime.now(datetime.timezone.utc).isoformat()
save('CONTROLLER-STOP.json',{'recorded_at_utc':now,'root_plan_change':'fail fast after prerequisite/history GitHub lookup missing; stop own unfinished read-only measurement, no second require',
 'session_id':96571,'controller_action':'write_stdin Ctrl-C','controller_response':{'chunk_id':'f0241d','wall_time_seconds':0.0089944,'exit_code':1,'original_token_count':0,'output':''},
 'target_gate_actual_exit':None,'target_gate_result':'unknown; stdout/stderr completion not captured; not timeout or gate1',
 'post_stop_process_check':{'method':'elevated read-only Win32_Process CIM matching own helper path or python ct_queue.py','actual_exit':0,'matching_python_processes':0,'only_result':'query pwsh process28684; no helper/ct_queue python','stop_process_used':False}})
for module,wp,status in [('mod0231','PVG-M1-04','ROOT-STOPPED-INCOMPLETE'),('mod0232','PVG-M1-05','NOT-RUN')]:
    save(module+'-require.json',{'name':module+'-require','source_commit':S,'status':status,'actual_exit':None,
       'gate_verdict':None,'argv_plan':['python','-B','-X','utf8','scripts/ct_queue.py','require',wp,'--queue','pvg','--in-force'],
       'cwd':str(R),'started_at_utc':None,'ended_at_utc':None,'stdout':None,'stderr':None,
       'reason':'Root prerequisite fail-fast plan change; first require started but final outputs/exit were not captured' if module=='mod0231' else 'Root stopped plan before second require started'})
snapshot={'at_utc':now,'head':git('rev-parse','HEAD').decode().strip(),'origin_main':git('rev-parse','origin/main').decode().strip(),'branch':git('branch','--show-current').decode().strip(),'status_porcelain':git('status','--porcelain').decode(),
 'queue_working_sha256':sha((R/'execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv').read_bytes()),'registry_working_sha256':sha((R/'execution/delivery/ct-queue-registry.tsv').read_bytes())}
assert snapshot['head']==S and not snapshot['status_porcelain']
save('FINAL-SNAPSHOT.json',snapshot)
commands=[]
for module in ['mod0231','mod0232']:
 for action in ['card','check','require']:
    name=module+'-'+action;r=json.loads((G/(name+'.json')).read_text('utf-8'))
    commands.append({'name':name,'actual_exit':r['actual_exit'],'status':r.get('status','COMPLETED'),'record':name+'.json'})
save('MANIFEST.json',{'source_commit':S,'plan':'six normal read-only commands initially authorized; Root narrowed plan after prerequisite failure',
 'actual_execution':'four recovery commands completed; first require Root-stopped incomplete; second require not run; no prompt draft',
 'commands':commands,'files':[{'path':p.name,'sha256':sha(p.read_bytes()),'bytes':p.stat().st_size} for p in sorted(G.iterdir()) if p.is_file() and p.name!='MANIFEST.json']})
print(json.dumps({'complete':4,'root_stopped_incomplete':1,'not_run':1,'head':snapshot['head'],'clean':not snapshot['status_porcelain']}))
