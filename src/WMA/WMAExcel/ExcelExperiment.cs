using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using NPOI.SS.UserModel;
using WMAData;
using static WMAExcel.Utils;
using static WMAExcel.ExcelToWMA;
using System.IO;
using NPOI.Util;

namespace WMAExcel
{
    public class ExcelExperiment : IExperimentData, IExperimentDataSetLog, IExperimentDataLufa
    {
        public ILogger log;
        public ExcelConfig cfg = null;
        public List<ExcelInputData> inputData = new List<ExcelInputData>();
        public Dictionary<int, ExcelInputData> inputDataLk = new Dictionary<int, ExcelInputData>();
        public int[] inputNums;
        int inputDataNum;

        public void SetLog(ILogger log)
        {
            this.log = log;
        }
        public bool LoadFromFile(string fn)
        {
            IWorkbook workbook = null;
            using (FileStream fs = new FileStream(fn, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                workbook = WorkbookFactory.Create(fs);
            }
            if (workbook == null)
            {
                log.warn($"failed to load the workbook: {fn}");
                return false;
            }

            var cnt = workbook.NumberOfSheets;
            log.debug($"{workbook.GetType().Name}");

            cfg = null;
            for (int i = 0; i<cnt; i++)
            {
                var sh = workbook.GetSheetAt(i);
                
                log.debug($"{sh.SheetName} -> {IsConfigSheet(sh.SheetName)}");
                

                if ((cfg == null) &&(IsConfigSheet(sh.SheetName)))
                {
                    //log.debug("parsing config");
                    cfg = new ExcelConfig();
                    ParseConfig(sh, cfg, log);
                } 
                else if (IsInputDataSheet(sh.SheetName, out var inpIdx))
                {
                    //log.debug("parsing input data");
                    var data = new ExcelInputData();
                    data.Index = inpIdx;
                    ParseInputData(sh, data);
                    inputData.Add(data);
                    inputDataLk[data.Index] = data;
                }
            }

            List<int> indicies = new List<int>();
            foreach (var data in inputData)
                indicies.Add(data.Index);
            inputNums = indicies.ToArray();

            return ((cfg != null) || (inputData.Count > 0));
        }

        public string GetOverview()
        {
            return ConvertOverview(cfg.Overview);
        }

        public int[] GetInputDataListSync()
        {
            return inputNums;
        }

        public bool SelectInputdata(int inputNum)
        {
            if (!inputDataLk.ContainsKey(inputNum))
            {
                inputDataNum = -1;
                return false;
            }
            else
            {
                inputDataNum = inputNum;
                return true;
            }
        }

        public string GetKeyboardCsv()
        {
            // using per TrialOrder
            return "";
        }
        public void GetPreloadImages(List<string> names)
        {
            if (names == null)
                return;

            var existing = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                if (!string.IsNullOrWhiteSpace(name))
                    existing[name.Trim()] = true;
            }

            if (inputDataNum <= 0)
                return;

            if (!inputDataLk.TryGetValue(inputDataNum, out var inp))
                return;

            foreach (var trial in inp.Trials)
            {
                if (trial == null)
                    continue;

                trial.Populate();

                if (trial.objects == null)
                    continue;

                foreach (var obj in trial.objects)
                {
                    if (obj == null)
                        continue;

                    if (!string.Equals(obj.Type, "Picture", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (string.IsNullOrWhiteSpace(obj.Object))
                        continue;

                    string imageName = obj.Object.Trim();
                    if (existing.ContainsKey(imageName))
                        continue;

                    existing[imageName] = true;
                    names.Add(imageName);
                }
            }
        }
        public void GetPreloadFonts(List<string> names)
        {
            if (names == null)
                return;

            var existing = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                if (!string.IsNullOrWhiteSpace(name))
                    existing[name.Trim()] = true;
            }

            if (cfg == null || cfg.Fonts == null)
                return;

            foreach (var font in cfg.Fonts.Values)
            {
                if (string.IsNullOrWhiteSpace(font.name))
                    continue;

                string fontName = font.name.Trim();
                if (existing.ContainsKey(fontName))
                    continue;

                existing[fontName] = true;
                names.Add(fontName);
            }
        }
        public void GetPreloadSounds(List<string> names)
        {
            if (names == null)
                return;

            var existing = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var name in names)
            {
                if (!string.IsNullOrWhiteSpace(name))
                    existing[name.Trim()] = true;
            }

            if (inputDataNum <= 0)
                return;

            if (!inputDataLk.TryGetValue(inputDataNum, out var inp))
                return;

            foreach (var trial in inp.Trials)
            {
                if (trial == null)
                    continue;

                trial.Populate();

                if (trial.events == null)
                    continue;

                foreach (var ev in trial.events)
                {
                    if (ev == null)
                        continue;

                    if (string.IsNullOrWhiteSpace(ev.Sound))
                        continue;

                    foreach (string sound in CsvKeysToArray(ev.Sound))
                    {
                        if (string.IsNullOrWhiteSpace(sound))
                            continue;

                        string soundName = sound.Trim();
                        if (existing.ContainsKey(soundName))
                            continue;

                        existing[soundName] = true;
                        names.Add(soundName);
                    }
                }
            }
        }

