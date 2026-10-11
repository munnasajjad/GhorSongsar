namespace GhorSongsar.Controls;

public class EarnSpendChartDrawable : IDrawable
{
    public double Earnings { get; set; }

    public double Expenses { get; set; }

    public Color HoleColor { get; set; } = Colors.White;

    public Color EarnColor { get; set; } = Color.FromArgb("#0E7C61");

    public Color SpendColor { get; set; } = Color.FromArgb("#C2413B");

    public Color TrackColor { get; set; } = Color.FromArgb("#E1E1E1");

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var size = MathF.Min(dirtyRect.Width, dirtyRect.Height);
        if (size <= 0)
            return;

        var cx = dirtyRect.Center.X;
        var cy = dirtyRect.Center.Y;
        var radius = size / 2f;

        canvas.FillColor = TrackColor;
        canvas.FillEllipse(new RectF(cx - radius, cy - radius, size, size));

        var total = Earnings + Expenses;
        if (total > 0)
        {
            var earnSweep = (float)(Earnings / total * 360.0);

            if (earnSweep > 0.001f)
            {
                canvas.FillColor = EarnColor;
                canvas.FillPath(BuildSlice(cx, cy, radius, -90f, earnSweep));
            }

            if (earnSweep < 359.999f)
            {
                canvas.FillColor = SpendColor;
                canvas.FillPath(BuildSlice(cx, cy, radius, -90f + earnSweep, 360f - earnSweep));
            }
        }

        var holeRadius = radius * 0.58f;
        canvas.FillColor = HoleColor;
        canvas.FillEllipse(new RectF(cx - holeRadius, cy - holeRadius, holeRadius * 2f, holeRadius * 2f));
    }

    private static PathF BuildSlice(float cx, float cy, float radius, float startDegrees, float sweepDegrees)
    {
        var path = new PathF();
        path.MoveTo(cx, cy);

        var steps = Math.Max(3, (int)(sweepDegrees / 3f));
        for (var i = 0; i <= steps; i++)
        {
            var angle = (startDegrees + sweepDegrees * i / steps) * MathF.PI / 180f;
            path.LineTo(cx + radius * MathF.Cos(angle), cy + radius * MathF.Sin(angle));
        }

        path.Close();
        return path;
    }
}
