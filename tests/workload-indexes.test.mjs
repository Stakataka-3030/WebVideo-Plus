import test from 'node:test';
import assert from 'node:assert/strict';
import fs from 'node:fs';
import vm from 'node:vm';

const context=vm.createContext({});
vm.runInContext(fs.readFileSync(new URL('../browser/workload.js',import.meta.url),'utf8'),context);

test('BGM time mapping retains interval order and rounding at boundaries',()=>{
 const options={autoSpeed:1,textSpeed:1};
 for(const spans of [[[0,10.5],[10.5,14],[20,29]],[[10,25],[0,20]],[[4,4],[5,20]]]){
  const elastic=spans.map(([startMs,endMs],line)=>({startMs,endMs,line}));
  const samples=[0,4,5,9.5,10.5,14,18,20,25,29,30];
  const total=elastic.reduce((sum,w)=>sum+w.endMs-w.startMs,0);
  for(const target of [28,35]){
   const map=t=>t+elastic.reduce((n,w)=>n+Math.max(0,Math.min(t,w.endMs)-w.startMs)/total*(target-30),0);
   const result={options,elastic,durationMs:30,controlEvents:[],events:[],performWindows:samples.map(startMs=>({startMs}))};
   const output=context.__finishNativeTimeline({result,pre:{parsedStatements:0},settings:{...options,mode:'bgm',fps:30},playlist:[{durationMs:target}],range:null});
   assert.deepEqual(Array.from(output.performWindows,w=>w.startMs),samples.map(map));
  }
 }
});

test('matching keeps the first eligible perform and the first unused exit in measurement order',()=>{
 const names=['a.png','b.png','c.png'];
 const input={script:names.map(n=>'changeBg:'+n+';').join('\n'),parsed:{sentenceList:names.map((content,i)=>({command:1,commandRaw:'changeBg',content,startLine:i,endLine:i,args:[]}))},root:'C:/fixture',animations:{},media:{},fps:30,timing:{lineTimes:[0,100,101],durationSeconds:1,
  performWindows:[{line:1,command:'changeBg',role:'vocal',startMs:100,durationMs:99},{line:1,command:'changeBg',startMs:null,durationMs:98},{line:'1',command:'changeBg',startMs:100,durationMs:17},{line:1,command:'changeBg',startMs:100,durationMs:18}],
  stageExitWindows:[{startMs:102,target:'bg-main-first',stopMs:250},{startMs:99,target:'bg-main-second',stopMs:260}]}};
 const plan=context.__buildNativeWorkload(input);
 assert.equal(plan.events.find(e=>e.sourceIndex===1).plannedDurationMs,17);
 assert.deepEqual(Array.from(plan.replayWindows.filter(w=>w.command==='changeBg-exit'),w=>w.endMs),[250,260]);
});

test('untimed preview retains the statement count and ordered unique video preflight paths',()=>{
 const names=['room.mp4','forest.mp4','room.mp4'];
 const input={script:names.map(n=>'changeBg:'+n+';').join('\n'),parsed:{sentenceList:names.map((content,i)=>({command:1,commandRaw:'changeBg',content,startLine:i,endLine:i,args:[]}))},root:'C:/fixture',animations:{},media:{},fps:30};
 const plan=context.__buildNativeWorkload(input);
 const summary=context.__previewNativeWorkload(input);
 assert.deepEqual(Object.keys(summary).sort(),['parsedStatements','videoPaths']);
 assert.equal(summary.parsedStatements,plan.parsedStatements);
 assert.deepEqual(Array.from(summary.videoPaths),[...new Set(Array.from(plan.videoCues,cue=>cue.path))]);
 assert.deepEqual(Array.from(summary.videoPaths),['/game/background/room.mp4','/game/background/forest.mp4']);
});

