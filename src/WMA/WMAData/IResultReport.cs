using System;
using System.Collections.Generic;
using System.Text;

namespace WMAData
{
    public interface IResultReport
    {
        // Write Date
        // Write Time
        // Write Particiap ID
        // Write Age
        // Write Gender

        void SetExperiment(ExperimentData exp);

        /* todo:
         * 
         * 
        void SetConfig(Configuration cfg);*/
        void TrialEnded(object endTrialData, TrialResults res);


        void WriteToFile(string fileName);
    }


    // todo: add a generic track time data

    public class TrialResults
    {
        // -1: not given; 0: different; 1: same;
        public int observedDataResponseRecord;
        // -1: not given; 0: incorrect; 1: correct
        public int observedDataCorrectResponseRecord;

        // record Reaction Time  between response event
        // and time t1 taken immediately after s4 render command is sent;
        public int responseTimeMs;

        public int s1_onsetTime;
        public int s2_onsetTime;
        public int s3_onsetTime;
        public int s4_onsetTime;
        public int response_onsetTime;
        public int feedback_onsetTime;
        public int blank_onsetTime;    // ( 1000ms after auditory feedback)
        public int TMS_onsetTime;

        public int isRuinedTrial;

        public Dictionary<string, int> onsets = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public List<string> onsetOrder = new List<string>();

        public void Reset()
        {
            observedDataResponseRecord = -1;
            observedDataCorrectResponseRecord = -1;
            responseTimeMs = -1;
            s1_onsetTime = -1;
            s2_onsetTime = -1;
            s3_onsetTime = -1;
            s4_onsetTime = -1;
            response_onsetTime = -1;
            feedback_onsetTime = -1;
            blank_onsetTime = -1;

            TMS_onsetTime = -1;
            isRuinedTrial = 0;

            onsetOrder.Clear();
            onsets.Clear();
        }
    
        public void OnSetTime(string name, int time)
        {
            onsetOrder.Add(name);
            onsets[name] = time;
        }
    }

}
