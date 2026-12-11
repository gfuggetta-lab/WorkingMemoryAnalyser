using System;
using System.Collections.Generic;
using System.Text;

namespace WMAData
{
    public interface IExperimentCheckResponse
    {
        void ProcessResponse(ResponseButton button, 
            int trialIdx, 
            //out result.observedDataResponseRecord, 
            out bool isCorr);
    }
}
