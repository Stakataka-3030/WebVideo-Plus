import hashlib,json,os,pathlib,re,subprocess,zipfile
R=os.environ['GITHUB_REPOSITORY']
assert R=='Stakataka-3030/WebVideo-Plus'
P=pathlib.Path('verified-release')
P.mkdir(exist_ok=True)
D=json.loads(pathlib.Path('release-plan.json').read_text())
def run(*a):return subprocess.check_output(a,text=True).strip()
def api(route):return json.loads(run('gh','api',f'repos/{R}/{route}'))
def git(*a):return run('git',*a)
def sha(p):return hashlib.file_digest(p.open('rb'),'sha256').hexdigest()
# Verify the precise accepted runs before any git/release mutations.
import time
deadline=time.monotonic()+40*60
waiting={x['run']:x for x in D}
while waiting:
 for runid,row in list(waiting.items()):
  exact=api(f'actions/runs/{runid}')
  assert exact['head_sha']==row['commit'] and exact['head_branch']==row['candidate']
  if exact['status']=='completed':
   assert exact['conclusion']=='success',(runid,exact['conclusion'])
   del waiting[runid]
 assert time.monotonic()<deadline,waiting
 if waiting:time.sleep(25)
remotes={l.split('\t')[1]:l.split('\t')[0] for l in git('ls-remote','origin').splitlines()}
for p in D:
 v,commit,runid,tag,branch,candidate,base,asset,note=p['version'],p['commit'],p['run'],p['tag'],p['branch'],p['candidate'],p['base'],p['asset'],p['notes']
 assert re.fullmatch('[a-f0-9]{40}',commit) and re.fullmatch('[a-f0-9]{40}',base)
 assert remotes['refs/heads/'+candidate]==commit
 assert remotes['refs/heads/'+branch] in (base,commit)
 assert remotes.get('refs/tags/'+tag,commit)==commit
 assert git('rev-parse',commit+'^')==base
 cur=api(f'actions/runs/{runid}')
 assert cur['head_sha']==commit and cur['head_branch']==candidate and cur['conclusion']=='success' and cur['path'].split('@')[0]=='.github/workflows/native-smoke.yml',cur
 jobnames=api(f'actions/runs/{runid}/jobs')['jobs']
 assert len(jobnames)==1 and jobnames[0]['conclusion']=='success'
 expected_steps=p['steps']
 found={s['name']:s['conclusion'] for s in jobnames[0]['steps']}
 assert all(found.get(step)=='success' for step in expected_steps),(expected_steps,found)
 artifacts=[x for x in api(f'actions/runs/{runid}/artifacts')['artifacts'] if x['name']==p['artifact'] and not x['expired']]
 assert len(artifacts)==1
 art=artifacts[0]
 target=P/v
 target.mkdir(exist_ok=True)
 with (target/'download.zip').open('wb') as f:
  subprocess.run(['gh','api',f'repos/{R}/actions/artifacts/{art["id"]}/zip'],stdout=f,check=True)
 assert art['digest']=='sha256:'+sha(target/'download.zip')
 with zipfile.ZipFile(target/'download.zip') as z:
  files={pathlib.PurePosixPath(n).name:n for n in z.namelist() if not n.endswith('/')}
  assert len([n for n in z.namelist() if pathlib.PurePosixPath(n).name.lower().endswith('.exe')])==1
  f=target/asset
  with f.open('wb') as out, z.open(files[asset]) as src:
   import shutil
   shutil.copyfileobj(src,out)
  with f.open('rb') as exe: assert exe.read(2)==b'MZ'
  if p['branch']=='maint/craft':
   proof=json.loads(z.read(files['candidate.json']).decode('utf-8-sig'))
   assert proof['sourceCommit']==commit and str(proof['ciRunId'])==str(runid) and proof['installer']['file']==asset and proof['installer']['bytes']==f.stat().st_size
   assert proof['installer']['sha256']==sha(f) and proof['status']=='CI_BUILD_NATIVE_VERIFIED' and proof['independentGates']=='PASS_BEFORE_CAPTURE'
  else:
   proof=z.read(files['BUILD-AND-CHECKS.txt']).decode('utf-8-sig')
   assert ('Source commit: '+commit) in proof and ('actions/runs/'+str(runid)) in proof
   sums=z.read(files['SHA256SUMS.txt']).decode('ascii').splitlines()
   assert (sha(f)+'  '+asset) in sums
 note_body=git('show',commit+':'+note)
 assert note_body.startswith(p['marker']+'\n')
 (target/'notes.md').write_text(note_body+'\n',encoding='utf-8')
 p['asset_path']=str(f)
 p['digest']='sha256:'+sha(f)
 p['bytes']=f.stat().st_size
 print('Verified',tag,runid,p['digest'],flush=True)
