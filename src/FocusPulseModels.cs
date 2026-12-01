using System;
using System.Collections.Generic;

namespace FocusPulse
{
    public enum ProductivityClass
    {
        FocusWork,
        General,
        Distraction
    }

    public class AppSessionRecord
    {
        public int Rank { get; set; }
        public string AppName { get; set; }
        public string FriendlyName { get; set; }
        public string Category { get; set; }
        public ProductivityClass Productivity { get; set; }
        public double DurationSeconds { get; set; }
        public double PercentOfTotal { get; set; }
        public string ColorHex { get; set; }
        public string IconGlyph { get; set; }

        public string FormattedDuration
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, DurationSeconds));
                if (t.TotalHours >= 1)
                {
                    return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                }
                if (t.TotalMinutes >= 1)
                {
                    return string.Format("{0}m {1}s", (int)t.TotalMinutes, t.Seconds);
                }
                return string.Format("{0}s", (int)t.TotalSeconds);
            }
        }

        public string FormattedPercentage
        {
            get
            {
                return string.Format("{0:F0}%", PercentOfTotal);
            }
        }
    }

    public class DaySummary
    {
        public string Date { get; set; }
        public double TotalActiveSeconds { get; set; }
        public double TotalIdleSeconds { get; set; }
        public double FocusWorkSeconds { get; set; }
        public double GeneralSeconds { get; set; }
        public double DistractionSeconds { get; set; }
        public int WindowSwitches { get; set; }
        public Dictionary<string, double> AppDurations { get; set; }
        public Dictionary<string, double> ProjectDurations { get; set; }
        public double[] HourlyActiveSeconds { get; set; }
        public double[] HourlyFocusSeconds { get; set; }

        public DaySummary()
        {
            Date = DateTime.Today.ToString("yyyy-MM-dd");
            AppDurations = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            ProjectDurations = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            HourlyActiveSeconds = new double[24];
            HourlyFocusSeconds = new double[24];
        }

        public string FormattedActiveTime
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, TotalActiveSeconds));
                if (t.TotalHours >= 1)
                {
                    return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                }
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedIdleTime
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, TotalIdleSeconds));
                if (t.TotalHours >= 1)
                {
                    return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                }
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedFocusTime
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, FocusWorkSeconds));
                if (t.TotalHours >= 1)
                {
                    return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                }
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        // Share of tracked time the user was active (not idle). Was misnamed FocusRatio.
        public double ActiveRatio
        {
            get
            {
                double total = TotalActiveSeconds + TotalIdleSeconds;
                if (total <= 0) return 100.0;
                return (TotalActiveSeconds / total) * 100.0;
            }
        }

        // Share of active time spent on focus-work (Engineering/Office/study). 0-100.
        public double FocusRatio
        {
            get
            {
                if (TotalActiveSeconds <= 0) return 0.0;
                return Math.Max(0.0, Math.Min(100.0, (Math.Max(0, FocusWorkSeconds) / TotalActiveSeconds) * 100.0));
            }
        }

        public int CalculateFocusScore()
        {
            double totalActive = Math.Max(0, TotalActiveSeconds);
            if (totalActive < 45) return 100;

            double focus = Math.Max(0, FocusWorkSeconds);
            double distraction = Math.Max(0, DistractionSeconds);
            double ratio = focus / Math.Max(1.0, totalActive);
            double score = ratio * 100.0;

            double activeHours = Math.Max(0.2, totalActive / 3600.0);
            double switchesPerHour = Math.Max(0, WindowSwitches) / activeHours;

            if (switchesPerHour > 80)
            {
                score -= Math.Min(25, (switchesPerHour - 80) * 0.4);
            }

            if (distraction > 0)
            {
                double distractRatio = distraction / Math.Max(1.0, totalActive);
                score -= (distractRatio * 30.0);
            }

            int finalScore = (int)Math.Round(score);
            if (finalScore > 100) finalScore = 100;
            if (finalScore < 0) finalScore = 0;
            return finalScore;
        }
    }

    public enum PomodoroMode
    {
        Idle,
        Focus,
        ShortBreak,
        LongBreak
    }

    public class FocusTaskItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public string Priority { get; set; } // "High", "Medium", "Low"
        public int PomodorosCompleted { get; set; }
        public string CreatedDate { get; set; }

        public FocusTaskItem()
        {
            Id = Guid.NewGuid().ToString("N").Substring(0, 8);
            Title = "";
            IsCompleted = false;
            Priority = "Medium";
            PomodorosCompleted = 0;
            CreatedDate = DateTime.Today.ToString("yyyy-MM-dd");
        }
    }

    public class WeeklyDayMetric
    {
        public string DayLabel { get; set; }
        public string DateString { get; set; }
        public double FocusHours { get; set; }
        public bool IsToday { get; set; }
        public double TargetHours { get; set; }

        public double Ratio
        {
            get
            {
                if (TargetHours <= 0) return 0;
                return Math.Min(1.0, FocusHours / TargetHours);
            }
        }
    }

    public class DailyHistoryRecord
    {
        public string Date { get; set; }
        public double TotalActiveSeconds { get; set; }
        public double FocusWorkSeconds { get; set; }
        public double GeneralSeconds { get; set; }
        public double DistractionSeconds { get; set; }
        public int WindowSwitches { get; set; }

        public DailyHistoryRecord()
        {
            Date = "";
        }

        public string FormattedActive
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, TotalActiveSeconds));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedFocus
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, FocusWorkSeconds));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public double FocusRatio
        {
            get
            {
                if (TotalActiveSeconds <= 0) return 0.0;
                return Math.Max(0.0, Math.Min(100.0, (Math.Max(0, FocusWorkSeconds) / TotalActiveSeconds) * 100.0));
            }
        }

        public int CalculateScore()
        {
            double totalActive = Math.Max(0, TotalActiveSeconds);
            if (totalActive < 45) return 100;
            double focus = Math.Max(0, FocusWorkSeconds);
            double distraction = Math.Max(0, DistractionSeconds);
            double score = (focus / Math.Max(1.0, totalActive)) * 100.0;
            double activeHours = Math.Max(0.2, totalActive / 3600.0);
            double switchesPerHour = Math.Max(0, WindowSwitches) / activeHours;
            if (switchesPerHour > 80) score -= Math.Min(25, (switchesPerHour - 80) * 0.4);
            if (distraction > 0) score -= (distraction / Math.Max(1.0, totalActive)) * 30.0;
            return Math.Max(0, Math.Min(100, (int)Math.Round(score)));
        }
    }

    public class DashboardSummary
    {
        public string PeriodStartDate { get; set; }
        public string PeriodEndDate { get; set; }
        public string PeriodLabel { get; set; }
        public double TotalActiveSeconds { get; set; }
        public double TotalFocusSeconds { get; set; }
        public double TotalGeneralSeconds { get; set; }
        public double TotalDistractionSeconds { get; set; }
        public double AverageFocusSecondsPerDay { get; set; }
        public double AverageActiveSecondsPerDay { get; set; }
        public string BestDayDate { get; set; }
        public double BestDayFocusSeconds { get; set; }
        public int DaysWithActivity { get; set; }
        public int DaysGoalMet { get; set; }
        public int PeriodScore { get; set; }
        public double PeriodFocusRatio { get; set; }
        public List<DailyHistoryRecord> Days { get; set; }

        public DashboardSummary()
        {
            Days = new List<DailyHistoryRecord>();
            PeriodStartDate = "";
            PeriodEndDate = "";
            PeriodLabel = "";
            BestDayDate = "";
        }

        public string FormattedTotalActive
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, TotalActiveSeconds));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedTotalFocus
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, TotalFocusSeconds));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedAverageFocusPerDay
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, AverageFocusSecondsPerDay));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }

        public string FormattedBestDay
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, BestDayFocusSeconds));
                if (t.TotalHours >= 1) return string.Format("{0}h {1}m", (int)t.TotalHours, t.Minutes);
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }
    }

    public class FlowSprintSession
    {
        public bool IsActive { get; set; }
        public bool IsPaused { get; set; }
        public PomodoroMode Mode { get; set; }
        public int TotalDurationSeconds { get; set; }
        public int RemainingSeconds { get; set; }
        public int DistractionWarnings { get; set; }
        public string SprintLabel { get; set; }
        public int CurrentCycle { get; set; }
        public int TargetCycles { get; set; }
        public string LinkedTaskId { get; set; }
        public string LinkedTaskTitle { get; set; }

        public FlowSprintSession()
        {
            IsActive = false;
            IsPaused = false;
            Mode = PomodoroMode.Idle;
            TotalDurationSeconds = 25 * 60;
            RemainingSeconds = TotalDurationSeconds;
            DistractionWarnings = 0;
            SprintLabel = "25m Deep Work";
            CurrentCycle = 1;
            TargetCycles = 4;
            LinkedTaskId = "";
            LinkedTaskTitle = "";
        }

        public string FormattedRemaining
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, RemainingSeconds));
                return string.Format("{0:D2}:{1:D2}", (int)t.TotalMinutes, t.Seconds);
            }
        }

        public double ProgressPercent
        {
            get
            {
                if (TotalDurationSeconds <= 0) return 0;
                return Math.Max(0.0, Math.Min(100.0, ((TotalDurationSeconds - RemainingSeconds) / (double)TotalDurationSeconds) * 100.0));
            }
        }
    }

    public class WellnessCoach
    {
        public double ContinuousScreenSeconds { get; set; }
        public double BreakAlertThresholdSeconds { get; set; }
        public bool IsBreakRecommended { get; set; }
        public bool IsDismissed { get; set; }

        public WellnessCoach()
        {
            ContinuousScreenSeconds = 0;
            BreakAlertThresholdSeconds = 50 * 60; // 50 minutes ergonomic standard
            IsBreakRecommended = false;
            IsDismissed = false;
        }

        public string FormattedContinuousDuration
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, ContinuousScreenSeconds));
                return string.Format("{0}m", (int)t.TotalMinutes);
            }
        }
    }

    public class ActiveWindowSnapshot
    {
        public string AppName { get; set; }
        public string FriendlyName { get; set; }
        public string WindowTitle { get; set; }
        public ProductivityClass Productivity { get; set; }
        public DateTime StartTime { get; set; }
        public double ElapsedSeconds { get; set; }
        public bool IsIdle { get; set; }
        public double IdleSeconds { get; set; }

        public ActiveWindowSnapshot()
        {
            AppName = "Desktop";
            FriendlyName = "Desktop";
            WindowTitle = "Ready";
            Productivity = ProductivityClass.General;
            StartTime = DateTime.Now;
            ElapsedSeconds = 0;
            IsIdle = false;
            IdleSeconds = 0;
        }

        public string FormattedElapsed
        {
            get
            {
                TimeSpan t = TimeSpan.FromSeconds(Math.Max(0, ElapsedSeconds));
                return string.Format("{0:D2}:{1:D2}:{2:D2}", (int)t.TotalHours, t.Minutes, t.Seconds);
            }
        }
    }

    public class PulseConfig
    {
        public double Left { get; set; }
        public double Top { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public bool IsMiniMode { get; set; }
        public bool AlwaysOnTop { get; set; }
        public bool ShowInTaskbar { get; set; }
        public string ThemeName { get; set; }
        public bool IsDarkMode { get; set; }
        public string AccentPalette { get; set; }
        public double Opacity { get; set; }
        public int IdleTimeoutSeconds { get; set; }
        public double DailyGoalHours { get; set; }
        public int BreakReminderMinutes { get; set; }
        public bool IsPrivacyShieldActive { get; set; }
        public string ActiveProjectWorkspace { get; set; }
        public string AppCategoryFilter { get; set; }
        public bool IsCompactAppsView { get; set; }
        public string AppSortOrder { get; set; }
        public List<FocusTaskItem> Tasks { get; set; }
        public int PomodoroWorkMinutes { get; set; }
        public int PomodoroBreakMinutes { get; set; }
        public int PomodoroLongBreakMinutes { get; set; }
        public bool SoundChimesEnabled { get; set; }

        public PulseConfig()
        {
            Left = -1;
            Top = -1;
            Width = 400;
            Height = 560;
            IsMiniMode = false;
            AlwaysOnTop = false; // Normal desktop window by default
            ShowInTaskbar = true;
            ThemeName = "CleanStudio";
            IsDarkMode = false;
            AccentPalette = "Sapphire";
            Opacity = 0.95;
            IdleTimeoutSeconds = 180;
            DailyGoalHours = 4.0;
            BreakReminderMinutes = 50;
            IsPrivacyShieldActive = false;
            ActiveProjectWorkspace = "Development";
            AppCategoryFilter = "All";
            IsCompactAppsView = false;
            AppSortOrder = "Duration";
            Tasks = new List<FocusTaskItem>();
            PomodoroWorkMinutes = 25;
            PomodoroBreakMinutes = 5;
            PomodoroLongBreakMinutes = 15;
            SoundChimesEnabled = true;
        }
    }

    public class ExternalSyncNode
    {
        public string Hostname { get; set; }
        public string ServerVersion { get; set; }
        public bool IsConnected { get; set; }
    }
}
