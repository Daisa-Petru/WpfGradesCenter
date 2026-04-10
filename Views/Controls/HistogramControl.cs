using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace WpfGradesCenter.Views.Controls
{
    /// <summary>
    /// Draws a grade-distribution chart using a box-kernel density estimate:
    ///   h(x) = count of grades g where |x − g| ≤ Radius
    ///
    /// The resulting function is piecewise-constant.  Its breakpoints are exactly
    /// { g − Radius } ∪ { g + Radius } for every grade g, so we sample the
    /// midpoint of each interval and connect the heights as a filled step polygon.
    ///
    /// This degenerates to a classical histogram when all grades are spaced
    /// more than 2 × Radius apart, but for normally-distributed grades it produces
    /// a smooth, informative shape.
    /// </summary>
    public class HistogramControl : FrameworkElement
    {
        //  Tuning ─
        private const double Radius       = 0.3;   // half-width of the box kernel
        private const double GradeMin     = 1.0;
        private const double GradeMax     = 10.0;
        private const double GradeRange   = GradeMax - GradeMin;   // 9.0

        //  Layout ─
        private const double MarginLeft   = 54;
        private const double MarginRight  = 20;
        private const double MarginTop    = 28;    // room for the "You:" label
        private const double MarginBottom = 38;    // room for x-axis labels

        //  Drawing resources (created once, frozen) ─
        private readonly Brush    _fillBrush;
        private readonly Pen      _strokePen;
        private readonly Pen      _axisPen;
        private readonly Pen      _gridPen;
        private readonly Pen      _markerPen;
        private readonly Brush    _labelBrush;
        private readonly Brush    _markerBrush;
        private readonly Typeface _typeface;

        //  Data ─
        private IReadOnlyList<double>? _allGrades;
        public IReadOnlyList<double>? AllGrades
        {
            get => _allGrades;
            set { _allGrades = value; InvalidateVisual(); }
        }

        private double? _studentGrade;
        public double? StudentGrade
        {
            get => _studentGrade;
            set { _studentGrade = value; InvalidateVisual(); }
        }

        //  Constructor ─
        public HistogramControl()
        {
            _fillBrush   = MakeFrozenBrush(0x93, 0xC5, 0xFD, 0xCC); // semi-transparent blue
            _strokePen   = MakeFrozenPen(0x1D, 0x4E, 0xD8, 1.0);
            _axisPen     = MakeFrozenPen(0x47, 0x55, 0x69, 1.2);
            _gridPen     = MakeFrozenPen(0xE2, 0xE8, 0xF0, 1.0);
            _markerPen   = MakeFrozenPen(0xEF, 0x44, 0x44, 2.0);
            _labelBrush  = MakeFrozenBrush(0x64, 0x74, 0x8B);
            _markerBrush = MakeFrozenBrush(0xEF, 0x44, 0x44);
            _typeface    = new Typeface("Segoe UI");

            SizeChanged += (_, _) => InvalidateVisual();
        }

        //  Rendering ─
        protected override void OnRender(DrawingContext dc)
        {
            double w  = ActualWidth;
            double h  = ActualHeight;
            double pw = w - MarginLeft - MarginRight;
            double ph = h - MarginTop  - MarginBottom;

            if (pw <= 0 || ph <= 0) return;

            double ppd = VisualTreeHelper.GetDpi(this).PixelsPerDip;

            dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, w, h));

            var grades = AllGrades;
            if (grades == null || grades.Count == 0)
            {
                var msg = MakeText("No data available", 14, _labelBrush, ppd);
                dc.DrawText(msg, new Point(w / 2 - msg.Width / 2, h / 2 - msg.Height / 2));
                return;
            }

            //  Compute box-kernel step function ─
            var (stepXs, stepHeights) = ComputeKdeSteps(grades);

            int maxHeight = stepHeights.Count > 0 ? stepHeights.Max() : 1;
            if (maxHeight == 0) return;

            int yStep = ComputeNiceStep(maxHeight);
            int yMax  = yStep * (int)Math.Ceiling((double)maxHeight / yStep + 1e-9);
            if (yMax <= 0) yMax = yStep;

            //  Y-axis grid lines + labels 
            int tickCount = yMax / yStep;
            for (int t = 0; t <= tickCount; t++)
            {
                int    val = t * yStep;
                double y   = MarginTop + ph - ph * val / yMax;

                dc.DrawLine(_gridPen,
                    new Point(MarginLeft, y),
                    new Point(MarginLeft + pw, y));

                var ft = MakeText(val.ToString(), 11, _labelBrush, ppd);
                dc.DrawText(ft, new Point(MarginLeft - ft.Width - 5, y - ft.Height / 2));
            }

            //  Filled step-function polygon 
            double bottomY = MarginTop + ph;

            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                double x0 = MarginLeft + GradeToPixel(stepXs[0], pw);

                // start at the x-axis below the first breakpoint
                ctx.BeginFigure(new Point(x0, bottomY), isFilled: true, isClosed: true);

                for (int i = 0; i < stepHeights.Count; i++)
                {
                    double xLeft  = MarginLeft + GradeToPixel(stepXs[i],     pw);
                    double xRight = MarginLeft + GradeToPixel(stepXs[i + 1], pw);
                    double yTop   = MarginTop  + ph - ph * stepHeights[i] / yMax;

                    ctx.LineTo(new Point(xLeft,  yTop),   isStroked: true, isSmoothJoin: false);
                    ctx.LineTo(new Point(xRight, yTop),   isStroked: true, isSmoothJoin: false);
                }

                // close back down to the x-axis
                ctx.LineTo(new Point(
                    MarginLeft + GradeToPixel(stepXs[^1], pw), bottomY),
                    isStroked: true, isSmoothJoin: false);
            }
            geo.Freeze();
            dc.DrawGeometry(_fillBrush, _strokePen, geo);

            //  Axes (drawn on top of the polygon) ─
            dc.DrawLine(_axisPen,
                new Point(MarginLeft, MarginTop),
                new Point(MarginLeft, MarginTop + ph));
            dc.DrawLine(_axisPen,
                new Point(MarginLeft,      MarginTop + ph),
                new Point(MarginLeft + pw, MarginTop + ph));

            //  X-axis labels: 1 … 10 
            for (int i = 0; i <= 9; i++)
            {
                double grade = GradeMin + i;
                double x     = MarginLeft + GradeToPixel(grade, pw);
                var    ft    = MakeText(grade.ToString("F0"), 11, _labelBrush, ppd);
                dc.DrawText(ft, new Point(x - ft.Width / 2, MarginTop + ph + 6));
            }

            //  Student grade marker 
            if (StudentGrade.HasValue)
            {
                double markerX = MarginLeft +
                    GradeToPixel(Math.Clamp(StudentGrade.Value, GradeMin, GradeMax), pw);

                dc.DrawLine(_markerPen,
                    new Point(markerX, MarginTop),
                    new Point(markerX, MarginTop + ph));

                var lbl = MakeText($"You: {StudentGrade.Value:F2}", 11, _markerBrush, ppd);
                double lx = Math.Clamp(
                    markerX - lbl.Width / 2,
                    MarginLeft,
                    MarginLeft + pw - lbl.Width);
                dc.DrawText(lbl, new Point(lx, MarginTop - lbl.Height - 3));
            }
        }

        //  Box-kernel KDE 

        /// <summary>
        /// Computes the piecewise-constant step function:
        ///   h(x) = |{ g : |x − g| ≤ Radius }|
        ///
        /// Returns parallel lists:
        ///   stepXs      — sorted breakpoints (length N+1)
        ///   stepHeights — height of each interval (length N)
        /// </summary>
        private static (List<double> StepXs, List<int> StepHeights)
            ComputeKdeSteps(IReadOnlyList<double> grades)
        {
            // Breakpoints: the function only changes at g-r and g+r
            var bpSet = new SortedSet<double> { GradeMin, GradeMax };
            foreach (var g in grades)
            {
                bpSet.Add(Math.Max(GradeMin, g - Radius));
                bpSet.Add(Math.Min(GradeMax, g + Radius));
            }

            var bps = bpSet.ToList();     // sorted, deduplicated
            var heights = new List<int>(bps.Count - 1);

            for (int i = 0; i < bps.Count - 1; i++)
            {
                double mid = (bps[i] + bps[i + 1]) / 2.0;
                int    cnt = 0;
                foreach (var g in grades)
                    if (Math.Abs(g - mid) <= Radius) cnt++;
                heights.Add(cnt);
            }

            return (bps, heights);
        }

        //  Coordinate helpers 

        /// <summary>Maps a grade value in [1, 10] to a pixel offset within the plot area.</summary>
        private static double GradeToPixel(double grade, double plotWidth) =>
            (grade - GradeMin) / GradeRange * plotWidth;

        //  Drawing helpers ─

        private FormattedText MakeText(string text, double emSize, Brush brush, double ppd) =>
            new(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                _typeface, emSize, brush, ppd);

        private static SolidColorBrush MakeFrozenBrush(byte r, byte g, byte b, byte a = 0xFF)
        {
            var brush = new SolidColorBrush(Color.FromArgb(a, r, g, b));
            brush.Freeze();
            return brush;
        }

        private static Pen MakeFrozenPen(byte r, byte g, byte b, double thickness)
        {
            var pen = new Pen(MakeFrozenBrush(r, g, b), thickness);
            pen.Freeze();
            return pen;
        }

        private static int ComputeNiceStep(int maxValue)
        {
            if (maxValue <=    5) return   1;
            if (maxValue <=   10) return   2;
            if (maxValue <=   25) return   5;
            if (maxValue <=   50) return  10;
            if (maxValue <=  100) return  20;
            if (maxValue <=  250) return  50;
            if (maxValue <=  500) return 100;
            if (maxValue <= 1000) return 200;
            return 500;
        }
    }
}
