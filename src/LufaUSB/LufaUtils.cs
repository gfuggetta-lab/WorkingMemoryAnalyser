using System;
using System.Collections.Generic;
using System.Text;

namespace LufaUSB
{
    public static class LufaUtils
    {
        private static StringBuilder _mapStart(bool isOneTime,
            int inputChannel, bool isInputHigh)
        {
            StringBuilder b = new StringBuilder();
            b.Append("M ");
            // ontime
            b.Append(isOneTime ? "1" : "0");
            b.Append(" ");
            // input_event
            b.Append("I ");
            b.Append(inputChannel.ToString());
            b.Append(" ");
            b.Append(isInputHigh ? "1" : "0");
            b.Append(" ");
            return b;
        }


        private static StringBuilder _mapOutDigit(bool isOneTime,
            int inputChannel, bool isInputHigh,
            int set_bits, int clear_bits
            )
        {
            var b = _mapStart(isOneTime, inputChannel, isInputHigh);
            b.Append("O ");
            b.Append(set_bits.ToString());
            b.Append(" ");
            b.Append(clear_bits.ToString());
            b.Append(" ");
            return b;
        }
        public static string MapOutDigit(bool isOneTime,
            int inputChannel, bool isInputHigh,
            int set_bits, int clear_bits
            )
        {
            return _mapOutDigit(isOneTime, inputChannel, isInputHigh, set_bits, clear_bits).ToString();
        }

        public static string MapOutDigit(bool isOneTime,
            int inputChannel, bool isInputHigh,
            int set_bits, int clear_bits,
            int tempBits, int tempTimeMs
            )
        {
            var b = _mapOutDigit(isOneTime, inputChannel, isInputHigh, set_bits, clear_bits);
            b.Append(tempBits.ToString());
            b.Append(" ");
            b.Append(tempTimeMs.ToString());
            return b.ToString();
        }

        public static string MapOutParallel(bool isOneTime,
            int inputChannel, bool isInputHigh,
            int value
            )
        {
            var b = _mapStart(isOneTime, inputChannel, isInputHigh);
            b.Append("P ");
            b.Append(value.ToString());
            return b.ToString();
        }

    }
}
