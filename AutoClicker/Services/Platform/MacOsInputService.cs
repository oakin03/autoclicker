using System.Runtime.InteropServices;
using Avalonia.Input;

using AutoClicker.Services;
namespace AutoClicker.Services.Platform;

public sealed class MacOsInputService : IPlatformInputService
{
    public string PlatformName => "macOS Tahoe";
    public bool IsReady => AXIsProcessTrusted();
    public string StatusMessage => IsReady
        ? LocalizationService.T("platform.ready")
        : LocalizationService.T("platform.mac.permission");

    public void LeftClickAt(int x, int y)
    {
        if (!IsReady)
            throw new InvalidOperationException(StatusMessage);

        var point = new CGPoint(x, y);
        var warpResult = CGWarpMouseCursorPosition(point);
        if (warpResult != 0)
            throw new InvalidOperationException(LocalizationService.T("platform.mac.move", warpResult));

        PostMouseEvent(CGEventType.LeftMouseDown, point);
        PostMouseEvent(CGEventType.LeftMouseUp, point);
    }

    public bool IsKeyPressed(Key key)
    {
        if (!TryGetMacVirtualKey(key, out var code)) return false;
        try
        {
            return CGEventSourceKeyState(CGEventSourceStateID.CombinedSessionState, code);
        }
        catch
        {
            return false;
        }
    }

    public bool SupportsKey(Key key) => TryGetMacVirtualKey(key, out _);
    public void Dispose() { }

    private static bool TryGetMacVirtualKey(Key key, out ushort code)
    {
        code = key switch
        {
            Key.A => 0x00, Key.S => 0x01, Key.D => 0x02, Key.F => 0x03,
            Key.H => 0x04, Key.G => 0x05, Key.Z => 0x06, Key.X => 0x07,
            Key.C => 0x08, Key.V => 0x09, Key.B => 0x0B, Key.Q => 0x0C,
            Key.W => 0x0D, Key.E => 0x0E, Key.R => 0x0F, Key.Y => 0x10,
            Key.T => 0x11, Key.D1 => 0x12, Key.D2 => 0x13, Key.D3 => 0x14,
            Key.D4 => 0x15, Key.D6 => 0x16, Key.D5 => 0x17, Key.D9 => 0x19,
            Key.D7 => 0x1A, Key.D8 => 0x1C, Key.D0 => 0x1D, Key.O => 0x1F,
            Key.U => 0x20, Key.I => 0x22, Key.P => 0x23, Key.L => 0x25,
            Key.J => 0x26, Key.K => 0x28, Key.N => 0x2D, Key.M => 0x2E,
            Key.Enter => 0x24, Key.Tab => 0x30, Key.Space => 0x31,
            Key.Back => 0x33, Key.Escape => 0x35,
            Key.NumPad0 => 0x52, Key.NumPad1 => 0x53, Key.NumPad2 => 0x54,
            Key.NumPad3 => 0x55, Key.NumPad4 => 0x56, Key.NumPad5 => 0x57,
            Key.NumPad6 => 0x58, Key.NumPad7 => 0x59, Key.NumPad8 => 0x5B,
            Key.NumPad9 => 0x5C, Key.Decimal => 0x41, Key.Multiply => 0x43,
            Key.Add => 0x45, Key.Divide => 0x4B, Key.Subtract => 0x4E,
            Key.Home => 0x73, Key.PageUp => 0x74, Key.Delete => 0x75,
            Key.End => 0x77, Key.PageDown => 0x79,
            Key.Left => 0x7B, Key.Right => 0x7C, Key.Down => 0x7D, Key.Up => 0x7E,
            Key.F1 => 0x7A, Key.F2 => 0x78, Key.F3 => 0x63, Key.F4 => 0x76,
            Key.F5 => 0x60, Key.F6 => 0x61, Key.F7 => 0x62, Key.F8 => 0x64,
            Key.F9 => 0x65, Key.F10 => 0x6D, Key.F11 => 0x67, Key.F12 => 0x6F,
            Key.F13 => 0x69, Key.F14 => 0x6B, Key.F15 => 0x71, Key.F16 => 0x6A,
            Key.F17 => 0x40, Key.F18 => 0x4F, Key.F19 => 0x50, Key.F20 => 0x5A,
            _ => ushort.MaxValue
        };
        return code != ushort.MaxValue;
    }

    private static void PostMouseEvent(CGEventType type, CGPoint point)
    {
        var evt = CGEventCreateMouseEvent(IntPtr.Zero, type, point, CGMouseButton.Left);
        if (evt == IntPtr.Zero)
            throw new InvalidOperationException(LocalizationService.T("platform.mac.event"));

        try
        {
            CGEventPost(CGEventTapLocation.HID, evt);
        }
        finally
        {
            CFRelease(evt);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private readonly struct CGPoint
    {
        public readonly double X;
        public readonly double Y;
        public CGPoint(double x, double y) { X = x; Y = y; }
    }

    private enum CGEventType : uint { LeftMouseDown = 1, LeftMouseUp = 2 }
    private enum CGMouseButton : uint { Left = 0 }
    private enum CGEventTapLocation : uint { HID = 0 }
    private enum CGEventSourceStateID : int { CombinedSessionState = 0 }

    private const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";
    private const string CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation";
    private const string ApplicationServices = "/System/Library/Frameworks/ApplicationServices.framework/ApplicationServices";

    [DllImport(ApplicationServices)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool AXIsProcessTrusted();

    [DllImport(CoreGraphics)]
    private static extern int CGWarpMouseCursorPosition(CGPoint newCursorPosition);

    [DllImport(CoreGraphics)]
    private static extern IntPtr CGEventCreateMouseEvent(IntPtr source, CGEventType mouseType, CGPoint mouseCursorPosition, CGMouseButton mouseButton);

    [DllImport(CoreGraphics)]
    private static extern void CGEventPost(CGEventTapLocation tap, IntPtr @event);

    [DllImport(CoreGraphics)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool CGEventSourceKeyState(CGEventSourceStateID stateID, ushort key);

    [DllImport(CoreFoundation)]
    private static extern void CFRelease(IntPtr cf);
}
