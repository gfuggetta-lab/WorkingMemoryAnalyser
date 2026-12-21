using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WMAData;
using static godot.WMAUtils;

namespace godot.Scripts
{
    public class LoggingNotifier : IAsyncExperimentNotifier
    {
        public Task StartExperiment(CancellationToken cancel)
        {
            log($"NOTIFIER: Start Trial");
            return Task.CompletedTask;
        }
        public Task MarkerS1(int marker, CancellationToken cancel)
        {
            log($"NOTIFIER: marker S1");
            return Task.CompletedTask;
        }
        public Task MarkerS2(int marker, CancellationToken cancel)
        {
            log($"NOTIFIER: marker S2");
            return Task.CompletedTask;
        }
        public Task MarkerS3(int marker, CancellationToken cancel)
        {
            log($"NOTIFIER: marker S3");
            return Task.CompletedTask;
        }
        public Task MarkerS4(int marker, CancellationToken cancel)
        {
            log($"NOTIFIER: marker S4");
            return Task.CompletedTask;
        }
        public Task Feedback(bool isCorrect, CancellationToken cancel)
        {
            log($"NOTIFIER: feedback is correct = {isCorrect}");
            return Task.CompletedTask;
        }
        public Task PrepForMarker(int marker, CancellationToken cancel)
        {
            log($"NOTIFIER: prep for marker: {marker}");
            return Task.CompletedTask;
        }
    }
}
