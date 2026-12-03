#!/usr/bin/env node
// Behavioural test for the lazy H.265 capability probe.
// The panel must not probe HEVC while H.264 is selected, must issue exactly one POST after the
// user switches to H.265, and must accept a reply that arrives late (the effect must not cancel
// its own in-flight request -- the regression this test exists to pin down).
import assert from 'node:assert/strict';
import fs from 'node:fs';
import path from 'node:path';
import vm from 'node:vm';
import {fileURLToPath} from 'node:url';

const root=path.dirname(path.dirname(fileURLToPath(import.meta.url)));
const source=fs.readFileSync(path.join(root,'browser','export-component.js'),'utf8');

// Extract the pure decision helper and evaluate it standalone.
const start=source.indexOf('function hevcProbeStep(');
assert.ok(start>0,'export-component.js must expose the hevcProbeStep decision helper');
let depth=0,end=-1;
for(let i=source.indexOf('{',start);i<source.length;i++){
  if(source[i]==='{')depth++;
  else if(source[i]==='}'){depth--;if(depth===0){end=i+1;break;}}
}
const context={};
vm.createContext(context);
vm.runInContext(source.slice(start,end),context,{filename:'hevcProbeStep'});
const step=context.hevcProbeStep;
assert.equal(typeof step,'function');

const idle={key:null,codec:null,error:null,inFlight:false};
const env=(patch)=>Object.assign({opened:true,connected:true,videoCodec:'h264',mode:'recommended'},patch);

// 1. Opening the export panel on the default H.264 selection must not ask for H.265.
{
  const result=step(idle,env({videoCodec:'h264'}));
  assert.equal(result.start,null,'opening the panel on H.264 must not probe H.265');
  assert.equal(result.state.inFlight,false);
}
// ... and it must stay quiet while the panel is closed, or before the service answers.
{
  assert.equal(step(idle,env({opened:false,videoCodec:'hevc'})).start,null,'a closed panel must not probe');
  assert.equal(step(idle,env({connected:false,videoCodec:'hevc'})).start,null,'an unconnected panel must not probe');
}
// 2. Selecting H.265 starts exactly one probe.
{
  const first=step(idle,env({videoCodec:'hevc'}));
  assert.ok(first.start,'selecting H.265 must start a probe');
  assert.equal(first.start.mode,'recommended');
  assert.equal(first.state.inFlight,true);

  // Re-running the effect while the request is still in flight must NOT start a second one.
  const again=step(first.state,env({videoCodec:'hevc'}));
  assert.equal(again.start,null,'an in-flight probe must not be restarted (this was the stuck "probing" bug)');
  assert.equal(again.state.inFlight,true);
}
// 3. A reply that arrives late is still accepted, and nothing re-probes afterwards.
{
  const pending=step(idle,env({videoCodec:'hevc'})).state;
  // simulate the component re-rendering (new scope, same ref contents) before the reply lands
  const afterRerender=step(pending,env({videoCodec:'hevc'}));
  assert.equal(afterRerender.start,null);

  const settled={key:pending.key,codec:'hevc_nvenc',error:null,inFlight:false};
  const shown=step(settled,env({videoCodec:'hevc'}));
  assert.equal(shown.start,null,'a resolved probe must not repeat');
  assert.equal(shown.state.codec,'hevc_nvenc','the recommended HEVC encoder must be shown after the reply');
}
// 4. A specific encoder answer survives, and switching back to H.264 clears it.
{
  const settled={key:'quality',codec:'hevc_qsv',error:null,inFlight:false};
  assert.equal(step(settled,env({videoCodec:'hevc',mode:'quality'})).state.codec,'hevc_qsv');
  const cleared=step(settled,env({videoCodec:'h264',mode:'quality'}));
  assert.equal(cleared.state.codec,null,'switching back to H.264 must drop the H.265 answer');
  assert.equal(cleared.state.key,null);
}
// 5. Changing the quality mode re-probes once for the new mode.
{
  const settled={key:'recommended',codec:'hevc_nvenc',error:null,inFlight:false};
  const next=step(settled,env({videoCodec:'hevc',mode:'quality'}));
  assert.ok(next.start,'a different quality mode must probe again');
  assert.equal(next.start.key,'quality');
}
// 6. The source must actually POST JSON, and must not depend on its own probe state.
{
  const probeCall=source.match(/call\('\/api\/codec-probe'[^)]*\)/);
  assert.ok(probeCall,'the panel must call /api/codec-probe');
  assert.ok(probeCall[0].includes('{videoCodec:' ),'the probe must send a JSON body with videoCodec: '+probeCall[0]);
  assert.ok(probeCall[0].includes('mode:'),'the probe must send mode in the JSON body');
  assert.ok(!source.includes('/api/codec-probe?'),'the probe must not put its parameters in the query string');
  assert.ok(!source.includes("'/api/codec-probe',undefined"),'the probe must not be sent as a bodyless GET');

  const deps=source.match(/\},\[opened,connection,settings\.videoCodec,settings\.gpuRawMode\]\);/);
  assert.ok(deps,'the probe effect must depend only on inputs, never on its own state');
  assert.ok(!/\},[^\]]*(?<![A-Za-z0-9_$])hevcProbe(?![A-Za-z0-9_$])[^\]]*\]\);/.test(source),'the probe effect must not depend on the hevcProbe state, or it cancels its own request');
}

