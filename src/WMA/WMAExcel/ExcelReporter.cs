using Org.BouncyCastle.Utilities.Encoders;
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using WMAData;

namespace WMAExcel
{
    public class ExcelReporter : IResultReport
    {
        public static CultureInfo UK_Format = new CultureInfo("en-GB");
        StringBuilder text = new StringBuilder();

        private int constant_error_time;

        public string experimentName = "";
        public string currentDate = "";
        public string currentTime = "";

        // The selected Trial Order number (X from the "InputData_X" file name)
        // <= 0 - means okay to randomly select the proper one!
        public int trialOrderFileNo = 0;

        public string participantID = "";
        public string age = "";
        public string sex = "";
        public string handedness = "";
        public string displayType = "";
        // Added for WriteTrial: Pascal writes observerNo from a global variable.
        public int observerNo;

        List<string> trialColumns = new List<string>();
        List<string> responseSections = new List<string>();
        public ExcelReporter(ExcelConfig cfg, ExcelInputData inputData)
        {
            // The "configuration file" and the selected "InputData_X" sheet
            SetExcelData(cfg, inputData);
        }
        
        public void SetExcelData(ExcelConfig cfg, ExcelInputData trials)
        {
            if (trials != null)
            {
                trialColumns.AddRange(trials.TrialDataNames);
            }
            string tr = trials.Sequence_of_Events_of_a_trial;
            string[] trarr = tr.Split(new string[] { ",", " " }, StringSplitOptions.RemoveEmptyEntries);
            foreach(var sect in trarr)
            {
                responseSections.Add($"{sect}_onsetime");
                if (sect.StartsWith("R", StringComparison.OrdinalIgnoreCase))
                {
                    //responseSections.Add($"{sect}_response_timems");
                    responseSections.Add($"{sect}_response_onsettime");
                }
                else if (sect.StartsWith("FB", StringComparison.OrdinalIgnoreCase))
                {
                    //responseSections.Add($"{sect}_response_timems");
                    responseSections.Add($"{sect}_response");
                    responseSections.Add($"{sect}_Accuracy");
                }
            }


            int.TryParse(cfg.RT_constant_error_ms, out constant_error_time);

            AppendLine("Experiment:", "");
            AppendLine("N_trials_before_pause_training:", cfg.N_trials_before_pause_training);
            //AppendLine("N_trials_before_pause_main:", cfg.N_trials_before_pause_main);
            AppendLine("Instructions_ODD_participants:", cfg.Instructions_ODD_participants);
            AppendLine("Instructions_EVEN_participants:", cfg.Instructions_EVEN_participants);
            //AppendLine("Pause_background_circle_colour:\t", FormatColor(cfg.Pause_background_circle_colour));
            //AppendLine("Run_background_circle_colour:\t", FormatColor(cfg.backgroundCircleColor));
            //AppendLine("Fixation_colour:\t", FormatColor(cfg.Fixation_colour));
            //AppendLine("Placeholders_colour:\t", FormatColor(cfg.Placeholders_colour));
            //AppendLine("Incorrect_feedback_colour:\t", FormatColor(cfg.Incorrect_feedback_colour));
            //AppendLine("Correct_feedback_colour:\t", FormatColor(cfg.Correct_feedback_colour));
            AppendLine();

            AppendField("Experiment");
            AppendField("Date");
            AppendField("Start_Time");
            AppendField("Trial_Order_File_No");
            AppendField("ParticipantID");
            AppendField("Age");
            AppendField("sex");
            AppendField("Handedness");
            AppendField("Display_Type");
            AppendField("Observer_number");
            AppendField("session_no");
            for (int i = 0; i < trialColumns.Count; i++)
            {
                AppendField(Utils.ColumnNameNormalize(trialColumns[i]));
            }

            for (int i = 0; i < responseSections.Count; i++)
            {
                AppendField(responseSections[i]);
            }
            //AppendField("response_onsettime");
            AppendField("user_paused_the_trial");

            // AppendField("response");
            // AppendField("Accuracy");

            // AppendField("RT_ms");
            // AppendField("RT_ms_minus_constant_error");
            AppendLine();
        }


        public void SetExperiment(ExperimentData exp)
        {
            experimentName = exp.ExperimentName;
            currentDate = exp.TimeStamp.ToString(UK_Format.DateTimeFormat.ShortDatePattern, UK_Format.DateTimeFormat);
            currentTime = exp.TimeStamp.ToString(UK_Format.DateTimeFormat.ShortTimePattern, UK_Format.DateTimeFormat);
            //trialOrderFileNo = exp.tria
            participantID = exp.ParticipantId;
            age = exp.Age;
            sex = exp.Sex;
            handedness = exp.Handedness;
            trialOrderFileNo = exp.TrialOrderNum;
            displayType = exp.DisplayType;
        }
        
        public void ExcelTrialEnded(ExcelTrialRow endTrialData, TrialResults res)
        {
            if (endTrialData == null)
                return;

            AppendField(experimentName);
            AppendField(currentDate);
            AppendField(currentTime);
            AppendField(trialOrderFileNo);
            AppendField(participantID);
            AppendField(age);
            AppendField(sex);
            AppendField(handedness);
            AppendField(displayType);
            AppendField(observerNo);
            AppendField(""); // session_no


            int wt = endTrialData.dataList.Count;
            wt = Math.Min(wt, trialColumns.Count);
            for (int i = 0; i < wt; i++)
            {
                AppendField(endTrialData.dataList[i]);
            }

            while (wt < trialColumns.Count) // this loop should never happen!
            {
                AppendField("");
                wt++;
            }
            for (int i = 0; i < responseSections.Count; i++)
            {
                string n = responseSections[i];
                if (!res.onsets.TryGetValue(n, out var v))
                    v = -1;
                AppendField(v);
            }
            //AppendField(res.response_onsetTime); // response_onsetTime
            AppendField(res.isRuinedTrial); // user_paused_the_trial

            // AppendField(res.observedDataResponseRecord); // response 
            // AppendField(res.observedDataCorrectResponseRecord); // Accuracy

            // AppendField(res.responseTimeMs); // RT_ms
            // // RT_ms_minus_constant_error
            // if (res.observedDataResponseRecord < 0)  // RT_ms_minus_constant_error
            //     AppendField(-1);
            // else
            //     AppendField(res.responseTimeMs - constant_error_time);



            text.AppendLine();

        }

        public void TrialEnded(object endTrialData, TrialResults res)
        {
            ExcelTrialEnded(endTrialData as ExcelTrialRow, res);
        }

        public void WriteToFile(string fileName)
        {
            var repText = text.ToString();
            File.WriteAllText(fileName, repText);
        }

        private void AppendField(object value)
        {
            text.Append(value);
            text.Append('\t');
        }
        private void AppendLine()
        {
            text.AppendLine();
        }
        private void AppendLine(string name, object value)
        {
            text.Append(name);
            text.Append('\t');
            text.Append(value);
            text.AppendLine();
        }
    }
}
