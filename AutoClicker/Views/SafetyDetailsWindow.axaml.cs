using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AutoClicker.Services;

namespace AutoClicker.Views;

public partial class SafetyDetailsWindow : Window
{
    public SafetyDetailsWindow()
    {
        AvaloniaXamlLoader.Load(this);
        ApplyLanguage();
        this.FindControl<Button>("CloseButton")!.Click += (_, _) => Close();
    }

    private void ApplyLanguage()
    {
        Title = LocalizationService.T("details.title");
        this.FindControl<TextBlock>("TitleText")!.Text = LocalizationService.T("details.title");
        this.FindControl<TextBlock>("IntroText")!.Text = LocalizationService.T("details.intro");
        this.FindControl<TextBlock>("LoopTitleText")!.Text = LocalizationService.T("details.loop.title");
        this.FindControl<TextBlock>("LoopBodyText")!.Text = LocalizationService.T("details.loop.body");
        this.FindControl<TextBlock>("HotkeyTitleText")!.Text = LocalizationService.T("details.hotkey.title");
        this.FindControl<TextBlock>("HotkeyBodyText")!.Text = LocalizationService.T("details.hotkey.body");
        this.FindControl<TextBlock>("IntervalTitleText")!.Text = LocalizationService.T("details.interval.title");
        this.FindControl<TextBlock>("IntervalBodyText")!.Text = LocalizationService.T("details.interval.body");
        this.FindControl<TextBlock>("PlanTitleText")!.Text = LocalizationService.T("details.plan.title");
        this.FindControl<TextBlock>("PlanBodyText")!.Text = LocalizationService.T("details.plan.body");
        this.FindControl<Button>("CloseButton")!.Content = LocalizationService.T("details.close");
    }
}