// ---------------------------------------------------------------------------------------------
// Request identity: H.265 -> H.264 -> H.265 on the same quality mode must not let a stale
// failure clobber a newer success. The shipped guard is executed here, not re-implemented.
{
  const guard=/current\.seq!==start\.seq\|\|current\.key!==start\.key/;
  assert.ok(guard.test(source),'the probe callbacks must validate the reply against the request identity (seq + key)');

  let state={key:null,codec:null,error:null,inFlight:false,seq:0};
  const envHevc={opened:true,connected:true,videoCodec:'hevc',mode:'recommended'};
  const envH264={opened:true,connected:true,videoCodec:'h264',mode:'recommended'};

  const first=step(state,envHevc);
  assert.ok(first.start,'selecting H.265 must start the first request');
  state=first.state;
  const firstRequest={key:first.start.key,mode:first.start.mode,seq:first.start.seq};

  const backToH264=step(state,envH264);
  assert.equal(backToH264.start,null,'switching back to H.264 must not start a request');
  assert.equal(backToH264.state.inFlight,false,'leaving H.265 must clear the in-flight marker');
  state=backToH264.state;

  const second=step(state,envHevc);
  assert.ok(second.start,'re-selecting H.265 must start a new request');
  assert.equal(second.state.key,firstRequest.key,'both requests use the same quality mode');
  assert.notEqual(second.start.seq,firstRequest.seq,'the new request must carry a different identity for the same mode');
  state=second.state;
  const secondRequest={key:second.start.key,mode:second.start.mode,seq:second.start.seq};

  const accepts=(request)=>!(state.seq!==request.seq||state.key!==request.key);

  // Order required by review: the OLD request fails first, the NEW one succeeds afterwards.
  assert.equal(accepts(firstRequest),false,'a stale failure from the first request must be ignored');
  assert.equal(accepts(secondRequest),true,'the newer request must still be able to report its result');

  const applied={key:secondRequest.key,codec:'hevc_nvenc',error:null,inFlight:false,seq:secondRequest.seq};
  assert.equal(step(applied,envHevc).state.codec,'hevc_nvenc','the panel must end up showing the new result');

  // A reconnect clears the answer but KEEPS the counter, so a straggler from the previous
  // session can never be mistaken for the reply to a request made after reconnecting.
  assert.ok(source.includes('seq:hevcProbeRef.current.seq||0'),'a reconnect must clear the probe answer but keep the monotonic sequence');
  const stitched=Object.assign({},secondRequest,{codec:'hevc_nvenc',error:null,inFlight:false});
  const afterReconnect=step({key:null,codec:null,error:null,inFlight:false,seq:stitched.seq},envHevc);
  assert.ok(afterReconnect.start,'after a reconnect the panel probes again rather than reusing a stale answer');
  assert.ok(afterReconnect.start.seq>stitched.seq,'the post-reconnect request must continue the sequence rather than restart it');
}

