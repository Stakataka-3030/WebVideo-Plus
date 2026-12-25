using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace NativeVideo {
 public sealed class StateWaitTimeoutException : TimeoutException {
  public readonly object LastState;
  public readonly bool QueryPending;
  public StateWaitTimeoutException(object state,bool pending,Exception inner=null,bool loadingCharacters=false)
   : base(loadingCharacters?"等待前置场景的 glTF 角色加载超时":"等待前置场景恢复超时",inner) { LastState=state;QueryPending=pending; }
 }

 // Only time spent in an observed resource-loading phase uses the resource
 // budget. Returning to the ordinary phase resumes its original deadline.
 internal sealed class CharacterWaitBudget {
  public const int ResourceMilliseconds=120000;
  readonly Stopwatch elapsed=Stopwatch.StartNew();
  readonly int milliseconds,resourceMilliseconds;
  long ordinaryUsed,resourceUsed,checkpoint;
  public bool Loading { get; private set; }
  public CharacterWaitBudget(int milliseconds,int resourceMilliseconds=ResourceMilliseconds) {
   this.milliseconds=milliseconds;this.resourceMilliseconds=resourceMilliseconds;
  }
  public int Remaining {
   get {
    long active=elapsed.ElapsedMilliseconds-checkpoint;
    return (int)(Loading?resourceMilliseconds-resourceUsed-active:milliseconds-ordinaryUsed-active);
   }
  }
  public void Update(bool loading) {
   if(Loading==loading)return;
   long now=elapsed.ElapsedMilliseconds;
   if(Loading)resourceUsed+=now-checkpoint;
   else ordinaryUsed+=now-checkpoint;
   checkpoint=now;Loading=loading;
  }
 }

 // One in-flight evaluation owns the remaining deadline. A slow CDP response is
 // awaited rather than abandoned in favour of another request on the same page.
 public static class StateWait {
  public static async Task<object> Run(Func<int,Task<object>> evaluate,Func<object,bool> ready,int milliseconds,CancellationToken cancellation=default(CancellationToken),Func<object,bool> loadingCharacters=null,int resourceMilliseconds=CharacterWaitBudget.ResourceMilliseconds) {
   if(milliseconds<=0)throw new ArgumentOutOfRangeException("milliseconds");
   var budget=new CharacterWaitBudget(milliseconds,resourceMilliseconds);object last=null;
   while(true) {
    cancellation.ThrowIfCancellationRequested();
    int remaining=budget.Remaining;
    if(remaining<=0)throw new StateWaitTimeoutException(last,false,loadingCharacters:budget.Loading);
    var query=evaluate(remaining);
    using(var timer=CancellationTokenSource.CreateLinkedTokenSource(cancellation)) {
     var deadline=Task.Delay(remaining,timer.Token);
     if(await Task.WhenAny(query,deadline)!=query) {
      query.ContinueWith(t=>{var ignored=t.Exception;},TaskContinuationOptions.OnlyOnFaulted|TaskContinuationOptions.ExecuteSynchronously);
      cancellation.ThrowIfCancellationRequested();
      throw new StateWaitTimeoutException(last,true,loadingCharacters:budget.Loading);
     }
     timer.Cancel();
    }
    cancellation.ThrowIfCancellationRequested();
    try { last=await query; }
    catch(TimeoutException error) { throw new StateWaitTimeoutException(last,true,error,budget.Loading); }
    cancellation.ThrowIfCancellationRequested();
    if(budget.Remaining<=0)throw new StateWaitTimeoutException(last,false,loadingCharacters:budget.Loading);
    if(loadingCharacters!=null)budget.Update(loadingCharacters(last));
    if(ready(last))return last;
    remaining=budget.Remaining;
    if(remaining<=0)throw new StateWaitTimeoutException(last,false,loadingCharacters:budget.Loading);
    await Task.Delay(Math.Min(20,remaining),cancellation);
   }
  }
 }
}
