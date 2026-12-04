// Extract a hash-pinned previous public installer without launching it.
import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import {readEmbeddedZip} from '../scripts/verify-installer-materials.mjs';
const hash=bytes=>crypto.createHash('sha256').update(bytes).digest('hex');
const [installer,destination,expected]=process.argv.slice(2);
if(process.env.GITHUB_ACTIONS!=='true'||process.env.RUNNER_ENVIRONMENT!=='github-hosted'||process.platform!=='win32')throw Error('Hosted Windows only');
const bytes=fs.readFileSync(installer);
if(hash(bytes)!==expected)throw Error('Previous public installer digest mismatch');
const entries=readEmbeddedZip(bytes);
const manifests=[...entries.values()].filter(entry=>/^[^/]+\/MANIFEST\.json$/.test(entry.name));
if(manifests.length!==1)throw Error('Expected one previous installer manifest');
const [manifestEntry]=manifests,prefix=manifestEntry.name.slice(0,-'MANIFEST.json'.length);
const manifest=JSON.parse(manifestEntry.data.toString('utf8').replace(/^\uFEFF/,''));
if(entries.has((prefix+'GROUPS.json').toLowerCase())){
  const {expandGroupedEntries}=await import('../scripts/grouped-payload.mjs');
  fs.mkdirSync(destination);
  console.log(expandGroupedEntries(entries,prefix,manifest,process.cwd(),destination));
}else{
  const files=new Map(manifest.files.map(x=>[x.path,x]));
  if(files.size!==manifest.files.length||entries.size!==files.size+1)throw Error('Previous installer closure mismatch');
  fs.mkdirSync(destination);
  for(const {name,data} of entries.values()){
    if(!name.startsWith(prefix))throw Error('Unexpected previous installer root');
    const relative=name.slice(prefix.length),record=files.get(relative);
    if(relative!=='MANIFEST.json'&&(!record||record.bytes!==data.length||record.sha256!==hash(data)))throw Error('Previous installer member mismatch: '+relative);
    const target=path.join(destination,...relative.split('/'));fs.mkdirSync(path.dirname(target),{recursive:true});fs.writeFileSync(target,data);
  }
  console.log(path.resolve(destination));
}
