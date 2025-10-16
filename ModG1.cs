using System;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Extention30
{
    public class ModG1
    {
        private readonly TextBox _textBox;

        public ModG1(TextBox textBox)
        {
            _textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
        }

        public async Task RunAsync()
        {
            await UpdateTextAsync("اجرای برنامه شناسایی فیچرهای انتخاب شده، آغاز پردازش...", Brushes.Red, 16);
        }

        private async Task UpdateTextAsync(string text, Brush foreground, int fontSize)
        {
            await _textBox.Dispatcher.InvokeAsync(() =>
            {
                _textBox.Text = text;
                _textBox.Foreground = foreground;
                _textBox.FontSize = fontSize;
                _textBox.TextAlignment = System.Windows.TextAlignment.Left;
            });
        }
       
    }
}