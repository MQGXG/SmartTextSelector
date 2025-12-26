using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartTextSelector.Models;
using SmartTextSelector.Services;
using System.Windows;

namespace SmartTextSelector.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly EnhancedTextSelectionService _textSelectionService;
        private readonly AIService _aiService;
        
        private string _selectedText;
        public string SelectedText
        {
            get => _selectedText;
            set => SetProperty(ref _selectedText, value);
        }

        private Point _iconPosition;
        public Point IconPosition
        {
            get => _iconPosition;
            set => SetProperty(ref _iconPosition, value);
        }

        public IRelayCommand CopyToClipboardCommand { get; }
        public IRelayCommand TranslateCommand { get; }
        public IRelayCommand SummarizeCommand { get; }
        public IRelayCommand PolishCommand { get; }
        public IRelayCommand ExplainCommand { get; }

        public MainViewModel(EnhancedTextSelectionService textSelectionService = null)
        {
            // 初始化服务
            // 注意：在实际应用中，这些服务应该通过依赖注入容器来解析
            if (textSelectionService != null)
            {
                _textSelectionService = textSelectionService;
            }
            else
            {
                _textSelectionService = new EnhancedTextSelectionService();
            }
            //_clipboardService = new ClipboardService();  // 移除这一行，因为 ClipboardService 的方法是静态的
            
            // 这里使用示例配置
            var aiConfig = new AIConfig();
            _aiService = new AIService(aiConfig);

            // 订阅文本选择事件
            _textSelectionService.TextSelected += OnTextSelected;
            if (textSelectionService == null)
            {
                _textSelectionService.Start();
            }

            // 初始化命令
            CopyToClipboardCommand = new RelayCommand(async () => 
            {
                if (!string.IsNullOrEmpty(SelectedText))
                {
                    await ClipboardService.SetTextAsync(SelectedText);  // 直接调用静态方法
                }
            });

            TranslateCommand = new RelayCommand(async () =>
            {
                if (!string.IsNullOrEmpty(SelectedText))
                {
                    var result = await _aiService.TranslateTextAsync(SelectedText);
                    // 在实际应用中，这里应该显示结果
                    MessageBox.Show(result);
                }
            });

            SummarizeCommand = new RelayCommand(async () =>
            {
                if (!string.IsNullOrEmpty(SelectedText))
                {
                    var result = await _aiService.SummarizeTextAsync(SelectedText);
                    // 在实际应用中，这里应该显示结果
                    MessageBox.Show(result);
                }
            });

            PolishCommand = new RelayCommand(async () =>
            {
                if (!string.IsNullOrEmpty(SelectedText))
                {
                    var result = await _aiService.PolishTextAsync(SelectedText);
                    // 在实际应用中，这里应该显示结果
                    MessageBox.Show(result);
                }
            });

            ExplainCommand = new RelayCommand(async () =>
            {
                if (!string.IsNullOrEmpty(SelectedText))
                {
                    var result = await _aiService.ExplainTextAsync(SelectedText);
                    // 在实际应用中，这里应该显示结果
                    MessageBox.Show(result);
                }
            });
        }

        private void OnTextSelected(object sender, TextSelectionEventArgs e)
        {
            SelectedText = e.SelectedText;
            IconPosition = e.ScreenPosition;
        }
    }
}