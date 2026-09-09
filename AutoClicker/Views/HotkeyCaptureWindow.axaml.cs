using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using AutoClicker.Services;

namespace AutoClicker.Views;

public partial class HotkeyCaptureWindow : Window
{
    private readonly Func<Key, bool> _isSupported;
    private readonly TextBlock _hintText;

    public Key? SelectedKey { get; private set; }

    // Required by Avalonia's runtime XAML loader.
    public HotkeyCaptureWindow() : this(_ => true)
    {
    }

    public HotkeyCaptureWindow(Func<Key, bool> isSupported)
    {
        _isSupported = isSupported;
        AvaloniaXamlLoader.Load(this);
        _hintText = this.FindControl<TextBlock>("HintText")!;
        ApplyLanguage();
        this.FindControl<Button>("CancelButton")!.Click += (_, _) => Close(false);
        KeyDown += OnKeyDown;
    }

    private void ApplyLanguage()
    {
        Title = LocalizationService.T("dialog.hotkey.title");
        this.FindControl<TextBlock>("HeadingText")!.Text = LocalizationService.T("dialog.hotkey.heading");
        this.FindControl<TextBlock>("PressText")!.Text = LocalizationService.T("dialog.hotkey.press");
        _hintText.Text = LocalizationService.T("dialog.hotkey.hint");
        this.FindControl<Button>("CancelButton")!.Content = LocalizationService.T("dialog.cancel");
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        e.Handled = true;

        if (e.Key == Key.None)
            return;

        if (HotkeyUtilities.IsModifierOnly(e.Key))
        {
            _hintText.Text = LocalizationService.T("dialog.hotkey.modifier");
            return;
        }

        if (!_isSupported(e.Key))
        {
            _hintText.Text = LocalizationService.T("dialog.hotkey.unsupported", HotkeyUtilities.DisplayName(e.Key));
            return;
        }

        SelectedKey = e.Key;
        Close(true);
    }
}