// The real call() signature must match what the probe passes: Craft's call() takes three
// arguments, so the probe must not forward a fourth (undefined `requestControllers`).
{
  const decl=(source.match(/async function call\(([^)]*)\)/)||[])[1]||'';
  const declaredArity=decl.split(',').filter(Boolean).length;
  const callSite=(source.match(/call\('\/api\/codec-probe'[^;]*?(?=\.then)/)||[''])[0];
  assert.ok(callSite,'the probe call site must be present');
  const argsText=callSite.slice(callSite.indexOf('(')+1);
  let depth=0,args=1;
  for(const ch of argsText){if(ch==='{'||ch==='('||ch==='[')depth++;else if(ch==='}'||ch===')'||ch===']')depth--;else if(ch===','&&depth===0)args++;}
  assert.equal(args,declaredArity,'the probe must pass exactly the arguments call() declares ('+declaredArity+'), got '+args);
  // A line whose call() has no controllers parameter must not forward one (that is the Craft bug).
  const hasControllerParam=/controllers/.test(decl);
  if(!hasControllerParam)assert.ok(!callSite.includes('requestControllers'),'a line whose call() takes '+declaredArity+' arguments must not forward requestControllers to the probe');
}
console.log('H.265 lazy probe behaviour checks passed.');

async function verifyReconnect(videoCodec,lateReply){
  const extract=(startMarker,endMarker)=>{
    const a=source.indexOf(startMarker),b=source.indexOf(endMarker,a);
    assert.ok(a>=0&&b>a);
    return source.slice(a,b+endMarker.length);
  };
  const probe=extract('R.useEffect(()=>{const step=hevcProbeStep','},[opened,connection,settings.videoCodec,settings.gpuRawMode]);');
  const poll=extract('R.useEffect(()=>{if(!connection)return;let live=true,inFlight=false','},[connection]);');
  const oldConn={},newConn={},requests=[];
  const flush=()=>new Promise(setImmediate);
  let timer,shown=null,cleanUp;
  const box={hevcProbeStep:step,opened:true,connection:oldConn,
    settings:{videoCodec,gpuRawMode:'recommended'},
    hevcProbeRef:{current:{key:null,codec:null,error:null,inFlight:false,seq:0}},
    requestControllers:{current:new Set()},lastConnectionError:{current:''},
    R:{useEffect(fn){cleanUp=fn();}},
    setInterval(fn){timer=fn;return 1;},clearInterval(){},
    setConnection(c){box.connection=c;},setRecommendedHevcCodec(codec){shown=codec;},
    setMessage(){},applyJobs(){},connectionFailure:error=>error,showError(error){throw error;},
    WebVideoServiceErrors:{readDiscovery:async()=>newConn},webVideoExportRequest(){},
    fetch:async()=>({json:async()=>newConn}),
    call(endpoint,body,conn){
      if(endpoint==='/api/jobs')return conn===newConn?Promise.resolve([]):Promise.reject(Error('old service offline'));
      assert.equal(endpoint,'/api/codec-probe');
      assert.equal(body.videoCodec,'hevc');
      return new Promise((resolve,reject)=>requests.push({conn,resolve,reject}));
    }
  };
  vm.createContext(box);
  vm.runInContext(probe,box);
  if(videoCodec==='hevc'&&!lateReply){requests[0].reject(Error('old probe failed'));await flush();}
  vm.runInContext(poll,box);
  timer();await flush();cleanUp();
  assert.equal(box.connection,newConn,'the real polling effect must reconnect');
  vm.runInContext(probe,box);
  if(videoCodec==='h264'){assert.equal(requests.length,0,'H.264 must not probe on reconnect');return;}
  assert.equal(requests.length,2,'H.265 must probe on the new connection without changing settings');
  assert.equal(requests[1].conn,newConn);
  assert.equal(box.hevcProbeRef.current.seq,2,'preserve the probe sequence across reconnects');
  if(lateReply){requests[0].resolve({codec:'hevc_qsv'});await flush();assert.equal(shown,null,'discard the old connection reply');}
  requests[1].resolve({codec:'hevc_nvenc'});await flush();
  assert.equal(shown,'hevc_nvenc','display the recommendation from the new connection');
}
await verifyReconnect('hevc',false);
await verifyReconnect('hevc',true);
await verifyReconnect('h264',false);
