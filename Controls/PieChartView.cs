using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace GhorSongsar.Controls;

public class PieChartView : GraphicsView
{
    public static readonly BindableProperty EarningsProperty = BindableProperty.Create(
        nameof(Earnings), typeof(double), typeof(PieChartView), 0d,
        propertyChanged: OnChartPropertyChanged);

    public static readonly BindableProperty ExpensesProperty = BindableProperty.Create(
        nameof(Expenses), typeof(double), typeof(PieChartView), 0d,
        propertyChanged: OnChartPropertyChanged);

    public static readonly BindableProperty HoleColorProperty = BindableProperty.Create(
        nameof(HoleColor), typeof(Color), typeof(PieChartView), Colors.White,
        propertyChanged: OnChartPropertyChanged);

    private readonly EarnSpendChartDrawable _drawable = new();

    public PieChartView()
    {
        Drawable = _drawable;
    }

    public double Earnings
    {
        get => (double)GetValue(EarningsProperty);
        set => SetValue(EarningsProperty, value);
    }

    public double Expenses
    {
        get => (double)GetValue(ExpensesProperty);
        set => SetValue(ExpensesProperty, value);
    }

    public Color HoleColor
    {
        get => (Color)GetValue(HoleColorProperty);
        set => SetValue(HoleColorProperty, value);
    }

    private static void OnChartPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var view = (PieChartView)bindable;
        view._drawable.Earnings = view.Earnings;
        view._drawable.Expenses = view.Expenses;
        view._drawable.HoleColor = view.HoleColor;
        view.Invalidate();
    }
}
