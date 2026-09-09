using Avalonia.Input;

namespace AutoClicker.Services;

public static class HotkeyUtilities
{
    public static bool IsModifierOnly(Key key) => key is
        Key.LeftShift or Key.RightShift or
        Key.LeftCtrl or Key.RightCtrl or
        Key.LeftAlt or Key.RightAlt or
        Key.LWin or Key.RWin;

    public static string DisplayName(Key key) => key switch
    {
        Key.Enter => "Enter",
        Key.Escape => "Esc",
        Key.Back => "Backspace",
        Key.PageUp => "Page Up",
        Key.PageDown => "Page Down",
        Key.Space => "Space",
        Key.Left => "←",
        Key.Right => "→",
        Key.Up => "↑",
        Key.Down => "↓",
        _ when (int)key >= (int)Key.D0 && (int)key <= (int)Key.D9 => ((int)key - (int)Key.D0).ToString(),
        _ => key.ToString()
    };
}
