using System.Windows;

namespace SmartTextSelector.Utils
{
    public class WindowHelper
    {
        public static Point CalculateIconPosition(Point screenPosition, Size iconSize, Rect screenBounds)
        {
            // 计算图标位置，确保不会超出屏幕边界
            double x = screenPosition.X + 10; // 右偏移10像素
            double y = screenPosition.Y + 10; // 下偏移10像素

            // 确保图标不超出右边界
            if (x + iconSize.Width > screenBounds.Right)
            {
                x = screenBounds.Right - iconSize.Width;
            }

            // 确保图标不超出下边界
            if (y + iconSize.Height > screenBounds.Bottom)
            {
                y = screenBounds.Bottom - iconSize.Height;
            }

            // 确保图标不超出左边界
            if (x < screenBounds.Left)
            {
                x = screenBounds.Left;
            }

            // 确保图标不超出上边界
            if (y < screenBounds.Top)
            {
                y = screenBounds.Top;
            }

            return new Point(x, y);
        }
    }
}