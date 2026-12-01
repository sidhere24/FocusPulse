using System;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace FocusPulse
{
    public class SurfaceTheme
    {
        public string Key { get; set; }
        public string DisplayTitle { get; set; }
        public bool IsDark { get; set; }
        public string PaletteKey { get; set; }
        public string PaletteName { get; set; }
        public string AccentHex { get; set; }
        public SolidColorBrush CanvasBg { get; set; }
        public SolidColorBrush SurfaceCard { get; set; }
        public SolidColorBrush SurfaceCardHover { get; set; }
        public SolidColorBrush SurfaceElevated { get; set; }
        public SolidColorBrush SurfaceElevatedHover { get; set; }
        public SolidColorBrush SurfaceActiveTab { get; set; }
        public SolidColorBrush HairlineBorder { get; set; }
        public SolidColorBrush SubtleBorder { get; set; }
        public SolidColorBrush TextPrimary { get; set; }
        public SolidColorBrush TextSecondary { get; set; }
        public SolidColorBrush TextMuted { get; set; }
        public SolidColorBrush BrandAccent { get; set; }
        public SolidColorBrush BrandAccentHover { get; set; }

        // Dynamic Badges
        public SolidColorBrush FocusBadgeText { get; set; }
        public SolidColorBrush FocusBadgeBg { get; set; }
        public SolidColorBrush FocusBadgeBorder { get; set; }

        public SolidColorBrush GeneralBadgeText { get; set; }
        public SolidColorBrush GeneralBadgeBg { get; set; }
        public SolidColorBrush GeneralBadgeBorder { get; set; }

        public SolidColorBrush DistractBadgeText { get; set; }
        public SolidColorBrush DistractBadgeBg { get; set; }
        public SolidColorBrush DistractBadgeBorder { get; set; }

        public SolidColorBrush AmberBadgeText { get; set; }
        public SolidColorBrush AmberBadgeBg { get; set; }

        public SolidColorBrush VioletBadgeText { get; set; }
        public SolidColorBrush VioletBadgeBg { get; set; }

        // Swatches for Settings Preview
        public string SwatchCanvas { get; set; }
        public string SwatchCard { get; set; }
        public string SwatchBorder { get; set; }
        public string SwatchAccent { get; set; }
    }

    public class PaletteOption
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public string AccentColor { get; set; }
        public string AccentHover { get; set; }
        public string DarkFocusColor { get; set; }
        public string LightFocusColor { get; set; }
        public string DarkDistractColor { get; set; }
        public string LightDistractColor { get; set; }
    }

    public static class FocusPulseStyles
    {
        public static Color HexToColor(string hex)
        {
            if (string.IsNullOrEmpty(hex)) return Colors.White;
            hex = hex.Replace("#", "").Trim();
            byte a = 255;
            byte r = 0, g = 0, b = 0;
            if (hex.Length == 8)
            {
                a = Convert.ToByte(hex.Substring(0, 2), 16);
                r = Convert.ToByte(hex.Substring(2, 2), 16);
                g = Convert.ToByte(hex.Substring(4, 2), 16);
                b = Convert.ToByte(hex.Substring(6, 2), 16);
            }
            else if (hex.Length == 6)
            {
                r = Convert.ToByte(hex.Substring(0, 2), 16);
                g = Convert.ToByte(hex.Substring(2, 2), 16);
                b = Convert.ToByte(hex.Substring(4, 2), 16);
            }
            return Color.FromArgb(a, r, g, b);
        }

        public static SolidColorBrush Brush(string hex)
        {
            SolidColorBrush b = new SolidColorBrush(HexToColor(hex));
            b.Freeze();
            return b;
        }

        public static Brush CreateCanvasBackground(bool isDark)
        {
            LinearGradientBrush g = new LinearGradientBrush();
            g.StartPoint = new Point(0, 0);
            g.EndPoint = new Point(1, 1);
            if (isDark)
            {
                g.GradientStops.Add(new GradientStop(HexToColor("#101A30"), 0.0));
                g.GradientStops.Add(new GradientStop(HexToColor("#080D18"), 0.5));
                g.GradientStops.Add(new GradientStop(HexToColor("#0E1526"), 1.0));
            }
            else
            {
                g.GradientStops.Add(new GradientStop(HexToColor("#FFFFFF"), 0.0));
                g.GradientStops.Add(new GradientStop(HexToColor("#F4F7FC"), 0.5));
                g.GradientStops.Add(new GradientStop(HexToColor("#EAEFF6"), 1.0));
            }
            g.Freeze();
            return g;
        }

        public static Style CreateSlimScrollBarStyle(SurfaceTheme theme)
        {
            string thumbColor = theme.IsDark ? "#48FFFFFF" : "#38000000";
            string thumbHover = theme.IsDark ? "#80FFFFFF" : "#68000000";
            string xaml = string.Format(@"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='ScrollBar'>
    <Setter Property='Stylus.IsPressAndHoldEnabled' Value='false'/>
    <Setter Property='Stylus.IsFlicksEnabled' Value='false'/>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='ScrollBar'>
                <Grid Background='Transparent'>
                    <Track x:Name='PART_Track' IsDirectionReversed='true'>
                        <Track.Thumb>
                            <Thumb>
                                <Thumb.Template>
                                    <ControlTemplate TargetType='Thumb'>
                                        <Border x:Name='ThumbBorder' Background='{0}' CornerRadius='2.5' Margin='1'/>
                                        <ControlTemplate.Triggers>
                                            <Trigger Property='IsMouseOver' Value='true'>
                                                <Setter TargetName='ThumbBorder' Property='Background' Value='{1}'/>
                                            </Trigger>
                                        </ControlTemplate.Triggers>
                                    </ControlTemplate>
                                </Thumb.Template>
                            </Thumb>
                        </Track.Thumb>
                    </Track>
                </Grid>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
    <Style.Triggers>
        <Trigger Property='Orientation' Value='Vertical'>
            <Setter Property='Width' Value='5'/>
            <Setter Property='MinWidth' Value='5'/>
        </Trigger>
        <Trigger Property='Orientation' Value='Horizontal'>
            <Setter Property='Height' Value='5'/>
            <Setter Property='MinHeight' Value='5'/>
        </Trigger>
    </Style.Triggers>
</Style>", thumbColor, thumbHover);

            try
            {
                return (Style)System.Windows.Markup.XamlReader.Parse(xaml);
            }
            catch
            {
                return null;
            }
        }

        public static readonly PaletteOption[] AvailablePalettes = new PaletteOption[]
        {
            new PaletteOption()
            {
                Key = "Sapphire",
                Name = "Calm Azure",
                AccentColor = "#4079C7",
                AccentHover = "#5E93D8",
                DarkFocusColor = "#4FB37E",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E0705F",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Violet",
                Name = "Soft Iris",
                AccentColor = "#7C6BC4",
                AccentHover = "#9B8BD8",
                DarkFocusColor = "#5CA98A",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E08C9C",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Emerald",
                Name = "Moss",
                AccentColor = "#3E8E6E",
                AccentHover = "#5CA98A",
                DarkFocusColor = "#6FB894",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E08C9C",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Tangerine",
                Name = "Amber Clay",
                AccentColor = "#C2703F",
                AccentHover = "#D98B5C",
                DarkFocusColor = "#4FB37E",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E0705F",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Rose",
                Name = "Dusty Rose",
                AccentColor = "#B9546B",
                AccentHover = "#CC7185",
                DarkFocusColor = "#4FB37E",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E0705F",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "NovaPop",
                Name = "Pop Coral",
                AccentColor = "#C2557F",
                AccentHover = "#D4739A",
                DarkFocusColor = "#4FB37E",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E08C9C",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "StudyTeal",
                Name = "Scholar Teal",
                AccentColor = "#35857E",
                AccentHover = "#4FA39B",
                DarkFocusColor = "#6FB894",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E08C9C",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Executive",
                Name = "Navy Steel",
                AccentColor = "#3A5F9E",
                AccentHover = "#527BB8",
                DarkFocusColor = "#7FB894",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E0705F",
                LightDistractColor = "#B4463B"
            },
            new PaletteOption()
            {
                Key = "Minimal",
                Name = "Graphite",
                AccentColor = "#5A6473",
                AccentHover = "#78828F",
                DarkFocusColor = "#6FB894",
                LightFocusColor = "#2F7D5B",
                DarkDistractColor = "#E08C9C",
                LightDistractColor = "#B4463B"
            }
        };

        public static SurfaceTheme ResolveTheme(bool isDark, string paletteKey)
        {
            if (string.IsNullOrEmpty(paletteKey)) paletteKey = "Sapphire";

            PaletteOption pal = null;
            foreach (PaletteOption p in AvailablePalettes)
            {
                if (p.Key.Equals(paletteKey, StringComparison.OrdinalIgnoreCase))
                {
                    pal = p;
                    break;
                }
            }
            if (pal == null) pal = AvailablePalettes[0];

            SurfaceTheme theme = new SurfaceTheme();
            theme.IsDark = isDark;
            theme.PaletteKey = pal.Key;
            theme.PaletteName = pal.Name;
            theme.Key = (isDark ? "Dark_" : "Light_") + pal.Key;
            theme.DisplayTitle = pal.Name + (isDark ? " (Dark)" : " (Light)");
            theme.AccentHex = pal.AccentColor;
            theme.BrandAccent = Brush(pal.AccentColor);
            theme.BrandAccentHover = Brush(pal.AccentHover);

            if (isDark)
            {
                theme.CanvasBg = Brush("#070B14");
                theme.SurfaceCard = Brush("#111A2D");
                theme.SurfaceCardHover = Brush("#182444");
                theme.SurfaceElevated = Brush("#1C2B4A");
                theme.SurfaceElevatedHover = Brush("#263A5F");
                theme.SurfaceActiveTab = Brush("#223457");
                theme.HairlineBorder = Brush("#2E4163");
                theme.SubtleBorder = Brush("#1B2740");
                theme.TextPrimary = Brush("#F8FAFC");
                theme.TextSecondary = Brush("#A3B2C8");
                theme.TextMuted = Brush("#6E7E96");

                theme.FocusBadgeText = Brush(pal.DarkFocusColor);
                theme.FocusBadgeBg = Brush("#141E30");
                theme.FocusBadgeBorder = Brush("#26354F");

                theme.GeneralBadgeText = Brush(pal.AccentColor);
                theme.GeneralBadgeBg = Brush("#141E30");
                theme.GeneralBadgeBorder = Brush("#26354F");

                theme.DistractBadgeText = Brush(pal.DarkDistractColor);
                theme.DistractBadgeBg = Brush("#141E30");
                theme.DistractBadgeBorder = Brush("#26354F");

                theme.AmberBadgeText = Brush("#C9A24A");
                theme.AmberBadgeBg = Brush("#141E30");

                theme.VioletBadgeText = Brush("#9B8BD8");
                theme.VioletBadgeBg = Brush("#2B1545");

                theme.SwatchCanvas = "#070B14";
                theme.SwatchCard = "#10182A";
                theme.SwatchBorder = "#2C3A59";
                theme.SwatchAccent = pal.AccentColor;
            }
            else
            {
                theme.CanvasBg = Brush("#F5F8FC");
                theme.SurfaceCard = Brush("#FFFFFF");
                theme.SurfaceCardHover = Brush("#F2F5FA");
                theme.SurfaceElevated = Brush("#E6EAF2");
                theme.SurfaceElevatedHover = Brush("#D9E0EA");
                theme.SurfaceActiveTab = Brush("#FFFFFF");
                theme.HairlineBorder = Brush("#D9E1EB");
                theme.SubtleBorder = Brush("#EDF1F7");
                theme.TextPrimary = Brush("#0B1220");
                theme.TextSecondary = Brush("#3F4D63");
                theme.TextMuted = Brush("#7D8CA3");

                theme.FocusBadgeText = Brush(pal.LightFocusColor);
                theme.FocusBadgeBg = Brush("#F1F4F8");
                theme.FocusBadgeBorder = Brush("#E1E7EF");

                theme.GeneralBadgeText = Brush(pal.AccentColor);
                theme.GeneralBadgeBg = Brush("#F1F4F8");
                theme.GeneralBadgeBorder = Brush("#E1E7EF");

                theme.DistractBadgeText = Brush(pal.LightDistractColor);
                theme.DistractBadgeBg = Brush("#F1F4F8");
                theme.DistractBadgeBorder = Brush("#E1E7EF");

                theme.AmberBadgeText = Brush("#96690F");
                theme.AmberBadgeBg = Brush("#FFFBEB");

                theme.VioletBadgeText = Brush("#6D28D9");
                theme.VioletBadgeBg = Brush("#F5F3FF");

                theme.SwatchCanvas = "#F5F8FC";
                theme.SwatchCard = "#FFFFFF";
                theme.SwatchBorder = "#DCE5EF";
                theme.SwatchAccent = pal.AccentColor;
            }

            return theme;
        }

        public static SurfaceTheme ResolveTheme(string key)
        {
            if (string.IsNullOrEmpty(key)) return ResolveTheme(false, "Sapphire");

            bool isDark = false;
            string pal = "Sapphire";

            if (key.IndexOf("Dark", StringComparison.OrdinalIgnoreCase) >= 0 ||
                key.IndexOf("Oled", StringComparison.OrdinalIgnoreCase) >= 0 ||
                key.IndexOf("Obsidian", StringComparison.OrdinalIgnoreCase) >= 0 ||
                key.IndexOf("Midnight", StringComparison.OrdinalIgnoreCase) >= 0 ||
                key.IndexOf("Slate", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                isDark = true;
            }

            if (key.IndexOf("Violet", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Purple", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Violet";
                if (key.Equals("CyberViolet", StringComparison.OrdinalIgnoreCase)) isDark = true;
            }
            else if (key.IndexOf("Emerald", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Green", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Material", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Emerald";
            }
            else if (key.IndexOf("Tangerine", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Amber", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Orange", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Tangerine";
            }
            else if (key.IndexOf("Rose", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Crimson", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Red", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Rose";
            }
            else if (key.IndexOf("Nova", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Pop", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Pink", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "NovaPop";
            }
            else if (key.IndexOf("Study", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Teal", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "StudyTeal";
            }
            else if (key.IndexOf("Executive", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Azure", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Corp", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Executive";
            }
            else if (key.IndexOf("Minimal", StringComparison.OrdinalIgnoreCase) >= 0 || key.IndexOf("Mono", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                pal = "Minimal";
            }
            else
            {
                pal = "Sapphire";
            }

            if (key.StartsWith("Light_", StringComparison.OrdinalIgnoreCase)) isDark = false;
            if (key.StartsWith("Dark_", StringComparison.OrdinalIgnoreCase)) isDark = true;

            return ResolveTheme(isDark, pal);
        }

        public static readonly string[] SwatchPalette = new string[]
        {
            "#4A8AC6", // Azure
            "#3E8E6E", // Moss
            "#C2703F", // Clay
            "#7C6BC4", // Iris
            "#35857E", // Teal
            "#A8894A", // Sand
            "#B9546B", // Rose
            "#5A6473"  // Graphite
        };

        public static string GetSwatch(int index)
        {
            return SwatchPalette[Math.Abs(index) % SwatchPalette.Length];
        }

        public static SolidColorBrush ScoreToBrush(int score, SurfaceTheme theme)
        {
            if (score >= 80) return theme.FocusBadgeText;
            if (score >= 60) return theme.BrandAccent;
            if (score >= 40) return theme.AmberBadgeText;
            return theme.DistractBadgeText;
        }

        // Restrained monochrome glyph vocabulary - no emoji, no per-app color.
        public static string GetAppGlyph(string friendlyName)
        {
            if (string.IsNullOrEmpty(friendlyName)) return "\u25CB";
            string clean = friendlyName.Trim();

            if (clean.IndexOf("Terminal", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("PowerShell", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Command Prompt", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25B8";

            if (clean.IndexOf("YouTube", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25B6";

            if (clean.IndexOf("Reddit", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Discord", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Slack", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Teams", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("WhatsApp", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25A2";

            if (clean.IndexOf("Spotify", StringComparison.OrdinalIgnoreCase) >= 0) return "\u266A";
            if (clean.IndexOf("Steam", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25A3";

            if (clean.IndexOf("Explorer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Finder", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25A1";

            if (clean.IndexOf("Notion", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Obsidian", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Wikipedia", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Study", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Research", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Course", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25A4";

            if (clean.IndexOf("Google Workspace", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Docs", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("ONLYOFFICE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Office", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Excel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Word", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Store", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Snipping", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25A5";

            if (clean.IndexOf("Chrome", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Edge", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Brave", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Firefox", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Safari", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25CB";

            if (clean.IndexOf("Figma", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Blender", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25D0";

            if (clean.IndexOf("LinkedIn", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25AA";

            if (clean.IndexOf("Postman", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("GitHub", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("GitLab", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Stack Overflow", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25C6";

            if (clean.IndexOf("Visual Studio Code", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Cursor", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Windsurf", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Antigravity", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("OpenCode", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("IntelliJ", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("PyCharm", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Sublime", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Notepad", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Code", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25AD";

            if (clean.IndexOf("ChatGPT", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Claude", StringComparison.OrdinalIgnoreCase) >= 0 ||
                clean.IndexOf("Gemini", StringComparison.OrdinalIgnoreCase) >= 0) return "\u25C7";

            if (clean.IndexOf("Twitter", StringComparison.OrdinalIgnoreCase) >= 0 || clean == "X" || clean.StartsWith("X ")) return "\u2715";

            if (clean.Length > 0)
            {
                return clean.Substring(0, 1).ToUpper();
            }
            return "\u25CB";
        }

        public static string ColorToHex(Color color)
        {
            return string.Format("#{0:X2}{1:X2}{2:X2}", color.R, color.G, color.B);
        }

        public static System.Drawing.Icon CreateFallbackIcon()
        {
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "FocusPulse.ico");
                if (!File.Exists(iconPath))
                {
                    iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "src", "FocusPulse.ico");
                }
                if (File.Exists(iconPath))
                {
                    return new System.Drawing.Icon(iconPath);
                }
            }
            catch { }

            try
            {
                string exePath = System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName;
                if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
                {
                    System.Drawing.Icon appIcon = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
                    if (appIcon != null) return appIcon;
                }
            }
            catch { }

            // Dynamic in-memory GDI icon fallback
            try
            {
                using (System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(32, 32))
                {
                    using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(bmp))
                    {
                        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                        g.Clear(System.Drawing.Color.Transparent);

                        using (System.Drawing.SolidBrush bg = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 10, 14, 26)))
                        {
                            g.FillEllipse(bg, 1, 1, 30, 30);
                        }
                        using (System.Drawing.Pen borderPen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, 10, 132, 255), 2.0f))
                        {
                            g.DrawEllipse(borderPen, 1, 1, 30, 30);
                        }

                        System.Drawing.PointF[] pts = new System.Drawing.PointF[8];
                        float cx = 16, cy = 16, r = 9, ir = 2.5f;
                        pts[0] = new System.Drawing.PointF(cx, cy - r);
                        pts[1] = new System.Drawing.PointF(cx + ir, cy - ir);
                        pts[2] = new System.Drawing.PointF(cx + r, cy);
                        pts[3] = new System.Drawing.PointF(cx + ir, cy + ir);
                        pts[4] = new System.Drawing.PointF(cx, cy + r);
                        pts[5] = new System.Drawing.PointF(cx - ir, cy + ir);
                        pts[6] = new System.Drawing.PointF(cx - r, cy);
                        pts[7] = new System.Drawing.PointF(cx - ir, cy - ir);

                        using (System.Drawing.SolidBrush starBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 255, 255, 255)))
                        {
                            g.FillPolygon(starBrush, pts);
                        }
                    }
                    IntPtr hIcon = bmp.GetHicon();
                    return System.Drawing.Icon.FromHandle(hIcon);
                }
            }
            catch
            {
                return System.Drawing.SystemIcons.Application;
            }
        }
    }
}