        public bool SchedulePlaylist(TrialMonitor display, PlayList playList, out int trialCount)
        {
            trialCount = 0;
            if (inputDataNum <= 0) 
                return false;
            if (!inputDataLk.TryGetValue(inputDataNum, out var inp))
                return false;

            Scheduler sch = new Scheduler();
            sch.log = log;
            sch.display = display;
            sch.dst = playList;
            sch.inp = inp;
            sch.cfg = cfg;

            // runtime backgtround
            ExcelTrialObject back = new ExcelTrialObject();
            back.Type = inp.Background_Type;
            back.Object = inp.Background_Object;
            back.Size = inp.Background_diameter_deg;
            back.ColorTriplet = cfg.Run_background_shape_colour;
            var itm = sch.AllocItem(back, -1, 0);

            // paused background
            back.Type = inp.Background_Type;
            back.Object = inp.Background_Object;
            back.Size = inp.Background_diameter_deg;
            back.ColorTriplet = cfg.Pause_background_shape_colour;
            itm = sch.AllocItem(back, -1, 0);
            itm.cond = PlayItemCond.Paused; 


            var seqList = Utils.GetSequenceList(inp.Sequence_of_Events_of_a_trial);
            double timeOfs = 0;
            trialCount = inp.Trials.Count;

            for(int tidx = 0; tidx < trialCount; tidx++)
            {
                var t = inp.Trials[tidx];
                t.Populate();

                if (t.PauseMessageIdx >= 0)
                {
                    if (!cfg.Messages.TryGetValue(t.PauseMessageIdx, out var msgstr))
                        msgstr = $"Message {t.PauseMessageIdx}";

                    if (!string.IsNullOrWhiteSpace(msgstr))
                    {
                        var txt = playList.AddText(msgstr, "Arial.ttf", ColorFloat.White, timeOfs, 0.001)
                            .SetPos(PlayItemPos.Center, 0);
                        txt.fontSizePx = (int)Math.Round(2.0 * (display.widthPx / display.widthCm) * (57.0 / 57.0));
                    }

                    if (t.PauseMessageIdx == 0)
                        playList.WaitMouse(timeOfs);
                    else
                        playList.WaitInput(timeOfs);
                    timeOfs += 0.001;
                }

                playList.StartTrial($"trial {tidx}", timeOfs);
                for (int i = 0; i < seqList.Count; i++)
                {
                    var nm = seqList[i];
                    string nx;
                    // todo: if "C", then skip
                    if (i < seqList.Count - 1)
                        nx = seqList[i + 1];
                    else
                        nx = "";
                    sch.ScheduleEvent(t, nm, ref timeOfs, nx);
                }
                playList.EndTrial($"trial {tidx}", timeOfs, t);
            }
            return true;
        }

        // The class is used just not simplify the pass of the internal variables
        private class Scheduler
        {
            public ILogger log;
            public string fallbackFont = "arial.ttf";

            public double distanceCm = 57;
            internal TrialMonitor display;
            internal PlayList dst;
            internal ExcelInputData inp;
            internal ExcelConfig cfg;

