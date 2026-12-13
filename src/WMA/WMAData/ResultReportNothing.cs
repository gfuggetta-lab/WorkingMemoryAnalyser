using System;
using System.Collections.Generic;
using System.Text;

namespace WMAData
{
    public class ResultReportNothing : IResultReport
    {
        public void SetExperiment(ExperimentData exp)
        {

        }

        public void TrialEnded(object endTrialData, TrialResults res)
        {

        }

        public void WriteToFile(string fn)
        {

        }
    }
}
