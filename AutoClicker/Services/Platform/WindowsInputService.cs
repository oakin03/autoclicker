using System.ComponentModel;
using System.Runtime.InteropServices;
using Avalonia.Input;

using AutoClicker.Services;
namespace AutoClicker.Services.Platform;

public sealed class WindowsInputService : IPlatformInputService
{
    public string PlatformName => OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) ? "Windows 11" : "Windows 10";
    public bool IsReady => true;
    public string StatusMessage => LocalizationService.T("platform.ready");

    public void LeftClickAt(int x, int y)
    {
        if (!SetCursorPos(x, y))
            throw new Win32Exception(Marshal.GetLastWin32Error(), LocalizationService.T("platform.windows.cursor"));

        var inputs = new[]
        {
            new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTDOWN } },
            new INPUT { type = INPUT_MOUSE, mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTUP } }
        };

        var sent = SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
        if (sent != inputs.Length)
            throw new Win32Exception(Marshal.GetLastWin32Error(), LocalizationService.T("platform.windows.click"));
    }

    public bool IsKeyPressed(Key key)
    {
        if (!TryGetVirtualKey(key, out var vk)) return false;
        return (GetAsyncKeyState(vk) & 0x8000) != 0;
    }

    public bool SupportsKey(Key key) => TryGetVirtualKey(key, out _);
    public void Dispose() { }

    private static bool TryGetVirtualKey(Key key, out int vk)
    {
        var value = (int)key;
        if (value >= (int)Key.A && value <= (int)Key.Z)
        {
            vk = 0x41 + value - (int)Key.A;
            return true;
        }
        if (value >= (int)Key.D0 && value <= (int)Key.D9)
        {
            vk = 0x30 + value - (int)Key.D0;
            return true;
        }
        if (value >= (int)Key.NumPad0 && value <= (int)Key.NumPad9)
        {
            vk = 0x60 + value - (int)Key.NumPad0;
            return true;
        }
        if (value >= (int)Key.F1 && value <= (int)Key.F24)
        {
            vk = 0x70 + value - (int)Key.F1;
            return true;
        }

        vk = key switch
        {
            Key.Back => 0x08,
            Key.Tab => 0x09,
            Key.Enter => 0x0D,
            Key.Pause => 0x13,
            Key.CapsLock => 0x14,
            Key.Escape => 0x1B,
            Key.Space => 0x20,
            Key.PageUp => 0x21,
            Key.PageDown => 0x22,
            Key.End => 0x23,
            Key.Home => 0x24,
            Key.Left => 0x25,
            Key.Up => 0x26,
            Key.Right => 0x27,
            Key.Down => 0x28,
            Key.Insert => 0x2D,
            Key.Delete => 0x2E,
            Key.Multiply => 0x6A,
            Key.Add => 0x6B,
            Key.Subtract => 0x6D,
            Key.Decimal => 0x6E,
            Key.Divide => 0x6F,
            Key.NumLock => 0x90,
            Key.Scroll => 0x91,
            _ => -1
        };
        return vk >= 0;
    }

    private const int INPUT_MOUSE = 0;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public int type;
        public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}
