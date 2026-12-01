using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace FocusPulse.Tools
{
    // Exercises the JavaScriptSerializer shim the same way the app does.
    public static class JsonShimCheck
    {
        public static int Main()
        {
            int failures = 0;

            // 1. DaySummary round trip (arrays serialize as JSON arrays).
            DaySummary s = new DaySummary();
            s.Date = "2026-11-10";
            s.TotalActiveSeconds = 3600;
            s.FocusWorkSeconds = 2700;
            s.GeneralSeconds = 600;
            s.DistractionSeconds = 300;
            s.WindowSwitches = 42;
            s.AppDurations["Code.exe"] = 1234;
            s.AppDurations["chrome.exe:GitHub"] = 500;
            s.ProjectDurations["Development"] = 3600;
            s.HourlyActiveSeconds[9] = 1800;
            s.HourlyFocusSeconds[9] = 1500;

            JavaScriptSerializer ser = new JavaScriptSerializer();
            string json = ser.Serialize(s);
            Dictionary<string, object> dict = ser.Deserialize<Dictionary<string, object>>(json);
            if (dict == null) { Console.WriteLine("FAIL: metrics not a dictionary"); return 1; }
            if (Convert.ToString(dict["Date"]) != "2026-11-10") { Console.WriteLine("FAIL: Date"); failures++; }
            if (Convert.ToDouble(dict["FocusWorkSeconds"]) != 2700) { Console.WriteLine("FAIL: FocusWorkSeconds"); failures++; }
            Dictionary<string, object> apps = dict["AppDurations"] as Dictionary<string, object>;
            if (apps == null || Convert.ToDouble(apps["chrome.exe:GitHub"]) != 500) { Console.WriteLine("FAIL: AppDurations"); failures++; }
            object[] hourly = dict["HourlyActiveSeconds"] as object[];
            if (hourly == null || Convert.ToDouble(hourly[9]) != 1800) { Console.WriteLine("FAIL: HourlyActiveSeconds"); failures++; }

            // 2. Legacy-style manual restore of a stored file (ints + doubles mix).
            Dictionary<string, object> restored = ser.Deserialize<Dictionary<string, object>>(json);
            if (restored == null) { Console.WriteLine("FAIL: restored null"); return 1; }
            DaySummary copy = new DaySummary();
            copy.Date = Convert.ToString(restored["Date"]);
            copy.TotalActiveSeconds = Convert.ToDouble(restored["TotalActiveSeconds"]);
            if (Math.Abs(copy.TotalActiveSeconds - 3600) > 0.001) { Console.WriteLine("FAIL: restore active"); failures++; }

            // 3. Tasks list round trip.
            List<FocusTaskItem> tasks = new List<FocusTaskItem>();
            tasks.Add(new FocusTaskItem { Title = "Ship v2.0", Priority = "High", PomodorosCompleted = 2 });
            tasks.Add(new FocusTaskItem { Title = "Review metrics", Priority = "Low", IsCompleted = true });
            string tasksJson = ser.Serialize(tasks);
            Dictionary<string, object>[] taskDicts = (Dictionary<string, object>[])ser.Deserialize<Dictionary<string, object>[]>(tasksJson);
            if (taskDicts == null || taskDicts.Length != 2) { Console.WriteLine("FAIL: tasks round trip"); failures++; }
            else if (Convert.ToString(taskDicts[0]["Title"]) != "Ship v2.0") { Console.WriteLine("FAIL: task title"); failures++; }

            // 4. Config round trip (what LoadConfiguration does).
            PulseConfig cfg = new PulseConfig();
            cfg.AccentPalette = "Executive";
            cfg.DailyGoalHours = 6.0;
            cfg.PomodoroWorkMinutes = 50;
            string cfgJson = ser.Serialize(cfg);
            PulseConfig cfgCopy = ser.Deserialize<PulseConfig>(cfgJson);
            if (cfgCopy == null || cfgCopy.AccentPalette != "Executive" || cfgCopy.PomodoroWorkMinutes != 50 || cfgCopy.DailyGoalHours != 6.0)
            {
                Console.WriteLine("FAIL: PulseConfig round trip");
                failures++;
            }

            // 5. Integer history format used by history.json.
            Dictionary<string, double> history = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            history["2026-11-09"] = 12345.5;
            history["2026-11-10"] = 3600;
            string histJson = ser.Serialize(history);
            Dictionary<string, object> hist = ser.Deserialize<Dictionary<string, object>>(histJson);
            if (hist == null || Math.Abs(Convert.ToDouble(hist["2026-11-09"]) - 12345.5) > 0.001) { Console.WriteLine("FAIL: history"); failures++; }

            Console.WriteLine(failures == 0 ? "JSON SHIM CHECKS PASSED" : (failures + " CHECK(S) FAILED"));
            return failures == 0 ? 0 : 1;
        }
    }
}
