using System.Threading.Tasks;
using System.Windows;

namespace SmartTextSelector.Services
{
    public class ClipboardService
    {
        public static async Task SetTextAsync(string text)
        {
            await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                Clipboard.SetText(text);
            });
        }

        public static async Task<string> GetTextAsync()
        {
            return await Application.Current.Dispatcher.InvokeAsync(() =>
            {
                return Clipboard.GetText();
            });
        }
    }
}