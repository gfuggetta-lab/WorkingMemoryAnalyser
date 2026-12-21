using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using BlockSerial;
using WMAData;

namespace LufaUSB
{
    public class LufaNotifier : IAsyncExperimentNotifier, IAsyncTestConn, IDisposable, IExperiementNotifierLufaData
    {
        public const int TimeOutMs = 5;
        public const int MIN_CHANNEL = 0;
        public const int MAX_CHANNEL = 3;

        BlockSerialAsync serial;

        public Action<string> Logger;

        public bool logResponse = false;
        public string dead_time0_photodiode_ms = "100";
        public string dead_time1_photodiode_ms = "100";
        public string dead_time2_button_ms = "100";
        public string dead_time3_button_ms = "100";
        public int PhotodiodeInput = 0;  //input bit number of photodiode

        public string[] fallraise = new string[] { 
            "0", // falling
            "0", // falling
            "0", // falling
            "0"  // falling
        };

        public virtual void Dispose()
        {
            if (serial == null)
                return;
            serial.Dispose();
            serial = null;
        }
        
        public LufaNotifier()
        {

        }

        public LufaNotifier(string serialPort)
        {
            SerialPort sp = new SerialPort(serialPort, 115200, Parity.None, 8, StopBits.One);
            sp.Open();
            serial = new BlockSerialAsync(sp, System.Text.Encoding.ASCII, true);
        }

        private async Task write(string s, CancellationToken cancel, int timeoutMs = TimeOutMs)
        {
            await serial.SendString($"{s}", cancel);
            if (logResponse)
            {
                string rcv = await serial.RecvString(timeoutMs, cancel);
                log(rcv);
            }
        }

        private void log(string s)
        {
            Logger?.Invoke(s);
        }

        public async Task StartExperiment(CancellationToken cancel)
        {
            await write($"X", cancel);
            await write($"D I 0 {dead_time0_photodiode_ms}", cancel);
            await write($"D I 1 {dead_time1_photodiode_ms}", cancel);
            await write($"D I 2 {dead_time2_button_ms}", cancel);
            await write($"D I 3 {dead_time3_button_ms}", cancel);
        }

        public async Task PrepForMarker(int marker, CancellationToken cancel)
        {
            if ((PhotodiodeInput < 0) || (PhotodiodeInput > MAX_CHANNEL))
                return;
            int ch = PhotodiodeInput;
            string fr = fallraise[ch];

            await write($"M 1 I {ch} {fr} P {marker}", cancel);
            await write($"M 1 I {ch} {fr} O 0 0 1 5", cancel);
        }
        public async Task MarkerS1(int marker, CancellationToken cancel)
        {
            // if LUFA USB serial device is present, load it with trigger data
            // i.e. send it a photodiode input-parallel port output mapping.
            //lufaUSBserial.flush;
            //lufaUSBserial.purge;

            //Left photodiode
            // one-shot mapping. Photodiode, falling edge -> Parallel port s1_marker
            await write($"M 1 I {PhotodiodeInput} 0 P {marker}", cancel);
            // one-shot mapping. Photodiode, falling edge -> Digital output 0, 5ms
            await write($"M 1 I {PhotodiodeInput} 0 O 0 0 1 5", cancel);

            //Right photodiode
            // one-shot mapping. Photodiode, falling edge -> Parallel port 251
            await write("M 1 I 1 0 P 251", cancel);

            // one-shot mapping. Photodiode, falling edge -> Digital output 1, 1000ms
            await write("M 1 I 1 0 O 0 0 2 5", cancel);
        }

        public async Task MarkerS2(int marker, CancellationToken cancel)
        {
            // one-shot mapping. Photodiode, falling edge -> Parallel port s1_marker
            await write($"M 1 I {PhotodiodeInput} 0 P {marker}", cancel);
            // one-shot mapping. Photodiode, falling edge -> Digital output 0, 5ms
            await write($"M 1 I {PhotodiodeInput} 0 O 0 0 1 5", cancel);

        }

