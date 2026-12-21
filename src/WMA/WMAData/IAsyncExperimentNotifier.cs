using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WMAData
{
    // The async interface for the flow notifier.
    public interface IAsyncExperimentNotifier
    {
        Task StartExperiment(CancellationToken cancel);
        Task PrepForMarker(int marker, CancellationToken cancel);
    }

    public interface IAsyncTestConn
    {
        Task Ping(CancellationToken canel);
    }

    public interface IUIAwareNotifier
    {
        bool isUIPrepNeeded();
    }


}
