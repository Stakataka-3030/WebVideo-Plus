// GUI visibility changes can asynchronously reload saved engine options.
// Pin export-controlled engine options across storage reloads.
// Capture options are scoped to this export, outside the engine option store.
globalThis.__lockExportSettings=options=>{
 globalThis.__exportSettingsLock?.dispose();
 globalThis.__exportCaptureSettings=Object.freeze({preciseTextboxLoopAnimations:options.preciseTextboxLoopAnimations===true});
 const store=__wgProbe.store;
 const fixed={textSpeed:Number(options.textSpeed),autoSpeed:Number(options.autoSpeed)};
 if(__wgProbe.adapter?.id==='lovelive'&&!globalThis.__nativePlanning)fixed.meshClothEnabled=options.meshClothEnabled!==false;
 let applying=false;
 const restore=()=>{
  if(applying)return;
  applying=true;
  try{for(const [key,value]of Object.entries(fixed))if(store.getState().userData.optionData[key]!==value)
   store.dispatch({type:'userData/setOptionData',payload:{key,value}});
  }finally{applying=false;}
 };
 const unsubscribe=store.subscribe(restore);
 globalThis.__exportSettingsLock={values:fixed,dispose:unsubscribe};
 restore();
};
