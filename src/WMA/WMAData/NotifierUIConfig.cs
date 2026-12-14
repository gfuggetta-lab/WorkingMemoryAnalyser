using System;
using System.Collections.Generic;
using System.Text;

namespace WMAData
{
    public class NotifierUIConfig
    {
        public double sizeCm;
        public double offsetXCm;
        public double offsetYCm;

        public int durationMs = 30;

        public static NotifierUIConfig left = new NotifierUIConfig
        {
            sizeCm = 1.0,
            offsetXCm = 2.0,
            offsetYCm = 1.4
        };
    }
}