test('a cut during a camera move can replay from the beginning of the move',()=>{
 const content=JSON.stringify({action:'move',points:[{duration:400},{duration:600}]});
 const input={
  script:`setCamera:${content} -keep;\n下一句;`,
  parsed:{sentenceList:[
   {command:9002,commandRaw:'setCamera',content,args:[{key:'keep',value:true}]},
   {command:0,commandRaw:'say',content:'下一句',args:[]},
  ]},
  root:'C:/fixture',animations:{},media:{},fps:30,
  timing:{lineTimes:[50,50],durationSeconds:3,performWindows:[
   {line:0,command:'setCamera',role:'primary',startMs:50,stopMs:1100,durationMs:1000,hold:true},
  ]},
 };
 const plan=context.__buildNativeWorkload(input);
 const camera=plan.events.find(event=>event.command==='setCamera');
 const window=plan.replayWindows.find(window=>window.command==='setCamera');
 assert.equal(camera.plannedDurationMs,1000);
 assert.equal(window.startMs,50);
 assert.equal(window.endMs,1050);
 assert.equal(window.rootReplay,false);
});

test('camera rehearsal timing comes from execution even with authored points and no targets',()=>{
 const content='{"action":"move","points":[{"duration":500}]}';
 const script=`setCamera:${content};\n下一句;`;
 const parsed={sentenceList:[{command:9002,commandRaw:'setCamera',content,args:[]},
  {command:0,commandRaw:'say',content:'下一句',args:[]}]};
 const input={script,parsed,root:'C:/fixture',animations:{},media:{},fps:30};
 assert.equal(context.__buildNativeWorkload(input).events[1].atMs,0);
 assert.equal(context.__buildNativeWorkload({...input,timing:{lineTimes:[0,230],durationSeconds:3}}).events[1].atMs,230);
});

test('a looping light supplies replay history until it is replaced',()=>{
 const content=JSON.stringify({animation:{mode:'loop',frames:[{at:0},{at:1}]}});
 const input={
  script:`setLighting:${content} -keep;\n下一句;`,
  parsed:{sentenceList:[
   {command:9001,commandRaw:'setLighting',content,args:[{key:'keep',value:true}]},
   {command:0,commandRaw:'say',content:'下一句',args:[]},
  ]},
  root:'C:/fixture',animations:{},media:{},fps:30,
  timing:{lineTimes:[50,50],durationSeconds:3,performWindows:[
   {line:0,command:'setLighting',role:'primary',startMs:50,stopMs:1800,durationMs:0,hold:true,looping:true},
  ]},
 };
 const plan=context.__buildNativeWorkload(input);
 const window=plan.replayWindows.find(window=>window.command==='setLighting');
 assert.equal(window.startMs,50);
 assert.equal(window.endMs,1800);
 assert.equal(window.noCut,false);
});

test('a held light only needs replay during its fade and finite animation',()=>{
 const content=JSON.stringify({enter:{duration:400}});
 const windowFor=(durationMs,stopMs)=>context.__buildNativeWorkload({
  script:`setLighting:${content} -keep;`,
  parsed:{sentenceList:[{command:9001,commandRaw:'setLighting',content,args:[{key:'keep',value:true}]}]},
  root:'C:/fixture',animations:{},media:{},fps:30,
  timing:{lineTimes:[50],durationSeconds:60,performWindows:[
   {line:0,command:'setLighting',role:'primary',startMs:50,stopMs,durationMs,hold:true,looping:false},
  ]},
 }).replayWindows.find(w=>w.command==='setLighting');
 assert.equal(windowFor(400,50000).endMs,450);
 assert.equal(windowFor(400,200).endMs,200);
 assert.equal(windowFor(0,50000),undefined);
});

