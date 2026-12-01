using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace FocusPulse
{
    // Custom slim slider: rounded track, accent fill, large-enough thumb.
    // Continuous 0.4 - 1.0 window opacity with mouse drag + arrow-key support.
    public class OpacitySlider : FrameworkElement
    {
        private bool _dragging;
        private double _grabOffset;

        public event Action Committed;

        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum", typeof(double), typeof(OpacitySlider), new FrameworkPropertyMetadata(0.4, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum", typeof(double), typeof(OpacitySlider), new FrameworkPropertyMetadata(1.0, FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(double), typeof(OpacitySlider), new FrameworkPropertyMetadata(0.95, FrameworkPropertyMetadataOptions.AffectsRender, OnValueChanged));

        public static readonly DependencyProperty TrackColorProperty = DependencyProperty.Register(
            "TrackColor", typeof(Color), typeof(OpacitySlider), new FrameworkPropertyMetadata(Color.FromRgb(34, 46, 69), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty FillColorProperty = DependencyProperty.Register(
            "FillColor", typeof(Color), typeof(OpacitySlider), new FrameworkPropertyMetadata(Color.FromRgb(10, 132, 255), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ThumbColorProperty = DependencyProperty.Register(
            "ThumbColor", typeof(Color), typeof(OpacitySlider), new FrameworkPropertyMetadata(Color.FromRgb(255, 255, 255), FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty ThumbBorderColorProperty = DependencyProperty.Register(
            "ThumbBorderColor", typeof(Color), typeof(OpacitySlider), new FrameworkPropertyMetadata(Color.FromArgb(96, 0, 0, 0), FrameworkPropertyMetadataOptions.AffectsRender));

        public double Minimum
        {
            get { return (double)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        public double Maximum
        {
            get { return (double)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        public double Value
        {
            get { return (double)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, Math.Max(Minimum, Math.Min(Maximum, value))); }
        }

        public Color TrackColor { get { return (Color)GetValue(TrackColorProperty); } set { SetValue(TrackColorProperty, value); } }
        public Color FillColor { get { return (Color)GetValue(FillColorProperty); } set { SetValue(FillColorProperty, value); } }
        public Color ThumbColor { get { return (Color)GetValue(ThumbColorProperty); } set { SetValue(ThumbColorProperty, value); } }
        public Color ThumbBorderColor { get { return (Color)GetValue(ThumbBorderColorProperty); } set { SetValue(ThumbBorderColorProperty, value); } }

        public event Action<double> ValueChanged;

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            OpacitySlider self = (OpacitySlider)d;
            double v = (double)e.NewValue;
            if (self.ValueChanged != null)
            {
                self.ValueChanged(v);
            }
        }

        public OpacitySlider()
        {
            Focusable = true;
            Cursor = Cursors.Hand;
            Height = 36;
        }

        protected override Size MeasureOverride(Size availableSize)
        {
            return new Size(double.IsInfinity(availableSize.Width) ? 240 : Math.Max(80, availableSize.Width), 36);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            return new Size(finalSize.Width, 36);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 0) return;

            double trackHeight = 6;
            double trackY = (h - trackHeight) / 2.0;
            double radius = 3;

            // Background track.
            dc.DrawRoundedRectangle(new SolidColorBrush(TrackColor), null,
                new Rect(0, trackY, w, trackHeight), radius, radius);

            // Fill (accent) portion.
            double fraction = Normalize();
            if (fraction > 0.001)
            {
                dc.DrawRoundedRectangle(new SolidColorBrush(FillColor), null,
                    new Rect(0, trackY, fraction * w, trackHeight), radius, radius);
            }

            // Thumb.
            double thumbCenter = fraction * w;
            double thumbRadius = 8.5;
            Pen border = new Pen(new SolidColorBrush(ThumbBorderColor), 1);
            border.Freeze();
            dc.DrawEllipse(new SolidColorBrush(ThumbColor), border, new Point(thumbCenter, h / 2.0), thumbRadius, thumbRadius);

            // Focus ring for keyboard access.
            if (IsKeyboardFocusWithin)
            {
                Pen focusPen = new Pen(new SolidColorBrush(FocusColorWithAlpha(ThumbColor)), 2);
                focusPen.Freeze();
                dc.DrawEllipse(null, focusPen, new Point(thumbCenter, h / 2.0), thumbRadius + 3, thumbRadius + 3);
            }
        }

        private Color FocusColorWithAlpha(Color thumb)
        {
            Color accent = FillColor;
            return Color.FromArgb(160, accent.R, accent.G, accent.B);
        }

        private double Normalize()
        {
            double range = Maximum - Minimum;
            if (range <= 0) return 0;
            return Math.Max(0.0, Math.Min(1.0, (Value - Minimum) / range));
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            Point pt = e.GetPosition(this);
            double thumbCenter = Normalize() * ActualWidth;
            double hitWidth = 26;

            if (Math.Abs(pt.X - thumbCenter) <= hitWidth / 2.0)
            {
                _grabOffset = pt.X - thumbCenter;
            }
            else
            {
                _grabOffset = 0;
                SetFromPoint(pt.X);
            }

            _dragging = true;
            CaptureMouse();
            Keyboard.Focus(this);
            e.Handled = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_dragging) return;
            Point pt = e.GetPosition(this);
            SetFromPoint(pt.X - _grabOffset);
            e.Handled = true;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (!_dragging) return;
            _dragging = false;
            ReleaseMouseCapture();
            if (Committed != null) Committed();
            e.Handled = true;
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            // Keep drag alive while captured; only end if the cursor left with no capture.
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            double step = 0.05;
            if (e.Key == Key.Left || e.Key == Key.Down) { Value = Value - step; e.Handled = true; }
            else if (e.Key == Key.Right || e.Key == Key.Up) { Value = Value + step; e.Handled = true; }
            else if (e.Key == Key.Home) { Value = Minimum; e.Handled = true; }
            else if (e.Key == Key.End) { Value = Maximum; e.Handled = true; }
            else if (e.Key == Key.Escape) { e.Handled = true; }
            if (e.Handled && Committed != null) Committed();
        }

        private void SetFromPoint(double x)
        {
            double w = Math.Max(1, ActualWidth);
            double fraction = Math.Max(0.0, Math.Min(1.0, x / w));
            Value = Minimum + fraction * (Maximum - Minimum);
        }
    }
}
