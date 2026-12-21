using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WMAData
{
    public static class Helpers
    {


        #region Async Experiment Notifier helpers
        public static Task StartExperiment(this IAsyncExperimentNotifier nt)
        {
            return nt.StartExperiment(CancellationToken.None);
        }

        public static Task PrepForMarker(this IAsyncExperimentNotifier nt, int marker)
        {
            return nt.PrepForMarker(marker, CancellationToken.None);
        }

        #endregion
    }
}
