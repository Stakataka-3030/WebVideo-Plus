import assert from 'node:assert/strict';
import fs from 'node:fs';
import vm from 'node:vm';
import test from 'node:test';
const read=p=>fs.readFileSync(new URL('../'+p,import.meta.url),'utf8');
function fixture(modules){
 const events=[],opened=[];
 const box={__WEBVIDEO_MODULES__:modules,s$5:{},IconWithTextItem:'NativeEntry',TabItem:'TabItem',TopbarTab:'TopbarTab',useGameEditorContext:select=>select({currentTag:{type:'scene'}}),reactExports:{Fragment:'Fragment',createElement:(type,props,...children)=>({type,props,children})},window:{dispatchEvent:e=>events.push(e.type),WebVideoTools:{open:id=>opened.push(id)}},WebVideoUpdates:{check(){}},CustomEvent:class{constructor(type){this.type=type;}}};
 vm.createContext(box);vm.runInContext(read('browser/menu-actions.js')+'\n'+read('browser/toolbar.js')+';globalThis.nativeMenu=WebVideoExportMenuActions;globalThis.toolsMenu=WebVideoToolsTab;',box);
 return {native:box.nativeMenu(),tools:box.toolsMenu({embedded:true}),events,opened};
}
const walk=node=>!node||typeof node!=='object'?[]:[node,...(node.children||[]).flat(Infinity).flatMap(walk)];
const text=node=>typeof node==='string'?node:(node?.children||[]).flat(Infinity).map(text).join('');
const group=(menu,name)=>walk(menu).find(n=>n.props?.role==='group'&&n.props['aria-label']===name);
const buttons=node=>walk(node).filter(n=>n.type==='button');
const all=['subtitles','textImport','generativeAI','musicTimeline','exporter','layerExport'];
test('WebVideo+ imports/exports keeps six buttons in its existing two-column grid',()=>{
 const f=fixture(all),exportGroup=group(f.tools,'导入与导出');
 assert.deepEqual(buttons(exportGroup).map(text),['配置导出音乐','导出视频','导出字幕（SRT）','导出舞台','导出对话框','仅音轨']);
 assert.match(read('browser/toolbar.css'),/grid-template-rows:repeat\(3,28px\);grid-auto-flow:column/);
 assert.equal(Math.ceil(buttons(exportGroup).length/3),2);
 assert.deepEqual(buttons(group(f.tools,'AI功能（实验性）')).map(text),['导入Anogo故事','小说转剧本骨架']);
});
test('both subtitle entries share one action and the existing optional module',()=>{
 const f=fixture(all),native=walk(f.native).filter(n=>n.props?.text==='导出字幕（SRT）'),toolbar=buttons(f.tools).filter(n=>text(n)==='导出字幕（SRT）');
 assert.equal(native.length,1);assert.equal(toolbar.length,1);native[0].props.onClick();toolbar[0].props.onClick();
 assert.deepEqual(f.events,['webvideo:open-subtitle-export','webvideo:open-subtitle-export']);
 const off=fixture(all.filter(x=>x!=='subtitles'));
 assert.equal(walk(off.native).filter(n=>n.props?.text==='导出字幕（SRT）').length,0);
 assert.equal(buttons(off.tools).filter(n=>text(n)==='导出字幕（SRT）').length,0);
 assert.ok(buttons(off.tools).some(n=>text(n)==='导出对话框'));
});
test('Anogo moves groups while retaining its own module and original import action',()=>{
 const f=fixture(['textImport']);assert.equal(group(f.tools,'导入与导出'),undefined);
 const anogo=buttons(group(f.tools,'AI功能（实验性）'));assert.deepEqual(anogo.map(text),['导入Anogo故事']);anogo[0].props.onClick();assert.deepEqual(f.opened,['textImport']);
 const off=fixture(['generativeAI']);assert.deepEqual(buttons(group(off.tools,'AI功能（实验性）')).map(text),['小说转剧本骨架']);
});

test('extended project insertion shows handheld and wind between camera and lighting',()=>{
 const commands=[['setLighting','灯光',9001],['setCamera','便捷运镜',9002],['setHandheld','晃动镜头',9011],['setWind','风场动效',9012]];
 let extended=true;const chosen=[];
 const box={__WEBVIDEO_MODULES__:[],WebVideoCharacterMapEnabled:false,Dialog:'dialog',DialogSurface:'surface',DialogTrigger:'trigger',Button:'button',Dismiss24Regular:'dismiss',commandType:{},
  sentenceEditorConfig:commands.map(([command,title,type])=>({type,title:()=>title,descText:()=>'',initialText:()=>`${command}:{};`})),
  reactExports:{Fragment:'Fragment',createElement:(type,props,...children)=>({type,props,children}),useState:value=>[value,()=>{}],useEffect(){},useSyncExternalStore:(_,getSnapshot)=>getSnapshot()},
  window:{WebGALProjectEngine:{subscribe(){},getSnapshot:()=>extended,stageCommandTypes:[9002,9011,9012,9001]}}};
 vm.createContext(box);vm.runInContext(read('browser/game-tools.js'),box);
 const menu=()=>box.WebVideoAddSentenceDialog({open:true,onChoose:value=>chosen.push(value),onOpenChange(){}});
 const choices=()=>buttons(menu()).filter(n=>n.props?.className==='wvp-add-command'&&n.props.key);
 assert.deepEqual(choices().map(text),['便捷运镜','晃动镜头','风场动效','灯光']);
 choices()[1].props.onClick();assert.deepEqual(chosen,['setHandheld:{};']);
 box.sentenceEditorConfig.push({type:9020,title:()=>'新增',descText:()=>'',initialText:()=>{throw Error('opening the menu must not generate command text');}});
 box.window.WebGALProjectEngine.stageCommandTypes.push(9020);
 assert.deepEqual(choices().map(text),['便捷运镜','晃动镜头','风场动效','灯光','新增']);
 extended=false;
 assert.deepEqual(choices(),[]);
});