            private double DegToCmSize(string deg)
            {
                return DegToCmSize(ToDouble(deg));
            }

            private double DegToCmSize(double deg)
            {
                return (deg * (Math.PI / 180.0)) * distanceCm;
            }


            public static double GetAngleRadFromVtxCount(int vtxCount)
            {
                // ressetting to zero
                double res = Math.PI / 4;
                switch (vtxCount)
                {
                    case 0:
                    case 1:
                        // one vertex on top
                        return res; 
                    case 2:
                    case 4:
                    case 6:
                    case 8:
                    case 9: // 9 is inconsistent, but it's in the requirements
                        return res + Math.PI / vtxCount; 
                    default:
                        return res + 2 * Math.PI / vtxCount;
                }
            }

            static readonly PlayItemCond[] itcnd = new PlayItemCond[] 
            { 
                PlayItemCond.Correct, 
                PlayItemCond.Incorrect, 
                PlayItemCond.Ommission 
            };

            static readonly PlayItemType[] notifyAct = new PlayItemType[]
            {      
                PlayItemType.NotifyFeedbackCorrect,
                PlayItemType.NotifyFeedbackIncorrect,
                PlayItemType.NotifyFeedbackOmit
            };

            private void ScheduleEventObjects(
                ExcelTrialRow trial,
                string evName,
                ExcelInputEvent evInp,
                ExcelTrialEvent evTr, 
                bool isFeedback, 
                double timeOfs, double duration, 
                PlayItemCond forceCond = PlayItemCond.None)
            {
                // event sound
                if (!string.IsNullOrWhiteSpace(evTr.Sound))
                {
                    if (isFeedback)
                    {
                        string[] sfx = Utils.CsvKeysToArray(evTr.Sound);

                        for (int i = 0; i < itcnd.Length; i++)
                        {
                            if (i < sfx.Length)
                            {
                                var it = dst.AddSound(sfx[i], timeOfs);
                                it.cond = itcnd[i];
                            }
                        }
                    }
                    else
                    {
                        var itm = dst.AddSound(evTr.Sound, timeOfs);
                        itm.cond = forceCond;
                    }
                }

                // visual objects
                List<int> lvlIdx = new List<int>();
                lvlIdx.AddRange(evInp.levels.Keys);
                lvlIdx.Sort();

                foreach (var lidx in lvlIdx)
                {
                    var lvl = evInp.levels[lidx];
                    int totalVtx = lvl.VertCount;
                    double offsetAngle = GetAngleRadFromVtxCount(totalVtx);
                    
                    double radius = DegToCmSize(Convert.ToDouble(lvl.EccentriciyDeg));

                    for (int i = 1; i <= lvl.ObjCount; i++)
                    {

                        // Normally, it's 1 object in the array
                        // but for the feed-back it's an array of 3 objects, with diff condition
                        if (!trial.objectsLk.TryGetValue($"{evName}_{lvl.LevelName}_O{i}", out var objArr))
                            continue;


                        if (objArr.Length == 3)
                        {
                            // conditions
                            foreach (var cobj in objArr)
                            {
                                var st = AllocItem(cobj, duration, timeOfs);
                                if (st != null)
                                {
                                    st = PositionItem(st, cobj, totalVtx, radius);
                                    st.cond = ToCond(cobj.Condition);
                                }
                            }
                        }
                        else if (objArr.Length > 0)
                        {
                            // stimuli
                            var st = AllocItem(objArr[0], duration, timeOfs);
                            st = PositionItem(st, objArr[0], totalVtx, radius);
                            if (st != null)
                            {
                                st.cond = forceCond;
                                st.angleOfsRad = offsetAngle;
                            }
                        }
                    }
                }

            }

