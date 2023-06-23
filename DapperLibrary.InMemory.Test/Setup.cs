using System.Windows.Threading;
using CoreLibrary.Model.Utility.Wait;
using CoreLibrary.Utility.Wait;
using CoreLibrary.WaitUtility;

namespace DapperLibrary.InMemory.Test;

[SetUpFixture]
public class Setup
{
    [OneTimeSetUp]
    public void Build()
    {
        TaskWaiterContainer.Dispatcher = new DispatcherWrapper((Func<DispatcherFrameWrapper>)(() =>
        {
            DispatcherFrame dispatcherFrame = new DispatcherFrame();
            return new DispatcherFrameWrapper((object)dispatcherFrame)
            {
                GetContinue = (Func<bool>)(() => dispatcherFrame.Continue),
                SetContinue = (Action<bool>)(value => dispatcherFrame.Continue = value)
            };
        }), (Action<object>)(f => Dispatcher.PushFrame((DispatcherFrame)f)));

        TaskWaiterContainer.TaskWaiter = TaskWaiter.Instance;
    }
}