        public async Task MarkerS3(int marker, CancellationToken cancel)
        {
            // one-shot mapping. Photodiode, falling edge -> Parallel port s1_marker
            await write($"M 1 I {PhotodiodeInput} 0 P {marker}", cancel);
            // one-shot mapping. Photodiode, falling edge -> Digital output 0, 5ms
            await write($"M 1 I {PhotodiodeInput} 0 O 0 0 1 5", cancel);
        }
        public async Task MarkerS4(int marker, CancellationToken cancel)
        {
            //log("");
            //log("TrialNo = ' + inttostr(TrialNo) + '. S4');
            //log("1.......");
            await write($"M 1 I {PhotodiodeInput} 0 P {marker}", cancel);

            // one-shot mapping. Photodiode, falling edge -> Digital output 4, 1000ms
            //log("2.......");
            // one-shot mapping. Photodiode, falling edge -> Digital output 0, 5ms
            await write($"M 1 I {PhotodiodeInput} 0 O 0 0 1 5", cancel);

            //log("3.......");
            // set up one-shot IO mapping :Input 2 falling edge -> parallel port 252
            await write($"M 1 I 2 0 P 252", cancel);

            //log("4.......");
            // one-shot mapping. Input 2 falling edge -> Digital output 5, 1000ms
            await write("M 1 I 2 0 O 0 0 4 5", cancel);

            //log("5.......");
            // set up one-shot IO mapping :Input 3 falling edge -> parallel port 253
            await write("M 1 I 3 0 P 253", cancel);

            //log("6.......");
            // one-shot mapping. Input 2 falling edge -> Digital output 2, 1000ms
            await write("M 1 I 3 0 O 0 0 8 5", cancel);

        }
        public async Task Feedback(bool isCorrect, CancellationToken cancel)
        {
            if (isCorrect)
            {
                // set up one-shot IO mapping :photodiode  falling edge -> parallel triggerStationData
                // lufaUSBserial.sendstring( 'M 1 I '+inttostr(lufaUSBserialPhotodiodeInput)+' 0 P 254' );
                //log("");
                //log("TrialNo = ' + inttostr(TrialNo) + '. Feedback correct");
                //lufaUSBserial.flush;
                //lufaUSBserial.purge;
                // one-shot mapping. Photodiode, falling edge -> Parallel port correct
                await write($"M 1 I {PhotodiodeInput} 0 P 254", cancel);

                // one-shot mapping. Photodiode, falling edge -> digital out 4, 5ms
                await write($"M 1 I {PhotodiodeInput} 0 O 0 0 16 5", cancel);
            }
            else
            {
                // set up one-shot IO mapping :photodiode  falling edge -> parallel triggerStationData
                //lufaUSBserial.sendstring( 'M 1 I '+inttostr(lufaUSBserialPhotodiodeInput)+' 0 P 255' );

                //log("");
                //log("TrialNo = ' + inttostr(TrialNo) + '. Feedback incorrect");
                //lufaUSBserial.flush;
                //lufaUSBserial.purge;
                // one-shot mapping. Photodiode, falling edge -> Parallel port incorrect
                await write($"M 1 I {PhotodiodeInput} 0 P 255", cancel);

                // one-shot mapping. Photodiode, falling edge -> digital out 5, 5ms
                await write($"M 1 I {PhotodiodeInput} 0 O 0 0 32 5", cancel);
            }
        }

        public async Task Ping(CancellationToken cancel)
        {
            await StartExperiment(cancel);
            await write($"M 0 I {PhotodiodeInput} 1 P 1", cancel, 10);
            await write($"M 1 I {PhotodiodeInput} 0 P 200", cancel, 10000);
        }

        // The configuration is applied only with StartExperiment call
        public void SetLufaData(LufaConfig cfg)
        {
            dead_time0_photodiode_ms = cfg.Ch0DeadMs.ToString();
            dead_time1_photodiode_ms = cfg.Ch1DeadMs.ToString();
            dead_time2_button_ms = cfg.Ch2DeadMs.ToString();
            dead_time3_button_ms = cfg.Ch3DeadMs.ToString();
            fallraise[0] = FallRaise(cfg.Ch0IsRising);
            fallraise[1] = FallRaise(cfg.Ch1IsRising);
            fallraise[2] = FallRaise(cfg.Ch2IsRising);
            fallraise[3] = FallRaise(cfg.Ch3IsRising);
        }

        public static string FallRaise(bool isRising)
        {
            return isRising ? "1" : "0";
        }

    }
}