            public void ScheduleEvent(ExcelTrialRow trial, string evName, ref double timeOfs, string nextEvent)
            {
                if (!inp.Events.TryGetValue(evName, out var evInp))
                    return;


                trial.eventsLk.TryGetValue(evName, out var evTr);
                
                if (evTr == null)
                    evTr = ExcelTrialEvent.Empty;
                // C event is used as "place holders" and dot, which is applied at every ISI
                if (!inp.Events.TryGetValue("C", out var CInp))
                    return;

                trial.eventsLk.TryGetValue("C", out var CTr);
                if (CTr == null)
                    CTr = ExcelTrialEvent.Empty;

                double duration = 0;
                if (evTr != null)
                    duration = ToDouble(evTr.Duration);

                bool wantResponse = evName.StWith("R");
                bool isFeedback = (!wantResponse) && evName.StWith("FB");

                if (wantResponse && (duration == 0)) // response
                {
                    if (trial.eventsLk.TryGetValue(evInp.link_to_stimulus, out var evResp))
                    {
                        duration = ToDouble(evResp.Response_time);
                    }
                }

                var sctStart = dst.StartSection(evName, timeOfs, duration);

                if (wantResponse)
                {
                    var r = dst.ReadResponse(timeOfs, duration, evName);
                    r.responseKeys = CsvKeysToArray(evInp.allowed_keys_to_respond);
                    r.correctKeys = CsvKeysToArray(evTr.Correct_response);
                    //evInp.allowed_keys_to_respond

                    foreach(var ev in inp.Events.Values)
                    {
                        if (string.Compare(ev.link_to_response,evName, true)==0)
                        {
                            r.feedBackSectCode = ev.Name;
                            break;
                        }
                    }
                    r.respondingToCode = evInp.link_to_stimulus;
                }

                if (isFeedback)
                {
                    // the code of feedback
                    var fdb = dst.CheckResponse(timeOfs, evName);

                    List<int> cndMarkers = new List<int>(itcnd.Length);
                    int defCondMarker = 0;
                    string m = evTr.Marker;
                    string[] mrks = Utils.StringToMarkers(m);

                    foreach(var mstr in mrks)
                    {
                        if (int.TryParse(mstr, out var mint))
                        {
                            cndMarkers.Add(mint);
                            if (mrks.Length == 1)
                                defCondMarker = mint;
                        }
                        else
                            cndMarkers.Add(0);
                    }
                    while (cndMarkers.Count < itcnd.Length)
                        cndMarkers.Add(defCondMarker);

                    // Schedule "C" portion for 3 times
                    int idx = 0;
                    foreach (var cnd in itcnd)
                    {
                        var markerByCond = dst.AddNotify(timeOfs, notifyAct[idx], cndMarkers[idx]);
                        markerByCond.cond = cnd;
                        markerByCond.text = evName; // the name of the feedback that must be checked
                        ScheduleEventObjects(trial, "C", CInp, CTr, false, timeOfs, duration, cnd);
                        idx++;
                    }
                }
                else
                {
                    int.TryParse(evTr.Marker, out sctStart.markerValue);

                    if (sctStart.markerValue > 255)
                    {
                        log.LogInformation($"...marker value: {sctStart.markerValue}");
                    }


                    ScheduleEventObjects(trial, "C", CInp, CTr, false, timeOfs, duration);
                }

                ScheduleEventObjects(trial, evName, evInp, evTr, isFeedback, timeOfs, duration);

                timeOfs += duration;

                // ISI (fade)
                duration = ToDouble(evTr.ISI);
                if (duration > 0)
                {
                    dst.StartSection($"{evName}>{nextEvent}", timeOfs, duration);

                    // ISI is never a feedback
                    ScheduleEventObjects(trial, "C", CInp, CTr, false, timeOfs, duration);

                    timeOfs += duration;
                }
            }

            public PlayItem PositionItem(PlayItem item, ExcelTrialObject obj, int totalVtx, double radius)
            {
                if (item == null) return null;
                // position!
                if (IsCenterPos(obj.Position))
                {
                    item.SetPos(PlayItemPos.Center, 0.0f);
                }
                else
                {
                    var vpos = ParseVertexPos(obj.Position);
                    item.pos = PlayItemPos.OneOfCount;
                    item.posOther = vpos;
                    // posOther must start from 0. The data given in the file starts with 1
                    if (item.pos > 0)
                        item.posOther--; 
                    item.posCount = totalVtx;
                    item.posDistanceCm = radius;
                }
                return item;
            }

