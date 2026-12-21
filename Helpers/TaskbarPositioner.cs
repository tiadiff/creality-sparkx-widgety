using System.Windows;

namespace CrealitySparkXWidget.Helpers;

public static class TaskbarPositioner
{
    // Shadow padding inside WidgetWindow.xaml (<Grid Margin="10,10,10,8">)
    private const double ShadowLeft = 10.0;
    private const double ShadowRight = 10.0;
    private const double ShadowTop = 10.0;
    private const double ShadowBottom = 8.0;

    // Visual gap between the visible card border and taskbar / screen edges (matches Windows 11 flyouts)
    private const double VisualGap = 8.0;

    public static void PositionAboveTaskbar(Window window)
    {
        var cursorPoint = System.Windows.Forms.Cursor.Position;
        var screen = System.Windows.Forms.Screen.FromPoint(cursorPoint);

        double dpiScaleX = 1.0;
        double dpiScaleY = 1.0;

        var source = PresentationSource.FromVisual(window);
        if (source?.CompositionTarget != null)
        {
            dpiScaleX = source.CompositionTarget.TransformToDevice.M11;
            dpiScaleY = source.CompositionTarget.TransformToDevice.M22;
        }
        else
        {
            using var graphics = System.Drawing.Graphics.FromHwnd(IntPtr.Zero);
            dpiScaleX = graphics.DpiX / 96.0;
            dpiScaleY = graphics.DpiY / 96.0;
        }

        double workAreaLeft = screen.WorkingArea.Left / dpiScaleX;
        double workAreaTop = screen.WorkingArea.Top / dpiScaleY;
        double workAreaRight = workAreaLeft + (screen.WorkingArea.Width / dpiScaleX);
        double workAreaBottom = workAreaTop + (screen.WorkingArea.Height / dpiScaleY);

        double cursorX = cursorPoint.X / dpiScaleX;
        double cursorY = cursorPoint.Y / dpiScaleY;

        if (window.ActualHeight <= 0 || double.IsNaN(window.ActualHeight))
        {
            window.Measure(new System.Windows.Size(window.Width, double.PositiveInfinity));
        }

        double windowWidth = window.ActualWidth > 0 ? window.ActualWidth : (window.DesiredSize.Width > 0 ? window.DesiredSize.Width : window.Width);
        double windowHeight = window.ActualHeight > 0 ? window.ActualHeight : (window.DesiredSize.Height > 0 ? window.DesiredSize.Height : 460);
        if (windowHeight <= 0) windowHeight = 460;

        bool taskbarAtTop = screen.Bounds.Top != screen.WorkingArea.Top;
        bool taskbarAtLeft = screen.Bounds.Left != screen.WorkingArea.Left;
        bool taskbarAtRight = screen.Bounds.Right != screen.WorkingArea.Right;

        double targetLeft;
        double targetTop;

        if (taskbarAtTop)
        {
            targetTop = workAreaTop + VisualGap - ShadowTop;
            targetLeft = cursorX - (windowWidth / 2.0);
        }
        else if (taskbarAtLeft)
        {
            targetLeft = workAreaLeft + VisualGap - ShadowLeft;
            targetTop = cursorY - (windowHeight / 2.0);
        }
        else if (taskbarAtRight)
        {
            targetLeft = workAreaRight - windowWidth - VisualGap + ShadowRight;
            targetTop = cursorY - (windowHeight / 2.0);
        }
        else
        {
            // Standard bottom taskbar: snap visible card bottom edge neatly above taskbar
            targetTop = workAreaBottom - windowHeight - VisualGap + ShadowBottom;
            targetLeft = cursorX - (windowWidth / 2.0);
        }

        double minLeft = workAreaLeft + VisualGap - ShadowLeft;
        double maxLeft = workAreaRight - windowWidth - VisualGap + ShadowRight;
        double minTop = workAreaTop + VisualGap - ShadowTop;
        double maxTop = workAreaBottom - windowHeight - VisualGap + ShadowBottom;

        window.Left = Math.Clamp(targetLeft, minLeft, Math.Max(minLeft, maxLeft));
        window.Top = Math.Clamp(targetTop, minTop, Math.Max(minTop, maxTop));
    }
}
