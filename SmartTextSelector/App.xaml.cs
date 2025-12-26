using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Forms;
using SmartTextSelector.Services;

namespace SmartTextSelector
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private System.Windows.Forms.NotifyIcon _notifyIcon;
        private MainWindow _mainWindow;
        private EnhancedTextSelectionService _selectionService;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 创建全局文本选择服务
            _selectionService = new EnhancedTextSelectionService();
            
            // 创建系统托盘图标
            CreateNotifyIcon();

            // 创建主窗口但不显示
            _mainWindow = new MainWindow(_selectionService);
            _mainWindow.Show();
            _mainWindow.Hide(); // 立即隐藏，但仍保持活动状态以运行文本选择服务
            
            // 订阅主窗口的状态变化事件
            _mainWindow.StateChanged += MainWindow_StateChanged;
        }

        private void CreateNotifyIcon()
        {
            _notifyIcon = new System.Windows.Forms.NotifyIcon();
            
            // 从资源文件夹加载图标
            try
            {
                // 尝试从资源文件加载图标
                string iconPath = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly()?.Location), "Resources", "AppIcon.ico");
                if (File.Exists(iconPath))
                {
                    _notifyIcon.Icon = new Icon(iconPath);
                }
                else
                {
                    // 如果找不到文件，则使用默认图标
                    _notifyIcon.Icon = SystemIcons.Application;
                }
            }
            catch
            {
                // 如果无法加载图标，则使用默认图标
                _notifyIcon.Icon = SystemIcons.Application;
            }
            
            _notifyIcon.Visible = true;
            _notifyIcon.Text = "SmartTextSelector";

            // 添加上下文菜单
            System.Windows.Forms.ContextMenuStrip contextMenu = new System.Windows.Forms.ContextMenuStrip();
            
            System.Windows.Forms.ToolStripMenuItem openItem = new System.Windows.Forms.ToolStripMenuItem("打开");
            openItem.Click += (sender, args) => 
            { 
                _mainWindow.Show(); 
                _mainWindow.WindowState = System.Windows.WindowState.Normal; 
            };
            contextMenu.Items.Add(openItem);
            
            System.Windows.Forms.ToolStripMenuItem exitItem = new System.Windows.Forms.ToolStripMenuItem("退出");
            exitItem.Click += (sender, args) => Shutdown();
            contextMenu.Items.Add(exitItem);
            _notifyIcon.ContextMenuStrip = contextMenu;

            // 点击托盘图标显示/隐藏主窗口
            _notifyIcon.Click += (sender, args) =>
            {
                if (_mainWindow.IsVisible)
                {
                    _mainWindow.Hide();
                }
                else
                {
                    _mainWindow.Show();
                    _mainWindow.WindowState = System.Windows.WindowState.Normal;
                }
            };
        }

        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (_mainWindow.WindowState == System.Windows.WindowState.Minimized)
            {
                _mainWindow.Hide();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _selectionService?.Dispose();
            _notifyIcon?.Dispose();
            base.OnExit(e);
        }
    }
}