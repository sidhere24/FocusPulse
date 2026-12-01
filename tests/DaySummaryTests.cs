using System;
using FocusPulse;

// Runnable unit tests for DaySummary (pure logic, no WPF/Win32 dependencies).
// Run with the .NET SDK: dotnet run --project tests\DaySummaryTests.csproj -c Release
// (or legacy: csc.exe /out:tests\DaySummaryTests.exe tests\DaySummaryTests.cs src\FocusPulseModels.cs /r:System.dll)
public class DaySummaryTests
{
    static int failures;

    static void Check(bool cond, string name)
    {
        if (!cond)
        {
            failures++;
            Console.WriteLine("FAIL: " + name);
        }
        else
        {
            Console.WriteLine("pass: " + name);
        }
    }

    public static void Main()
    {
        // FocusRatio: focus work / active time (0-100).
        var s = new DaySummary { TotalActiveSeconds = 100, FocusWorkSeconds = 60, TotalIdleSeconds = 0 };
        Check(Math.Abs(s.FocusRatio - 60.0) < 0.01, "FocusRatio 60/100 = 60");
        Check(Math.Abs(s.ActiveRatio - 100.0) < 0.01, "ActiveRatio all active = 100");

        s = new DaySummary { TotalActiveSeconds = 100, FocusWorkSeconds = 0, TotalIdleSeconds = 100 };
        Check(s.FocusRatio == 0.0, "FocusRatio no focus = 0");
        Check(Math.Abs(s.ActiveRatio - 50.0) < 0.01, "ActiveRatio half idle = 50");

        s = new DaySummary { TotalActiveSeconds = 0, FocusWorkSeconds = 0, TotalIdleSeconds = 0 };
        Check(s.FocusRatio == 0.0, "FocusRatio zero active = 0");
        Check(s.ActiveRatio == 100.0, "ActiveRatio zero total = 100");

        // CalculateFocusScore: all focus, few switches => 100.
        s = new DaySummary { TotalActiveSeconds = 3600, FocusWorkSeconds = 3600, WindowSwitches = 10, DistractionSeconds = 0 };
        Check(s.CalculateFocusScore() == 100, "FocusScore perfect = 100");

        // CalculateFocusScore: all distraction => clamped to 0.
        s = new DaySummary { TotalActiveSeconds = 3600, FocusWorkSeconds = 0, DistractionSeconds = 3600, WindowSwitches = 0 };
        Check(s.CalculateFocusScore() == 0, "FocusScore all distraction = 0");

        // CalculateFocusScore: too few active seconds => short-circuit 100.
        s = new DaySummary { TotalActiveSeconds = 30, FocusWorkSeconds = 0, DistractionSeconds = 30, WindowSwitches = 1000 };
        Check(s.CalculateFocusScore() == 100, "FocusScore under 45s = 100");

        Console.WriteLine(failures == 0 ? "ALL TESTS PASSED" : (failures + " TEST(S) FAILED"));
        Environment.Exit(failures == 0 ? 0 : 1);
    }
}
