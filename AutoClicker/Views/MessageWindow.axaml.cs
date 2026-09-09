using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AutoClicker.Services;

namespace AutoClicker.Views;

public partial class MessageWindow : Window
{
    // Required by Avalonia's runtime XAML loader.
    public MessageWindow() : this(string.Empty, string.Empty)
    {
    }

    public MessageWindow(string title, string message)
    {
        AvaloniaXamlLoader.Load(this);
        Title = title;
        this.FindControl<TextBlock>("TitleText")!.Text = title;
        this.FindControl<TextBlock>("MessageText")!.Text = message;
        var okButton = this.FindControl<Button>("OkButton")!;
        okButton.Content = LocalizationService.T("dialog.ok");
        okButton.Click += (_, _) => Close();
    }

    public static Task ShowAsync(Window owner, string title, string message) =>
        new MessageWindow(title, message).ShowDialog(owner);
}
