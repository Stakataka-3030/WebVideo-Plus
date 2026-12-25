using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace NativeVideo {
 public sealed partial class BrowserHost {
  bool loveLiveCharacters;

  static bool CharactersLoading(object state) {
   string error=J.S(state,"error");
   if(error.Length>0)throw new InvalidOperationException("glTF 角色加载失败："+error);
   return J.S(state,"phase")=="loading"||J.A(J.Get(state,"pending")).Count>0;
  }

  public Task<object> StepFrame(int frame,bool warmup=false) {
   return EvalWithCharacterWait((warmup?"__webviewWarmupStep(":"__webviewStep(")+frame+")",30000);
  }

  public Task<object> WaitForRestoredDialogue() {
   // The LoveLive dialog restores stage assets before the DOM wait begins.
   return EvalWithCharacterWait("__exportWaitForRestoredDialogue()",loveLiveCharacters?25000:5000);
  }

  Task<object> EvalWithCharacterWait(string expression,int milliseconds) {
   return loveLiveCharacters
    ? WaitForCharacterWork(Evaluate(expression),milliseconds,"页面脚本超时："+ScriptPreview(expression))
    : Eval(expression,milliseconds);
  }

  public async Task<object> WaitForTimeline(Task<object> work,Stopwatch elapsed,Func<int> progress) {
   const string timeout="时序引擎连续两分钟未取得进展";
   if(loveLiveCharacters)return await WaitForCharacterWork(work,120000,timeout,progress);
   while(!work.IsCompleted) {
    if(elapsed.ElapsedMilliseconds>120000)throw new TimeoutException(timeout);
    await Task.WhenAny(work,Task.Delay(1000));
   }
   return await work;
  }

  async Task<object> WaitForCharacterWork(Task<object> work,int milliseconds,string timeout,Func<int> progress=null) {
   var budget=new CharacterWaitBudget(milliseconds);
   int lastProgress=progress==null?0:progress();
   int pollMilliseconds=progress==null?250:1000;
   object state=null;
   try {
    while(!work.IsCompleted) {
     using(var delay=new CancellationTokenSource()) {
      if(await Task.WhenAny(work,Task.Delay(Math.Max(0,Math.Min(pollMilliseconds,budget.Remaining)),delay.Token))==work) {
       delay.Cancel();
       break;
      }
     }
     if(progress!=null) {
      int currentProgress=progress();
      if(currentProgress!=lastProgress){lastProgress=currentProgress;budget=new CharacterWaitBudget(milliseconds);}
     }
     int remaining=budget.Remaining;
     if(remaining<=0)throw CharacterWorkTimeout(budget,state,timeout);
     var probe=Eval("__exportGltfLoadingState()",remaining);
     if(await Task.WhenAny(work,probe)==work){Commands.Observe(probe);break;}
     try{state=await probe;}
     catch(TimeoutException){throw CharacterWorkTimeout(budget,state,timeout);}
     if(Errors.Count>0)throw new InvalidOperationException(string.Join("; ",Errors));
     if(budget.Remaining<=0)throw CharacterWorkTimeout(budget,state,timeout);
     budget.Update(CharactersLoading(state));
    }
    return await work;
   } catch {
    Commands.Observe(work);
    throw;
   }
  }

  static TimeoutException CharacterWorkTimeout(CharacterWaitBudget budget,object state,string timeout) {
   return new TimeoutException(budget.Loading?"等待 glTF 角色加载超时："+J.Text(state)+"；涉及操作："+timeout:timeout);
  }
 }
}
