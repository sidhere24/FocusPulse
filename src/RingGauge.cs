using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace FocusPulse
{
    // Concentric activity rings (Apple Watch idiom):
    //   Outer ring  = active time vs 8h reference (accent)
    //   Middle ring = focus share of active time (focus green)
    //   Inner ring  = daily focus goal progress (amber)
    // Center shows the flow score 0-100.
    public class RingGauge : FrameworkElement
    {
        public static readonly DependencyProperty ActiveRatioProperty = DependencyProperty.Register(
            "ActiveRatio", typeof(double), typeof(RingGauge), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FocusRatioProperty = DependencyProperty.Register(
            "FocusRatio", typeof(double), typeof(RingGauge), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty GoalRatioProperty = DependencyProperty.Register(
            "GoalRatio", typeof(double), typeof(RingGauge), new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ScoreProperty = DependencyProperty.Register(
            "Score", typeof(int), typeof(RingGauge), new FrameworkPropertyMetadata(100, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ActiveColorProperty = DependencyProperty.Register(
            "ActiveColor", typeof(Color), typeof(RingGauge), new FrameworkPropertyMetadata(Color.FromRgb(10, 132, 255), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FocusColorProperty = DependencyProperty.Register(
            "FocusColor", typeof(Color), typeof(RingGauge), new FrameworkPropertyMetadata(Color.FromRgb(48, 209, 88), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty GoalColorProperty = DependencyProperty.Register(
            "GoalColor", typeof(Color), typeof(RingGauge), new FrameworkPropertyMetadata(Color.FromRgb(251, 191, 36), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty TrackColorProperty = DependencyProperty.Register(
            "TrackColor", typeof(Color), typeof(RingGauge), new FrameworkPropertyMetadata(Color.FromArgb(42, 255, 255, 255), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ScoreColorProperty = DependencyProperty.Register(
            "ScoreColor", typeof(Color), typeof(RingGauge), new FrameworkPropertyMetadata(Color.FromRgb(248, 250, 252), FrameworkPropertyMetadataOptions.AffectsRender));

        public double ActiveRatio
        {
            get { return (double)GetValue(ActiveRatioProperty); }
            set { SetValue(ActiveRatioProperty, Clamp01(value)); }
        }

        public double FocusRatio
        {
            get { return (double)GetValue(FocusRatioProperty); }
            set { SetValue(FocusRatioProperty, Clamp01(value)); }
        }

        public double GoalRatio
        {
            get { return (double)GetValue(GoalRatioProperty); }
            set { SetValue(GoalRatioProperty, Clamp01(value)); }
        }

        public int Score
        {
            get { return (int)GetValue(ScoreProperty); }
            set { SetValue(ScoreProperty, Math.Max(0, Math.Min(100, value))); }
        }

        public Color ActiveColor { get { return (Color)GetValue(ActiveColorProperty); } set { SetValue(ActiveColorProperty, value); } }
        public Color FocusColor { get { return (Color)GetValue(FocusColorProperty); } set { SetValue(FocusColorProperty, value); } }
        public Color GoalColor { get { return (Color)GetValue(GoalColorProperty); } set { SetValue(GoalColorProperty, value); } }
        public Color TrackColor { get { return (Color)GetValue(TrackColorProperty); } set { SetValue(TrackColorProperty, value); } }
        public Color ScoreColor { get { return (Color)GetValue(ScoreColorProperty); } set { SetValue(ScoreColorProperty, value); } }

        private static double Clamp01(double v)
        {
            if (double.IsNaN(v)) return 0;
            if (v < 0) return 0;
            if (v > 1) return 1;
            return v;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            return new Size(132, 132);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 0 || h <= 0) return;

            double cx = w / 2.0;
            double cy = h / 2.0;

            double outerR = Math.Min(w, h) / 2.0 - 6;
            double midR = outerR - 13;
            double innerR = midR - 12;

            DrawRing(dc, cx, cy, outerR, 10, ActiveRatio, ActiveColor, TrackColor);
            DrawRing(dc, cx, cy, midR, 9, FocusRatio, FocusColor, TrackColor);
            DrawRing(dc, cx, cy, innerR, 8, GoalRatio, GoalColor, TrackColor);

            // Score number in the center.
            Typeface face = new Typeface(new FontFamily("Segoe UI Variable Display, Segoe UI"), FontStyles.Normal, FontWeights.DemiBold, FontStretches.Normal);
            FormattedText scoreText = new FormattedText(
                Score.ToString(CultureInfo.InvariantCulture),
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                face,
                26,
                new SolidColorBrush(ScoreColor),
                VisualTreeHelper.GetDpi(this).PixelsPerDip);
            scoreText.MaxTextWidth = innerR * 2 + 4;
            scoreText.TextAlignment = TextAlignment.Center;
            dc.DrawText(scoreText, new Point(cx - scoreText.MinWidth / 2.0, cy - scoreText.Height / 2.0 - 1));

            FormattedText caption = new FormattedText(
                "FLOW",
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                face,
                6.5,
                new SolidColorBrush(Color.FromArgb(180, ScoreColor.R, ScoreColor.G, ScoreColor.B)),
                VisualTreeHelper.GetDpi(this).PixelsPerDip);
            caption.MaxTextWidth = innerR * 2 + 4;
            caption.TextAlignment = TextAlignment.Center;
            dc.DrawText(caption, new Point(cx - caption.MinWidth / 2.0, cy + scoreText.Height / 2.0 - 4));
        }

        private void DrawRing(DrawingContext dc, double cx, double cy, double radius, double stroke, double ratio, Color arc, Color track)
        {
            // Background track (full circle).
            Pen trackPen = new Pen(new SolidColorBrush(track), stroke);
            trackPen.StartLineCap = PenLineCap.Round;
            trackPen.EndLineCap = PenLineCap.Round;
            trackPen.Freeze();
            dc.DrawEllipse(null, trackPen, new Point(cx, cy), radius, radius);

            if (ratio <= 0.001) return;

            double startAngle = -90.0;
            double sweep = ratio * 360.0;
            if (sweep > 359.9) sweep = 359.9; // leave a whisper of gap at full circle

            Point start = PointOnCircle(cx, cy, radius, startAngle);
            Point end = PointOnCircle(cx, cy, radius, startAngle + sweep);
            bool largeArc = sweep > 180.0;

            PathFigure fig = new PathFigure();
            fig.StartPoint = start;
            fig.IsClosed = false;
            ArcSegment seg = new ArcSegment();
            seg.Point = end;
            seg.Size = new Size(radius, radius);
            seg.IsLargeArc = largeArc;
            seg.SweepDirection = SweepDirection.Clockwise;
            seg.RotationAngle = 0;
            fig.Segments.Add(seg);

            PathGeometry geo = new PathGeometry();
            geo.Figures.Add(fig);

            Pen arcPen = new Pen(new SolidColorBrush(arc), stroke);
            arcPen.StartLineCap = PenLineCap.Round;
            arcPen.EndLineCap = PenLineCap.Round;
            arcPen.Freeze();
            dc.DrawGeometry(null, arcPen, geo);
        }

        private static Point PointOnCircle(double cx, double cy, double radius, double angleDeg)
        {
            double rad = angleDeg * Math.PI / 180.0;
            return new Point(cx + radius * Math.Cos(rad), cy + radius * Math.Sin(rad));
        }
    }
}
