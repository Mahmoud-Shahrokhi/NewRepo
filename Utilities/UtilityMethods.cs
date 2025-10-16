using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Extention30
{
    /// <summary>
    /// سامانه مدیریت قابلیت اطمینان شبکه توزیع گاز طبیعی - پیام تأیید با انتخاب
    /// </summary>
    public class RTLConfirmationBox : Window
    {
        public bool Result { get; private set; }

        public RTLConfirmationBox(string message, string title)
        {
            Title = title;
            Width = 350;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FlowDirection = FlowDirection.RightToLeft;
            ResizeMode = ResizeMode.NoResize;

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock
            {
                Text = message,
                TextAlignment = TextAlignment.Right,
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            });

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 20, 0, 0) };
            var yesBtn = new Button { Content = "بله", Width = 70, Margin = new Thickness(5) };
            var noBtn = new Button { Content = "خیر", Width = 70, Margin = new Thickness(5) };

            yesBtn.Click += (s, e) => { Result = true; Close(); };
            noBtn.Click += (s, e) => { Result = false; Close(); };

            buttons.Children.Add(yesBtn);
            buttons.Children.Add(noBtn);
            stack.Children.Add(buttons);

            Content = stack;
        }

        public static bool Show(string message, string title)
        {
            var box = new RTLConfirmationBox(message, title);
            box.ShowDialog();
            return box.Result;
        }
    }

    /// <summary>
    /// سامانه مدیریت قابلیت اطمینان شبکه توزیع گاز طبیعی - پیام اطلاع‌رسانی با تأیید
    /// </summary>
    public class RTLInfoBox : Window
    {
        public RTLInfoBox(string message, string title)
        {
            Title = title;
            Width = 350;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            FlowDirection = FlowDirection.RightToLeft;
            ResizeMode = ResizeMode.NoResize;

            var stack = new StackPanel { Margin = new Thickness(10) };
            stack.Children.Add(new TextBlock
            {
                Text = message,
                TextAlignment = TextAlignment.Right,
                FontSize = 14,
                TextWrapping = TextWrapping.Wrap
            });

            var okBtn = new Button
            {
                Content = "تأیید",
                Width = 80,
                Margin = new Thickness(0, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            okBtn.Click += (s, e) => Close();

            stack.Children.Add(okBtn);
            Content = stack;
        }

        public static void Show(string message, string title)
        {
            var box = new RTLInfoBox(message, title);
            box.ShowDialog();
        }
    }

    /// <summary>
    /// کلاس کمکی برای عملیات مرتبط با فایل‌های CSV
    /// </summary>
    public static class CsvUtility
    {
        public static void SaveToCsv<T>(List<T> items, string filePath)
        {
            if (items == null || items.Count == 0)
                return;

            var properties = typeof(T).GetProperties();
            var lines = new List<string>();

            // سرستون‌ها
            var headers = new List<string> { "شماره ردیف" };
            headers.AddRange(properties.Select(p => p.Name));
            lines.Add(string.Join(",", headers));

            // داده‌ها
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var values = new List<string> { (i + 1).ToString() };
                foreach (var prop in properties)
                {
                    var value = prop.GetValue(item)?.ToString() ?? "";
                    values.Add($"\"{value.Replace("\"", "\"\"")}\""); // فرمت CSV
                }
                lines.Add(string.Join(",", values));
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }
    }
}