releases=json.loads(run('gh','api',f'repos/{R}/releases?per_page=100'))
def release_for(tag):
 return [r for r in releases if r['tag_name']==tag]
for p in D:
 old=release_for(p['tag'])
 assert len(old)<=1
 if old:
  o=old[0]; assert o['body'].startswith(p['marker'])
  assert len(o['assets'])==1
  a=o['assets'][0]; assert (a['name'],a['digest'],a['size'])==(p['asset'],p['digest'],p['bytes'])
args=[]
for p in D:
 if remotes['refs/heads/'+p['branch']]!=p['commit']:args.append(p['commit']+':refs/heads/'+p['branch'])
 if 'refs/tags/'+p['tag'] not in remotes:args.append(p['commit']+':refs/tags/'+p['tag'])
if args:
 subprocess.run(['git','push','--atomic','origin',*args],check=True)
for p in D:
 v,tag=p['version'],p['tag']
 if not release_for(tag):
  subprocess.run(['gh','release','create',tag,p['asset_path'],'--repo',R,'--verify-tag','--draft','--title',p['title'],'--notes-file',str(P/v/'notes.md')],check=True)
releases=json.loads(run('gh','api',f'repos/{R}/releases?per_page=100'))
for p in D:
 result=release_for(p['tag'])
 assert len(result)==1
 o=result[0]; assert o['body'].startswith(p['marker'])
 assert len(o['assets'])==1
 a=o['assets'][0]; assert (a['name'],a['digest'],a['size'])==(p['asset'],p['digest'],p['bytes'])
 p['draft']=o['draft']
for p in D:
 if p['draft']:
  subprocess.run(['gh','release','edit',p['tag'],'--repo',R,'--draft=false','--latest='+str(p['branch']=='main').lower()],check=True)
for p in D:
 o=api('releases/tags/'+p['tag'])
 assert not o['draft'] and [(a['name'],a['digest'],a['size']) for a in o['assets']]==[(p['asset'],p['digest'],p['bytes'])]
 print('Released',o['html_url'],p['digest'],p['bytes'],flush=True)
assert api('releases/latest')['tag_name']=='v1.6.0'
# Only mark the prior line after the new release is publicly verified.
old=api('releases/tags/v1.5.1')
assert not old['draft'] and old['body'].startswith('<!-- webvideo-compat: {"product":"terre","webgal":["4.7.0"]} -->')
assert git('ls-remote','origin','refs/tags/v1.5.1').split()[0]=='67f977a6c560e3d194db87e23aa9feb30db81f5b'
assert [(a['name'],a['digest'],a['size']) for a in old['assets']]==[('WebVideo+-Setup-1.5.1.exe','sha256:01381f33a5ad025d2aaa7edc95ace15b2a41b3d803ff4a50a2dbeac292bd13c6',97374208)]
eol='**EOL：基于 Terre / WebGAL 4.7.0 的 1.5.x 维护线已结束维护。本版本为最终版；4.7.1 请使用 [WebVideo+ 1.6.0](https://github.com/Stakataka-3030/WebVideo-Plus/releases/tag/v1.6.0)。**'
if eol not in old['body']:
 marker,sep,body=old['body'].partition('\n')
 assert sep
 new=marker+'\n\n'+eol+'\n'+body
 path=P/'eol.md';path.write_text(new,encoding='utf-8')
 subprocess.run(['gh','release','edit','v1.5.1','--repo',R,'--notes-file',str(path)],check=True)
verified=api('releases/tags/v1.5.1')
assert verified['body'].startswith('<!-- webvideo-compat: {"product":"terre","webgal":["4.7.0"]} -->') and eol in verified['body']
assert [(a['name'],a['digest'],a['size']) for a in verified['assets']]==[(a['name'],a['digest'],a['size']) for a in old['assets']]
print('Verified v1.5.1 EOL; original asset unchanged',flush=True)

