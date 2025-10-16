using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Extention30; // Add this to reference Classes.cs

namespace Extention30
{
    public static class SampleDataViewer
    {
        // No gas network class definitions here.
        // All gas network classes (Pipe, Node, NetworkMatrix, etc.) are defined in Classes.cs and should be referenced from there.

        public static void PopulateSampleDataRow(
            StackPanel sampleDataRow,
            Dictionary<string, string> sampleFiles)
        {
            if (sampleDataRow == null) return;

            sampleDataRow.Children.Clear();

            foreach (KeyValuePair<string, string> file in sampleFiles)
            {
                GroupBox groupBox = CreateFileGroupBox(file.Key, file.Value);
                sampleDataRow.Children.Add(groupBox);
            }
        }

        private static GroupBox CreateFileGroupBox(string title, string filePath)
        {
            GroupBox groupBox = new GroupBox
            {
                Header = title,
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(5),
                Background = new SolidColorBrush(Color.FromArgb(30, 173, 216, 230))
            };

            StackPanel stackPanel = new StackPanel();

            StackPanel pathPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Margin = new Thickness(0, 0, 0, 5)
            };

            TextBox txtPath = new TextBox
            {
                Text = filePath,
                IsReadOnly = true,
                Width = 500,
                Margin = new Thickness(0, 0, 5, 0)
            };

            Button btnCopy = new Button
            {
                Content = "کپی آدرس",
                Width = 80,
                Background = Brushes.LightGray
            };

            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(filePath);
                MessageBox.Show("آدرس فایل در کلیپ‌برد کپی شد", "موفقیت");
            };

            pathPanel.Children.Add(txtPath);
            pathPanel.Children.Add(btnCopy);
            stackPanel.Children.Add(pathPanel);

            DataGrid dataGrid = CreateDataGridForCsv(filePath);
            stackPanel.Children.Add(dataGrid);

            groupBox.Content = stackPanel;
            return groupBox;
        }

        private static DataGrid CreateDataGridForCsv(string filePath)
        {
            DataGrid dataGrid = new DataGrid
            {
                Height = 200,
                Width = 700,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                AutoGenerateColumns = true,
                Margin = new Thickness(0, 5, 0, 0),
                FontFamily = new FontFamily("B Nazanin"),
                FontSize = 12
            };

            try
            {
                if (File.Exists(filePath))
                {
                    DataTable dataTable = ReadCsvToDataTable(filePath);
                    dataGrid.ItemsSource = dataTable?.DefaultView;
                }
                else
                {
                    dataGrid.ItemsSource = new List<string> { "فایل یافت نشد" };
                }
            }
            catch (Exception ex)
            {
                dataGrid.ItemsSource = new List<string> { $"خطا در خواندن فایل: {ex.Message}" };
            }

            return dataGrid;
        }

        public static DataTable ReadCsvToDataTable(string filePath)
        {
            DataTable dataTable = new DataTable();

            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string headerLine = reader.ReadLine();
                if (string.IsNullOrEmpty(headerLine))
                    return dataTable;

                string[] headers = ParseCsvLine(headerLine);
                foreach (string header in headers)
                {
                    dataTable.Columns.Add(header.Trim('"'));
                }

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrEmpty(line)) continue;

                    string[] values = ParseCsvLine(line);
                    dataTable.Rows.Add(values);
                }
            }

            return dataTable;
        }

        private static string[] ParseCsvLine(string line)
        {
            List<string> values = new List<string>();
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            foreach (char c in line)
            {
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            values.Add(current.ToString());
            return values.ToArray();
        }
    }
}