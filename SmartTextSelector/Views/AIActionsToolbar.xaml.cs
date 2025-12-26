using System.Windows;

namespace SmartTextSelector.Views
{
    /// <summary>
    /// AIActionsToolbar.xaml 的交互逻辑
    /// </summary>
    public partial class AIActionsToolbar : Window
    {
        public string SelectedText { get; set; }

        public AIActionsToolbar(string selectedText)
        {
            InitializeComponent();
            SelectedText = selectedText;
        }

        private void TranslateButton_Click(object sender, RoutedEventArgs e)
        {
            // 在实际应用中，这里应该调用翻译服务
            MessageBox.Show($"翻译选中的文本: {SelectedText}", "翻译功能", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseToolbar();
        }

        private void SummarizeButton_Click(object sender, RoutedEventArgs e)
        {
            // 在实际应用中，这里应该调用摘要服务
            MessageBox.Show($"摘要选中的文本: {SelectedText}", "摘要功能", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseToolbar();
        }

        private void PolishButton_Click(object sender, RoutedEventArgs e)
        {
            // 在实际应用中，这里应该调用润色服务
            MessageBox.Show($"润色选中的文本: {SelectedText}", "润色功能", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseToolbar();
        }

        private void ExplainButton_Click(object sender, RoutedEventArgs e)
        {
            // 在实际应用中，这里应该调用解释服务
            MessageBox.Show($"解释选中的文本: {SelectedText}", "解释功能", MessageBoxButton.OK, MessageBoxImage.Information);
            CloseToolbar();
        }

        private void CloseToolbar()
        {
            this.Close();
        }
    }
}