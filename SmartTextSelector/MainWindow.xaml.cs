using SmartTextSelector.Services;
using SmartTextSelector.Views;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using RoutedEventArgs = System.Windows.RoutedEventArgs;

namespace SmartTextSelector
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private EnhancedTextSelectionService _selectionService;
        private AIFloatingIcon _floatingIcon;
        private string _selectedText = "";
        private Window _currentFloatingWindow = null;
        private AIActionsToolbar _currentToolbar = null; // 添加当前工具栏引用

        public MainWindow(EnhancedTextSelectionService selectionService = null)
        {
            InitializeComponent();
            InitializeSelectionService(selectionService);
            
            // 处理窗口关闭事件，将其最小化到系统托盘而不是关闭
            this.Closing += MainWindow_Closing;
            
            // 设置窗口停靠在屏幕右侧
            this.Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 获取主屏幕的工作区大小
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            
            // 设置窗口高度为屏幕高度
            this.Height = screenHeight;
            
            // 设置窗口位置在屏幕右侧
            this.Left = screenWidth - this.Width;
            
            // 设置窗口顶部对齐
            this.Top = 0;
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void InitializeSelectionService(EnhancedTextSelectionService selectionService = null)
        {
            if (selectionService != null)
            {
                _selectionService = selectionService;
                // 如果服务已经启动，则不需要再次启动
                _selectionService.TextSelected += OnTextSelected;
            }
            else
            {
                _selectionService = new EnhancedTextSelectionService();
                _selectionService.TextSelected += OnTextSelected;
                _selectionService.Start();
            }

            // 创建悬浮图标（初始隐藏）
            _floatingIcon = new AIFloatingIcon();
        }

        private void OnTextSelected(object sender, TextSelectionEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($"OnTextSelected called with text: '{e.SelectedText}' at position ({e.ScreenPosition.X}, {e.ScreenPosition.Y})");
            
            // 只有当选中文本不为空时才显示图标
            if (string.IsNullOrEmpty(e.SelectedText))
            {
                System.Diagnostics.Debug.WriteLine("Skipping icon display because no text was selected");
                return;
            }
            
            Dispatcher.Invoke(() =>
            {
                // 隐藏之前的图标和工具栏
                RemoveFloatingIcon();
                CloseCurrentToolbar();

                // 保存选中的文本
                _selectedText = e.SelectedText;

                // 显示新的悬浮图标
                ShowFloatingIcon(e.ScreenPosition);
            });
        }

        private void ShowFloatingIcon(Point screenPosition)
        {
            System.Diagnostics.Debug.WriteLine($"ShowFloatingIcon called at position ({screenPosition.X}, {screenPosition.Y})");
            
            // 计算图标尺寸
            Size iconSize = new Size(32, 32);
            
            // 获取屏幕边界
            Rect screenBounds = Utils.ScreenHelper.GetScreenBounds(screenPosition);
            
            // 使用工具类计算图标位置，确保它靠近选中文本且不会超出屏幕边界
            Point finalPosition = Utils.WindowHelper.CalculateIconPosition(screenPosition, iconSize, screenBounds);
            
            // 创建一个新的窗口来承载悬浮图标
            _currentFloatingWindow = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = System.Windows.Media.Brushes.Transparent,
                Topmost = true,
                ShowInTaskbar = false,
                ResizeMode = ResizeMode.NoResize,
                SizeToContent = SizeToContent.WidthAndHeight,
                Left = finalPosition.X,
                Top = finalPosition.Y
            };

            // 将图标添加到窗口
            _currentFloatingWindow.Content = _floatingIcon;
            
            // 添加点击事件
            _floatingIcon.MouseLeftButtonDown += OnFloatingIconClicked;
            
            // 添加悬停事件
            _floatingIcon.HoverActivated += OnFloatingIconHoverActivated;
            _floatingIcon.HoverDeactivated += OnFloatingIconHoverDeactivated;
            
            // 显示窗口
            _currentFloatingWindow.Show();
            
            System.Diagnostics.Debug.WriteLine($"Floating icon window shown at ({_currentFloatingWindow.Left}, {_currentFloatingWindow.Top})");
        }

        private async void OnFloatingIconClicked(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 复制文本到剪贴板
            await ClipboardService.SetTextAsync(_selectedText);
            
            // 获取图标位置以定位工具栏
            Point iconPosition = new Point(_currentFloatingWindow.Left, _currentFloatingWindow.Top);

            // 显示AI工具栏
            ShowAIToolbar(iconPosition);

            // 隐藏悬浮图标
            RemoveFloatingIcon();
        }

        private void RemoveFloatingIcon()
        {
            System.Diagnostics.Debug.WriteLine("RemoveFloatingIcon called");
            
            if (_currentFloatingWindow != null)
            {
                _floatingIcon.MouseLeftButtonDown -= OnFloatingIconClicked;
                _floatingIcon.HoverActivated -= OnFloatingIconHoverActivated;
                _floatingIcon.HoverDeactivated -= OnFloatingIconHoverDeactivated;
                _currentFloatingWindow.Close();
                _currentFloatingWindow = null;
                
                System.Diagnostics.Debug.WriteLine("Floating icon removed");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("No floating icon to remove");
            }
        }

        private async void OnFloatingIconHoverActivated(object sender, EventArgs e)
        {
            // 复制文本到剪贴板
            await ClipboardService.SetTextAsync(_selectedText);
            
            // 获取图标位置以定位工具栏
            Point iconPosition = new Point(_currentFloatingWindow.Left, _currentFloatingWindow.Top);

            // 显示AI工具栏
            ShowAIToolbar(iconPosition);
        }

        private void OnFloatingIconHoverDeactivated(object sender, EventArgs e)
        {
            // 延迟关闭工具栏，以防用户正在尝试移动到工具栏上
            // 增加延迟时间以改善用户体验
            Dispatcher.BeginInvoke(new Action(() =>
            {
                System.Threading.Tasks.Task.Delay(1000).ContinueWith(_ =>
                {
                    Dispatcher.BeginInvoke(new Action(CloseCurrentToolbar));
                });
            }));
        }

        private void ShowAIToolbar(Point iconPosition)
        {
            // 关闭已存在的工具栏
            CloseCurrentToolbar();
            
            // 创建并显示新工具栏
            _currentToolbar = new AIActionsToolbar(_selectedText)
            {
                Left = iconPosition.X,
                Top = iconPosition.Y + 35 // 在图标下方显示
            };
            
            // 订阅工具栏关闭事件
            _currentToolbar.Closed += (s, e) => _currentToolbar = null;
            
            _currentToolbar.Show();
        }
        
        private void CloseCurrentToolbar()
        {
            if (_currentToolbar != null)
            {
                _currentToolbar.Close();
                _currentToolbar = null;
            }
        }
        
        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // 取消关闭操作
            e.Cancel = true;
            
            // 隐藏窗口而不是关闭
            this.Hide();
        }
        
        private void MoveToLeft_Click(object sender, RoutedEventArgs e)
        {
            // 居左功能实现
        }

        private void MoveToRight_Click(object sender, RoutedEventArgs e)
        {
            // 居右功能实现
        }

        private void ToggleTopmost_Click(object sender, RoutedEventArgs e)
        {
            // 置顶功能实现
        }

        protected override void OnClosed(EventArgs e)
        {
            System.Diagnostics.Debug.WriteLine("MainWindow closing");
            _selectionService?.Dispose();
            base.OnClosed(e);
        }
    }
}