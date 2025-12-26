using System.Windows;

namespace SmartTextSelector.Utils
{
    public class ScreenHelper
    {
        public static Rect GetScreenBounds(Point position)
        {
            // 获取指定点所在的屏幕边界
            // 在多显示器环境中这很重要
            var screen = System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point((int)position.X, (int)position.Y));
            var bounds = screen.Bounds;
            return new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }

        public static Rect GetPrimaryScreenBounds()
        {
            // 获取主屏幕边界
            var bounds = System.Windows.Forms.Screen.PrimaryScreen.Bounds;
            return new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }
    }
}