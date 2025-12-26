using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace SmartTextSelector.Views
{
    /// <summary>
    /// AIFloatingIcon.xaml 的交互逻辑
    /// </summary>
    public partial class AIFloatingIcon : UserControl
    {
        // 定义一个事件，当鼠标悬停时触发
        public event EventHandler HoverActivated;
        
        // 定义一个事件，当鼠标离开时触发
        public event EventHandler HoverDeactivated;
        
        private DispatcherTimer _hoverTimer;
        
        public AIFloatingIcon()
        {
            InitializeComponent();
            
            _hoverTimer = new DispatcherTimer();
            _hoverTimer.Interval = TimeSpan.FromMilliseconds(300); // 300ms 延迟
            _hoverTimer.Tick += (s, e) => {
                HoverActivated?.Invoke(this, EventArgs.Empty);
                _hoverTimer.Stop();
            };
        }
        
        private void AIFloatingIcon_MouseEnter(object sender, MouseEventArgs e)
        {
            _hoverTimer.Stop(); // 防止重复触发
            _hoverTimer.Start();
        }
        
        private void AIFloatingIcon_MouseLeave(object sender, MouseEventArgs e)
        {
            _hoverTimer.Stop(); // 停止激活计时器
            HoverDeactivated?.Invoke(this, EventArgs.Empty);
        }
        
    }
}