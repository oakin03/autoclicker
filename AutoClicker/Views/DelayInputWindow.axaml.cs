using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AutoClicker.Models;
using AutoClicker.Services;

namespace AutoClicker.Views;

public partial class DelayInputWindow : Window
{
    private readonly NumericUpDown _delayBox;
    private readonly ComboBox _unitBox;

    public decimal DelayValue => Math.Clamp(_delayBox.Value ?? AppLimits.MinDelayFor(DelayUnit), AppLimits.MinDelayFor(DelayUnit), AppLimits.MaxDelayFor(DelayUnit));
    public DelayUnit DelayUnit => _unitBox.SelectedIndex switch
    {
        1 => DelayUnit.Second,
        2 => DelayUnit.Minute,
        _ => DelayUnit.Millisecond
    };

    // Required by Avalonia's runtime XAML loader.
    public DelayInputWindow() : this(500m, DelayUnit.Millisecond)
    {
    }

    public DelayInputWindow(decimal value, DelayUnit unit)
    {
        AvaloniaXamlLoader.Load(this);
        _delayBox = this.FindControl<NumericUpDown>("DelayBox")!;
        _unitBox = this.FindControl<ComboBox>("UnitBox")!;

        ApplyLanguage();

        _unitBox.SelectedIndex = unit switch
        {
            DelayUnit.Second => 1,
            DelayUnit.Minute => 2,
            _ => 0
        };
        UpdateLimits();
        _delayBox.Value = Math.Clamp(value, AppLimits.MinDelayFor(unit), AppLimits.MaxDelayFor(unit));

        _unitBox.SelectionChanged += (_, _) => UpdateLimits();
        this.FindControl<Button>("OkButton")!.Click += (_, _) => Close(true);
        this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(false);
    }

    private void ApplyLanguage()
    {
        Title = LocalizationService.T("dialog.delay.title");
        this.FindControl<TextBlock>("HeadingText")!.Text = LocalizationService.T("dialog.delay.heading");
        this.FindControl<TextBlock>("MinimumText")!.Text = LocalizationService.T("dialog.delay.minimum");
        this.FindControl<ComboBoxItem>("MillisecondsItem")!.Content = LocalizationService.T("unit.ms");
        this.FindControl<ComboBoxItem>("SecondsItem")!.Content = LocalizationService.T("unit.second");
        this.FindControl<ComboBoxItem>("MinutesItem")!.Content = LocalizationService.T("unit.minute");
        this.FindControl<Button>("CancelButton")!.Content = LocalizationService.T("dialog.cancel");
        this.FindControl<Button>("OkButton")!.Content = LocalizationService.T("dialog.ok");
    }

    private void UpdateLimits()
    {
        var min = AppLimits.MinDelayFor(DelayUnit);
        var max = AppLimits.MaxDelayFor(DelayUnit);
        _delayBox.Minimum = min;
        _delayBox.Maximum = max;
        _delayBox.Increment = DelayUnit == DelayUnit.Millisecond ? 100m : 1m;
        _delayBox.Value = Math.Clamp(_delayBox.Value ?? min, min, max);
    }
}
