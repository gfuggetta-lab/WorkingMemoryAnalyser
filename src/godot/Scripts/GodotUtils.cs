using Godot;
using NPOI.OpenXmlFormats.Dml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace godot
{
    public static  class GodotUtils
    {
        public static string ToStr(InputEventKey ev)
        {
            if (ev == null) return string.Empty;
            var s = ev.IsPressed() ? "Down" : "Up";
            return $"key{s}_{ev.Keycode}";
        }

        public static string ToStr(InputEventMouseButton ev)
        {
            if (ev == null) return string.Empty;
            var s = ev.IsPressed() ? "Down" : "Up";
            return $"mouse{s}_{ev.ButtonIndex}";
        }
        public static string ToStr(InputEvent ev)
        {
            if (ev == null)
                return "null";
            else if (ev is InputEventKey kv)
                return ToStr(kv);
            else if (ev is InputEventMouseButton btn)
                return ToStr(btn);
            else
                return ev.ToString();
        }

        public static bool IsMouseWheel(MouseButton ev)
        {
            return ev == MouseButton.WheelUp
                || ev == MouseButton.WheelDown
                || ev == MouseButton.WheelLeft
                || ev == MouseButton.WheelRight;
        }
        public static bool IsMouseWheel(InputEvent ev)
        {
            return (ev is InputEventMouseButton btn)
                && IsMouseWheel(btn.ButtonIndex);
        }
    }
}