test('navigator represents camera shake and walk-only adjustments without dropping the figure',()=>{
 const box=vm.createContext({WebGALProjectEngine:{figureUpdateOnly:(source,args)=>source.startsWith('changeFigure: ')&&args.some(a=>a.key==='walk')}});
 for(const name of ['navigation-metadata','navigation-model','timeline-core'])vm.runInContext(read('browser/'+name+'.js'),box);
 const script=['changeFigure:hero.png -id=hero -walk=3 -hairColor=off -irisColor=inherit;',
  'setHandheld:{"enabled":false};',
  'changeFigure: -id=hero -walk=off -next;',
  'hero:still on stage -figureId=hero;'].join('\n');
 const parsed={sentenceList:[['changeFigure','hero.png',{id:'hero',walk:3,hairColor:'off',irisColor:'inherit'}],['setHandheld','{"enabled":false}',{}],
  ['changeFigure','',{id:'hero',walk:'off',next:true}],['say','still on stage',{speaker:'hero',figureId:'hero'}]]
  .map(([commandRaw,content,args],line)=>({commandRaw,content,args:Object.entries(args).map(([key,value])=>({key,value})),startLine:line,endLine:line}))};
 const {rows}=box.WebVideoTimelineCore.derive('games/demo/game/scene/start.txt',script,parsed,{});
 assert.deepEqual(Array.from(rows,row=>row.kind),['figure','event','event','dialogue']);
 assert.equal(rows[1].title,'晃动镜头');assert.equal(rows[1].parts[0].items[0],'关闭');
 assert.equal(rows[0].parts.length,1);
 assert.equal(rows[2].title,'立绘调整 · hero');assert.equal(rows[2].updateOnly,true);assert.equal(rows[2].parts.length,1);
 assert.equal(rows[2].parentId,rows[3].id);assert.equal(rows[3].speakerSourceType,'id');
 const clear=box.WebVideoTimelineCore.derive('games/demo/game/scene/start.txt',script.replace('changeFigure: ','changeFigure:none '),parsed,{});
 assert.match(clear.rows[2].title,/人物离场/);
 delete box.WebGALProjectEngine;
 assert.match(box.WebVideoTimelineCore.derive('games/demo/game/scene/start.txt',script,parsed,{}).rows[2].title,/人物离场/);
});

test('multi-speaker diagnostics follow the active engine and keep a single missing-ID warning',()=>{
 const box=vm.createContext({WebGALProjectEngine:{getSnapshot:()=>true}});
 box.window=box;box.WebVideoTools={register(){}};
 for(const name of ['navigation-metadata','navigation-model','timeline-core','project-core'])vm.runInContext(read('browser/'+name+'.js'),box);
 vm.runInContext(read('browser/expression-preparation.js'),box);
 function inspect(ids){
  const rows=ids.map(id=>['changeFigure','actor.png',{id}]);
  rows.push(['say','together',{speaker:'group',figureId:'alpha+beta'}]);
  const source=ids.map(id=>'changeFigure:actor.png -id='+id+';').concat('group:together -figureId=alpha+beta;').join('\n');
  const parsed={sentenceList:rows.map(([commandRaw,content,args],line)=>({commandRaw,content,args:Object.entries(args).map(([key,value])=>({key,value})),startLine:line,endLine:line}))};
  const model=box.WebVideoTimelineCore.derive('games/demo/game/scene/start.txt',source,parsed,{});
  const issues=box.WebVideoProjectCore.inspect(model,{markers:[]}).issues;
  const preparation=box.webVideoExpressionPreparation(model,{parse:()=>parsed});
  return [model.rows.at(-1).speakerSourceType,issues.length,preparation.needsConfiguration,preparation.rows.at(-1).eligible];
 }
 assert.deepEqual(inspect(['alpha','beta']),['id',0,false,false]);
 assert.deepEqual(inspect(['alpha+beta']),['invalid',1,true,false]);
 assert.deepEqual(inspect([]),['invalid',1,true,false]);
 box.WebGALProjectEngine.getSnapshot=()=>false;
 assert.deepEqual(inspect(['alpha','beta']),['invalid',1,true,false]);
 assert.deepEqual(inspect(['alpha+beta']),['id',0,false,true]);
});