test('handheld snippets keep measured phase and preserve native args across JSON forms',()=>{
 const config={enabled:false,fade:820,note:'brace } and quote " ;',extension:{__at:7},__at:{old:[1,2]}};
 const multiline=JSON.stringify(config,null,2);
 const quoted=JSON.stringify('{ "strength": 3.8e1, "period": 5.5, "\\u005f_at": 7 }');
 const multilineEnd=multiline.split('\n').length-1;
 const plan=context.__buildNativeWorkload({
  script:`  setHandheld : ${multiline} -next; inline comment\nsetHandheld:${quoted};\nsetHandheld:{};`,
  parsed:{sentenceList:[
   {command:9011,commandRaw:'setHandheld',content:multiline,startLine:0,endLine:multilineEnd,args:[{key:'next',value:true}]},
   {command:9011,commandRaw:'setHandheld',content:quoted,startLine:multilineEnd+1,endLine:multilineEnd+1,args:[]},
   {command:9011,commandRaw:'setHandheld',content:'{}',startLine:multilineEnd+2,endLine:multilineEnd+2,args:[]},
  ]},root:'C:/fixture',animations:{},media:{},fps:60,timing:{lineTimes:[125.6,658.5,1024],durationSeconds:2},
 });
 assert.deepEqual(Array.from(plan.events,event=>[event.atMs,event.script,event.loads]),[
  [126,`  setHandheld : ${JSON.stringify({...config,__at:126},null,2)} -next; inline comment`,false],
  [659,'setHandheld:{ "strength": 3.8e1, "period": 5.5, "\\u005f_at": 659 };',false],
  [1024,'setHandheld:{"__at":1024};',false],
 ]);
});

test('walk-only updates retain figure identity, phase, and duration until the normal clear',()=>{
 const script=[
  'changeFigure:hero.json -id=hero -walk=6,2.4,1,-2; initial walk',
  'changeFigure: -id=hero -walkAt=1 -walk =12,1.5; update walk',
  'changeFigure: -id=hero -walk=off; stop walking',
  'changeFigure:none -id=hero -clear -walk=off;',
 ].join('\n');
 const parsed={sentenceList:[
  {content:'hero.json',args:{id:'hero',walk:'6,2.4,1,-2'}},
  {content:'',args:{id:'hero',walk:'12,1.5',walkAt:1}},
  {content:'',args:{id:'hero',walk:'off'}},
  {content:'',args:{id:'hero',clear:true,walk:'off'}},
 ].map(({content,args})=>({command:2,commandRaw:'changeFigure',content,args:Object.entries(args).map(([key,value])=>({key,value}))}))};
 const input={script,parsed,root:'C:/fixture',animations:{},media:{},fps:60};
 const walkingRuntime=vm.createContext({BeifengSceneMotionPreview:{}});
 vm.runInContext(fs.readFileSync(new URL('../browser/workload.js',import.meta.url),'utf8'),walkingRuntime);
 const plan=walkingRuntime.__buildNativeWorkload({...input,timing:{lineTimes:[50,125.6,600,950],durationSeconds:2}});
 assert.deepEqual(Array.from(plan.events,event=>[event.atMs,event.script,event.loads]),[
  [50,'changeFigure:hero.json -id=hero -walkAt=50 -walk=6,2.4,1,-2; initial walk',true],
  [126,'changeFigure: -id=hero -walkAt=126 -walk =12,1.5; update walk',false],
  [600,script.split('\n')[2],false],
  [950,script.split('\n')[3],true],
 ]);
 assert.deepEqual(Array.from(plan.live2dLifetimes,life=>[life.target,life.startMs,life.endMs]),[['hero',50,950]]);
 assert.deepEqual(Array.from(plan.replayWindows.filter(window=>window.command==='changeFigure-exit'),window=>window.triggerMs),[950]);
 assert.deepEqual(Array.from(walkingRuntime.__buildNativeWorkload(input).events,event=>event.atMs),[0,350,350,350]);
 const legacy=context.__buildNativeWorkload(input);
 assert.equal(legacy.events[1].script,script.split('\n')[1]);
 assert.equal(legacy.events[1].loads,true);
 walkingRuntime.__wgProbe={adapter:{id:'lovelive'}};
 const loveLive=walkingRuntime.__buildNativeWorkload({...input,timing:{lineTimes:[50,125.6,600,950],durationSeconds:2}});
 assert.equal(loveLive.events[1].script,script.split('\n')[1]);
 assert.equal(loveLive.events[1].loads,true);
 assert.deepEqual(Array.from(loveLive.live2dLifetimes,life=>[life.target,life.startMs,life.endMs]),[['hero',50,126]]);
});

