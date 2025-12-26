using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Input;

namespace SmartTextSelector.Services
{
    public class TextSelectionEventArgs : EventArgs
    {
        public string SelectedText { get; set; }
        public Point ScreenPosition { get; set; }
    }

    public class EnhancedTextSelectionService : IDisposable
    {
        private const int WH_MOUSE_LL = 14;
        private const int WM_LBUTTONUP = 0x0202;

        private IntPtr _hookId = IntPtr.Zero;
        private LowLevelMouseProc _proc;
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        private DateTime _lastMouseDownTime;
        private Point _lastMouseDownPosition;

        public event EventHandler<TextSelectionEventArgs> TextSelected;

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook,
            LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
            IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr lpdwProcessId);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct GUITHREADINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hwndActive;
            public IntPtr hwndFocus;
            public IntPtr hwndCapture;
            public IntPtr hwndMenuOwner;
            public IntPtr hwndMoveSize;
            public IntPtr hwndCaret;
            public RECT rcCaret;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        public void Start()
        {
            _proc = HookCallback;
            using (var curProcess = System.Diagnostics.Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                _hookId = SetWindowsHookEx(WH_MOUSE_LL, _proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && wParam == (IntPtr)WM_LBUTTONUP)
            {
                // 获取鼠标位置
                MSLLHOOKSTRUCT hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                Point mousePosition = new Point(hookStruct.pt.X, hookStruct.pt.Y);

                // 检查是否是点击操作（而不是拖拽）
                TimeSpan timeSinceMouseDown = DateTime.Now - _lastMouseDownTime;
                double distance = Math.Sqrt(Math.Pow(mousePosition.X - _lastMouseDownPosition.X, 2) + 
                                         Math.Pow(mousePosition.Y - _lastMouseDownPosition.Y, 2));

                // 如果是点击（时间短且移动距离小）则不处理
                if (timeSinceMouseDown.TotalMilliseconds < 100 && distance < 2)
                {
                    return CallNextHookEx(_hookId, nCode, wParam, lParam);
                }

                // 使用异步任务处理文本选择，避免阻塞钩子
                _ = System.Threading.Tasks.Task.Run(() => ProcessTextSelection(mousePosition));
            }
            else if (nCode >= 0 && wParam == (IntPtr)0x0201) // WM_LBUTTONDOWN
            {
                // 记录鼠标按下时间和位置
                MSLLHOOKSTRUCT hookStruct = Marshal.PtrToStructure<MSLLHOOKSTRUCT>(lParam);
                _lastMouseDownTime = DateTime.Now;
                _lastMouseDownPosition = new Point(hookStruct.pt.X, hookStruct.pt.Y);
                
                // 调试输出
                System.Diagnostics.Debug.WriteLine($"Mouse Down at ({_lastMouseDownPosition.X}, {_lastMouseDownPosition.Y})");
            }

            return CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        private async void ProcessTextSelection(Point mousePosition)
        {
            try
            {
                // 短暂延迟以确保文本选择完成
                await System.Threading.Tasks.Task.Delay(50);

                // 获取选中的文本
                string selectedText = GetSelectedText();
                
                // 调试输出
                System.Diagnostics.Debug.WriteLine($"Selected Text: '{selectedText}', Length: {selectedText?.Length}");
                
                // 获取选中文本的位置
                Point textPosition = GetSelectedTextPosition();
                
                // 即使文本为空也要触发事件，让UI有机会处理
                TextSelected?.Invoke(this, new TextSelectionEventArgs
                {
                    SelectedText = selectedText,
                    ScreenPosition = textPosition
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in ProcessTextSelection: {ex.Message}");
            }
        }

        private string GetSelectedText()
        {
            try
            {
                // 使用 UI Automation 获取选中文本
                string selectedText = GetSelectedTextUsingUIA();
                
                System.Diagnostics.Debug.WriteLine($"GetSelectedText result: '{selectedText}'");
                return selectedText;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetSelectedText exception: {ex.Message}");
                return string.Empty;
            }
        }
        
        private string GetSelectedTextUsingUIA()
        {
            try
            {
                // 获取当前焦点元素
                AutomationElement focusedElement = AutomationElement.FocusedElement;
                
                if (focusedElement != null)
                {
                    // 尝试获取文本模式
                    object patternObj;
                    if (focusedElement.TryGetCurrentPattern(TextPattern.Pattern, out patternObj))
                    {
                        TextPattern textPattern = patternObj as TextPattern;
                        if (textPattern != null)
                        {
                            // 获取当前选择的文本范围
                            TextPatternRange[] selectionRanges = textPattern.GetSelection();
                            
                            if (selectionRanges != null && selectionRanges.Length > 0)
                            {
                                // 获取第一个选择范围的文本
                                string selectedText = selectionRanges[0].GetText(-1); // -1 表示获取全部文本
                                
                                if (!string.IsNullOrEmpty(selectedText))
                                {
                                    System.Diagnostics.Debug.WriteLine($"UIA GetSelectedText result: '{selectedText}'");
                                    return selectedText;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"UIA获取文本失败: {ex.Message}");
            }
            
            return string.Empty;
        }
        
        private Point GetSelectedTextPosition()
        {
            try
            {
                // 获取前台窗口句柄
                IntPtr foregroundWindow = GetForegroundWindow();
                
                // 获取窗口线程ID
                uint threadId = GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
                
                // 获取线程信息
                GUITHREADINFO guiThreadInfo = new GUITHREADINFO();
                guiThreadInfo.cbSize = Marshal.SizeOf(guiThreadInfo);
                
                if (GetGUIThreadInfo(threadId, ref guiThreadInfo))
                {
                    // 返回光标位置作为文本位置
                    return new Point(guiThreadInfo.rcCaret.left, guiThreadInfo.rcCaret.top);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting text position: {ex.Message}");
            }
            
            // 如果无法获取光标位置，则返回默认鼠标位置
            return _lastMouseDownPosition;
        }

        public void Dispose()
        {
            if (_hookId != IntPtr.Zero)
            {
                UnhookWindowsHookEx(_hookId);
            }
        }
    }
}