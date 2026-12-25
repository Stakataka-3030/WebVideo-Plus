// MyGO keeps its own unvoiced mouth animation. Voiced lines use the exporter's
// offline audio envelope because the audio track is mixed outside the browser.
function installMygoExportMouth() {
 const stage=__wgProbe.core.gameplay.pixiStage, active=new Map(), textures=new Map(), bound=new WeakSet();
 const setMouth=stage.setModelMouthY.bind(stage),closed=new Set(),released=new Set();
 let simulatedTarget=null;
 let closing=false;
 globalThis.__exportSpeechGeneration=0;
 const apply=(inner,value)=>{
  const core=inner?.coreModel;if(!core)return;
  core.setParamFloat?.('PARAM_MOUTH_OPEN_Y',value);
  core.setParameterValueById?.('ParamMouthOpenY',value);
 };
 const heldValue=key=>{
  const level=stage.getCurrentMouthValue(key);
  return level==null?(closed.has(key)?0:null):Math.max(0,Math.min(1,(level-50)/50));
 };
 // MyGO installs this protection for ordinary/WMDL figures, but its JSONL
 // loader omits it. Keep the native mouth curve and reapply its latest value
 // after motion updates, both during ticking and immediately before capture.
 const refresh=()=>{
  for(const object of stage.figureObjects){
   if(object.sourceType!=='live2d')continue;
   for(const model of object.pixiContainer?.children||[]){
    const inner=model.internalModel;if(!inner)continue;
    if(!bound.has(inner)){
     bound.add(inner);
     inner.on('beforeModelUpdate',()=>{const value=heldValue(object.key);if(value!=null)apply(inner,value);});
    }
    const value=heldValue(object.key);if(value!=null)apply(inner,value);
   }
  }
 };
 const close=key=>{
  if(!key)return;
  closed.add(key);
  // Some stages reset by calling their public setter. Let that write pass
  // through the simulated-speech filter for the duration of the reset.
  closing=true;
  try{stage.resetMouthY(key);}finally{closing=false;}
  const item=__wgProbe.stageManager.getCalculationStageState().figureAssociatedAnimation.find(x=>x.targetId===key);
  if(item||__wgProbe.adapter?.id==='lovelive')stage.performMouthSyncAnimation(key,item,'closed','center');
  textures.delete(key);
 };
 globalThis.__mygoReleaseExpressionMouth=key=>{
  closed.delete(key);
  if(simulatedTarget===key)simulatedTarget=null;
  if(active.delete(key))released.add(key);
  textures.clear();
 };
 globalThis.__exportSetSpeechMode=(target,voiced)=>{
  // Invalidate old say callbacks, including callbacks created during fast seek.
  ++globalThis.__exportSpeechGeneration;
  if(simulatedTarget&&!active.has(simulatedTarget))close(simulatedTarget);
  if(target&&voiced)released.delete(target);
  if(target&&!voiced&&active.delete(target)){
   released.add(target);
   textures.delete(target);
  }
  simulatedTarget=voiced?null:target||null;
 };
 stage.setModelMouthY=(key,level)=>{
  // Native simulated speech may write only to this line's explicit target.
  // Offline voiced envelopes use setMouth directly and keep their own lifetime.
  if(!closing&&key!==simulatedTarget)return;
  if(!closing)closed.delete(key);
  setMouth(key,level);
 };
 globalThis.__exportRefreshMouth=refresh;
 globalThis.__exportRecordMouth=()=>{};
 globalThis.__mygoApplyLip=lip=>{
  if(released.has(lip.target)){if(!lip.active)released.delete(lip.target);return;}
  if(!lip.active){
   if(active.has(lip.target)){
    if(lip.target!==simulatedTarget)close(lip.target);
    active.delete(lip.target);textures.delete(lip.target);
   }
   return;
  }
  if(lip.target===simulatedTarget){released.add(lip.target);return;}
  const now=performance.now(), previous=active.get(lip.target)||{value:0,at:now-20};
  const raw=Math.max(0,Math.min(1,lip.value)),alpha=raw > previous.value ? 0.55 : 0.3;
  const amount=1-Math.pow(1-alpha,Math.max(0,(now-previous.at)/20));
  const value=previous.value+(raw-previous.value)*amount;
  active.set(lip.target,{value,at:now});
  // Apply to all constituent models; refresh() keeps the value through motions.
  closed.delete(lip.target);setMouth(lip.target,50+50*value);
  const state=value>.75?'open':value>.5?'half_open':'closed';
  const item=__wgProbe.stageManager.getCalculationStageState().figureAssociatedAnimation.find(x=>x.targetId===lip.target);
  const object=stage.getStageObjByKey(lip.target),key=state==='half_open'?'halfOpen':state==='closed'?'close':'open';
  const signature=state+':'+object?.uuid+':'+item?.mouthAnimation?.[key];
  if((item||__wgProbe.adapter?.id==='lovelive')&&textures.get(lip.target)!==signature){textures.set(lip.target,signature);stage.performMouthSyncAnimation(lip.target,item,state,'center');}
 };
}