test('wind and palette retain authored start times without replacing the active figure',()=>{
 const script=[
  'changeFigure:hero.json -id=hero;',
  'setWind:{"strength":80,"fade":600} -next;',
  'changeFigure: -id=hero -hairColor=#26d1aa -colorDuration=750;',
  'changeFigure: -id=hero -irisColor=#a725d6;',
  'changeFigure:none -id=hero -hairColor=off;',
 ].join('\n');
 const statements=[
  ['changeFigure','hero.json',{id:'hero'}],
  ['setWind','{"strength":80,"fade":600}',{next:true}],
  ['changeFigure','',{id:'hero',hairColor:'#26d1aa',colorDuration:750}],
  ['changeFigure','',{id:'hero',irisColor:'#a725d6'}],
  ['changeFigure','none',{id:'hero',hairColor:'off'}],
 ];
 const parsed={sentenceList:statements.map(([commandRaw,content,args],line)=>({
  command:commandRaw==='setWind'?9012:2,commandRaw,content,startLine:line,endLine:line,
  args:Object.entries(args).map(([key,value])=>({key,value})),
 }))};
 const runtime=vm.createContext({BeifengSceneMotionPreview:{}});
 vm.runInContext(fs.readFileSync(new URL('../browser/workload.js',import.meta.url),'utf8'),runtime);
 const plan=runtime.__buildNativeWorkload({script,parsed,root:'C:/fixture',animations:{},media:{},fps:30,
  timing:{lineTimes:[0,300,440,680,1800],durationSeconds:2}});
 assert.deepEqual(Array.from(plan.events,event=>event.loads),[true,false,false,false,true]);
 assert.equal(plan.events[1].script,'setWind:{"__at":300,"strength":80,"fade":600} -next;');
 assert.match(plan.events[2].script,/ -colorAt=440 /);
 assert.equal(plan.events[3].script,script.split('\n')[3]);
 assert.deepEqual(Array.from(plan.live2dLifetimes,life=>[life.startMs,life.endMs]),[[0,1800]]);
});

test('restoring a custom pose uses the original simulation time when the engine supports it',()=>{
 const timed=encodeURIComponent('{"p":{},"d":{},"ms":600}'),instant='{"p":{},"d":{}}';
 const script=[`changeFigure:hero.json -id=hero -poseAt = 1 -bfxPose=${timed};`,
  'changeFigure:hero.json -id=hero -bfxPose=off;',`changeFigure:hero.json -id=hero -bfxPose=${instant};`,
  `changeFigure: -id=hero -bfxPose=${timed};`].join('\n');
 const parsed={sentenceList:[timed,'off',instant,timed].map((value,i)=>({command:2,commandRaw:'changeFigure',content:i===3?'':'hero.json',startLine:i,endLine:i,
  args:[{key:'id',value:'hero'},{key:'bfxPose',value}]}))};
 const runtime=vm.createContext({BeifengSceneMotionPreview:{poseData(){}}});
 vm.runInContext(fs.readFileSync(new URL('../browser/workload.js',import.meta.url),'utf8'),runtime);
 const input={script,parsed,root:'C:/fixture',animations:{},media:{},fps:30,timing:{lineTimes:[420,450,480,490],durationSeconds:2}};
 assert.deepEqual(Array.from(runtime.__buildNativeWorkload(input).events,event=>event.script),script.split('\n'));
 runtime.__wgProbe={adapter:{id:'lovelive'}};
 assert.deepEqual(Array.from(runtime.__buildNativeWorkload(input).events,event=>event.script),script.replace('-poseAt = 1','-poseAt = 420').split('\n'));
});