            ColorFloat GetColorFromConfig(string clr)
            {
                if (string.IsNullOrWhiteSpace(clr))
                    return ColorFloat.Black;

                if (string.Compare(clr, "n/a", true) ==0)
                    return ColorFloat.White;

                ColorFloat def = ColorFloat.Black;
                if (!int.TryParse(clr, out var cidx))
                    return def;
                if (!cfg.Shapes_text_colour.TryGetValue(cidx, out var str))
                    return def;

                if (!TryParseColor(str, out var result))
                    return def;
                return result;
            }

            public PlayItem AllocItem(ExcelTrialObject obj, double duration, double timeOfs)
            {
                PlayItem result = null;
                ColorFloat clr;
                if (!string.IsNullOrEmpty(obj.ColorTriplet))
                    TryParseColor(obj.ColorTriplet, out clr);
                else
                    clr = GetColorFromConfig(obj.Colour);

                if (obj.Type == "Shape")
                {
                    // special cas for the shape!
                    if (string.Compare(obj.Object, "Circular_Placeholder", true)==0)
                    {
                        // tood: 0.05 is a hard-coded value from the "text" version
                        result = dst.AddCircleHollow(
                            DegToCmSize(obj.Size)/2.0, clr, timeOfs, duration);
                        result.lineWidthCm = DegToCmSize(0.05);
                    }
                    else
                    { 
                        TryGetNumber(obj.Object, "", out var nm);
                        result = dst.AddByShape(
                            nm,
                            DegToCmSize(obj.Size),
                            DegToCmSize(obj.Size),
                            clr,
                            timeOfs, duration);
                    }
                }
                else if (obj.Type.StWith("Text_Font_"))
                {
                    // try to get font!
                    TryGetNumber(obj.Type, "Text_Font_", out var f);

                    string font = fallbackFont;
                    bool hasFont;
                    hasFont = cfg.Fonts.TryGetValue(f, out var fd);
                    if (hasFont)
                        font = fd.name;
                    else
                        log.warn($"failed to find log: {f}");

                    // todo: font size! and font style
                    result = dst.AddText(obj.Object, font, clr, timeOfs, duration);
                    if (hasFont)
                        result.SetFont(fd.name, fd.size);
                }
                else if (obj.Type.StWith("Picture"))
                {
                    result = dst.AddImageByName(
                        obj.Object, 
                        DegToCmSize(obj.Size), 
                        clr, timeOfs, duration);
                }
                return result;
            }
        }

        public bool UseOmission()
        {
            return true;
        }

        public IResultReport PrepareReport()
        {
            if (!inputDataLk.TryGetValue(inputDataNum, out var inp))
                return null;

            return new ExcelReporter(cfg, inp);
        }

        public static bool IsRising(string s)
        {
            return string.Compare(s, "rising", true) == 0;
        }

        public static int GetDeadMs(string s, int def)
        {
            if (!int.TryParse(s, out var res))
                return def;
            return res;
        }
        public LufaConfig GetLufaData()
        {
            LufaConfig lufa = new LufaConfig();
            cfg.LUFA_USB_CDC_Interrupt.TryGetValue(0, out var l0);
            cfg.LUFA_USB_CDC_Interrupt.TryGetValue(0, out var l1);
            cfg.LUFA_USB_CDC_Interrupt.TryGetValue(0, out var l2);
            cfg.LUFA_USB_CDC_Interrupt.TryGetValue(0, out var l3);
            if (l0 != null)
            {
                lufa.Ch0IsRising = IsRising(l0.mode);
                lufa.Ch0DeadMs = GetDeadMs(l0.dead_ms, lufa.Ch0DeadMs);
            }
            if (l1 != null)
            {
                lufa.Ch1IsRising = IsRising(l1.mode);
                lufa.Ch1DeadMs = GetDeadMs(l1.dead_ms, lufa.Ch1DeadMs);
            }
            if (l2 != null)
            {
                lufa.Ch2IsRising = IsRising(l2.mode);
                lufa.Ch2DeadMs = GetDeadMs(l2.dead_ms, lufa.Ch2DeadMs);
            }
            if (l3 != null)
            {
                lufa.Ch3IsRising = IsRising(l3.mode);
                lufa.Ch3DeadMs = GetDeadMs(l3.dead_ms, lufa.Ch3DeadMs);
            }
            return lufa;
        }
    }
}
