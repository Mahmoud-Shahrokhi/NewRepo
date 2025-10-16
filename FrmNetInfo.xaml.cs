using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Controls;
using Extention30;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Extention30
{
    public partial class FrmNetInfo : ProWindow
    {
        private const string TempFolder = @"D:\KurdistanGas\Extention30\Temperory";
        private double _currentFontSize = 12;

        private readonly Dictionary<string, DataSet> _sheetDataSets = new Dictionary<string, DataSet>();
        private readonly Dictionary<string, List<string>> _sheetNames = new Dictionary<string, List<string>>();

        private readonly string[] _sampleDataFiles = {
            Path.Combine(TempFolder, "FittingsSample.csv"),
            Path.Combine(TempFolder, "PipesSample.csv"),
            Path.Combine(TempFolder, "NonPipeComponentsSample.csv"),
            Path.Combine(TempFolder, "CpointSample.csv"),
            Path.Combine(TempFolder, "FeedPointSample.csv")
        };

        private readonly Dictionary<string, string> _fileTitleMappings = new Dictionary<string, string>
        {
            { "FittingsSample.csv", "فیتینگ‌ها" },
            { "PipesSample.csv", "پایپ‌ها" },
            { "NonPipeComponentsSample.csv", "اجزای غیر لوله‌ای" },
            { "CpointSample.csv", "نقاط مصرف" },
            { "FeedPointSample.csv", "نقاط تغذیه" }
        };

        public FrmNetInfo()
        {
            if (!Directory.Exists(TempFolder))
                Directory.CreateDirectory(TempFolder);

            InitializeComponent();
            this.Closed += FrmNetInfo_Closed;
        }

        private void FrmNetInfo_Closed(object sender, EventArgs e)
        {
            ArcGIS.Desktop.Framework.Contracts.DockPane mainWindow = FrameworkApplication.DockPaneManager.Find("Extention30_FrmMain");
            mainWindow?.Activate();
        }

        private void ToggleRowVisibility(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowName)
            {
                StackPanel rowPanel = this.FindName(rowName) as StackPanel;
                if (rowPanel != null)
                {
                    rowPanel.Visibility = rowPanel.Visibility == Visibility.Visible
                        ? Visibility.Collapsed
                        : Visibility.Visible;
                }
            }
        }

        private void SelectExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                try
                {
                    DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
                    TextBox textBox = this.FindName($"Txt{rowType}Path") as TextBox;
                    ComboBox comboBox = this.FindName($"Cmb{rowType}Sheets") as ComboBox;

                    if (dataGrid != null && textBox != null && comboBox != null)
                    {
                        if (rowType == "NetworkMatrix")
                        {
                            // ... [کد JSON بدون تغییر] ...
                        }
                        else
                        {
                            OpenFileDialog openFileDialog = new OpenFileDialog
                            {
                                Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls|CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                                Title = "انتخاب فایل داده"
                            };

                            if (openFileDialog.ShowDialog() == true)
                            {
                                string filePath = openFileDialog.FileName;
                                string extension = Path.GetExtension(filePath).ToLower();
                                List<string> sheets;
                                DataSet dataSet = null;

                                if (extension == ".xlsx" || extension == ".xls")
                                {
                                    ExcelFilePicker picker = new ExcelFilePicker();
                                    dataSet = picker.ReadExcelFile(filePath, out sheets);
                                }
                                else if (extension == ".csv")
                                {
                                    dataSet = CSVFilePicker.ReadCSVFile(filePath, out sheets);
                                }
                                else
                                {
                                    RTLInfoBox.Show("فرمت فایل پشتیبانی نمی‌شود", "خطا");
                                    return;
                                }

                                if (dataSet != null && sheets != null && sheets.Count > 0)
                                {
                                    textBox.Text = filePath;
                                    comboBox.ItemsSource = sheets;
                                    comboBox.SelectedIndex = 0;
                                    _sheetDataSets[rowType] = dataSet;
                                    _sheetNames[rowType] = sheets;
                                    dataGrid.ItemsSource = dataSet.Tables[0].DefaultView;
                                    dataGrid.Visibility = Visibility.Visible;
                                    textBox.Visibility = Visibility.Visible;
                                    comboBox.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    RTLInfoBox.Show("هیچ داده‌ای در فایل یافت نشد", "خطا");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    RTLInfoBox.Show($"خطا در بارگذاری فایل: {ex.Message}", "خطا");
                }
            }
        }

        private void CreateExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                try
                {
                    TextBox textBox = this.FindName($"Txt{rowType}Path") as TextBox;
                    DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
                    ComboBox comboBox = this.FindName($"Cmb{rowType}Sheets") as ComboBox;

                    if (dataGrid != null && textBox != null && comboBox != null)
                    {
                        SaveFileDialog saveFileDialog = new SaveFileDialog
                        {
                            Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*",
                            Title = "ذخیره فایل جدید"
                        };

                        if (saveFileDialog.ShowDialog() == true)
                        {
                            string filePath = saveFileDialog.FileName;
                            ExcelFilePicker.CreateNewExcelFile(filePath, dataGrid.Columns.Select(c => c.Header.ToString()).ToArray());
                            textBox.Text = filePath;
                            comboBox.Items.Clear();
                            comboBox.Items.Add("Sheet1");
                            comboBox.SelectedIndex = 0;
                            textBox.Visibility = Visibility.Visible;
                            comboBox.Visibility = Visibility.Visible;
                            RTLInfoBox.Show("فایل با موفقیت ایجاد شد", "موفقیت");
                        }
                    }
                }
                catch (Exception ex)
                {
                    RTLInfoBox.Show($"خطا در ایجاد فایل: {ex.Message}", "خطا");
                }
            }
        }

        private void OpenExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox textBox = this.FindName($"Txt{rowType}Path") as TextBox;
                if (textBox != null && !string.IsNullOrEmpty(textBox.Text) && File.Exists(textBox.Text))
                {
                    System.Diagnostics.Process.Start(textBox.Text);
                }
                else
                {
                    RTLInfoBox.Show("فایلی برای باز کردن انتخاب نشده است", "خطا");
                }
            }
        }

        private void CopyPath_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox textBox = this.FindName($"Txt{rowType}Path") as TextBox;
                if (textBox != null && !string.IsNullOrEmpty(textBox.Text))
                {
                    System.Windows.Clipboard.SetText(textBox.Text);
                    RTLInfoBox.Show("آدرس فایل کپی شد", "موفقیت");
                }
            }
        }

        private void DeleteExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox textBox = this.FindName($"Txt{rowType}Path") as TextBox;
                if (textBox != null && !string.IsNullOrEmpty(textBox.Text) && File.Exists(textBox.Text))
                {
                    if (RTLConfirmationBox.Show("آیا مطمئن هستید که می‌خواهید فایل را حذف کنید؟", "تأیید حذف"))
                    {
                        File.Delete(textBox.Text);
                        textBox.Text = string.Empty;
                        DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
                        ComboBox comboBox = this.FindName($"Cmb{rowType}Sheets") as ComboBox;
                        if (dataGrid != null) dataGrid.ItemsSource = null;
                        if (comboBox != null) comboBox.Items.Clear();
                        dataGrid.Visibility = Visibility.Collapsed;
                        textBox.Visibility = Visibility.Collapsed;
                        comboBox.Visibility = Visibility.Collapsed;
                        RTLInfoBox.Show("فایل با موفقیت حذف شد", "موفقیت");
                    }
                }
                else
                {
                    RTLInfoBox.Show("فایلی برای حذف انتخاب نشده است", "خطا");
                }
            }
        }

        private void SheetSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.Tag is string rowType)
            {
                DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
                if (dataGrid != null && comboBox.SelectedItem != null)
                {
                    string selectedSheet = comboBox.SelectedItem.ToString();
                    if (_sheetDataSets.ContainsKey(rowType) && _sheetDataSets[rowType].Tables.Contains(selectedSheet))
                    {
                        dataGrid.ItemsSource = _sheetDataSets[rowType].Tables[selectedSheet].DefaultView;
                    }
                }
            }
        }

        private void BtnFontDecrease_Click(object sender, RoutedEventArgs e)
        {
            _currentFontSize = Math.Max(8, _currentFontSize - 2);
            UpdateFontSize();
        }

        private void BtnFontReset_Click(object sender, RoutedEventArgs e)
        {
            _currentFontSize = 12;
            UpdateFontSize();
        }

        private void BtnFontIncrease_Click(object sender, RoutedEventArgs e)
        {
            _currentFontSize = Math.Min(24, _currentFontSize + 2);
            UpdateFontSize();
        }

        private void UpdateFontSize()
        {
            UpdateFontSizeRecursive(MainPanel);
        }

        private void UpdateFontSizeRecursive(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is TextBox tb)
                {
                    tb.FontSize = _currentFontSize;
                    tb.FlowDirection = FlowDirection.RightToLeft;
                    tb.TextAlignment = TextAlignment.Right;
                }
                else if (child is DataGrid dg)
                {
                    dg.FontSize = _currentFontSize;
                    dg.FlowDirection = FlowDirection.RightToLeft;
                }
                else if (child is Label lb)
                {
                    lb.FontSize = _currentFontSize;
                    lb.FlowDirection = FlowDirection.RightToLeft;
                    lb.HorizontalContentAlignment = HorizontalAlignment.Right;
                }
                else if (child is Button btn)
                {
                    btn.FontSize = _currentFontSize;
                    btn.FlowDirection = FlowDirection.RightToLeft;
                }
                else if (child is ComboBox cb)
                {
                    cb.FontSize = _currentFontSize;
                    cb.FlowDirection = FlowDirection.RightToLeft;
                }
                else if (child is StackPanel sp)
                {
                    sp.FlowDirection = FlowDirection.RightToLeft;
                    UpdateFontSizeRecursive(sp);
                }
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            string rtlMessage = "آیا از خروج مطمئن هستید؟";
            string rtlCaption = "\u200Fتأیید خروج";

            if (RTLConfirmationBox.Show(rtlMessage, rtlCaption))
            {
                this.Close();
            }
        }

        private void BtnDeleteSampleData_Click(object sender, RoutedEventArgs e)
        {
            foreach (string file in _sampleDataFiles)
            {
                if (File.Exists(file))
                    File.Delete(file);
            }
            SampleDataRow.Visibility = Visibility.Collapsed;
            RTLInfoBox.Show("داده‌های نمونه حذف شدند.", "موفقیت");
        }
        private void BtnConfirmSampleData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int fittingsCount = int.Parse(TxtFittingsCount.Text);
                int pipesCount = int.Parse(TxtPipesCount.Text);
                int nonPipeComponentsCount = int.Parse(TxtNonPipeComponentsCount.Text);
                int consumptionPointsCount = int.Parse(TxtConsumptionPointsCount.Text);
                int feedPointsCount = int.Parse(TxtFeedPointsCount.Text);

                const int maxRows = 1000;
                if (fittingsCount > maxRows || pipesCount > maxRows || nonPipeComponentsCount > maxRows ||
                    consumptionPointsCount > maxRows || feedPointsCount > maxRows)
                {
                    RTLInfoBox.Show($"تعداد ردیف‌ها نمی‌تواند بیشتر از {maxRows} باشد.", "خطا");
                    return;
                }

                if (fittingsCount <= 0 || pipesCount <= 0 || nonPipeComponentsCount <= 0 ||
                    consumptionPointsCount <= 0 || feedPointsCount <= 0)
                {
                    RTLInfoBox.Show("لطفاً مقادیر مثبت وارد کنید.", "خطا");
                    return;
                }

                var sampleTables = SampleNetwork.GenerateSampleNetworkTables(
                    fittingsCount, pipesCount, nonPipeComponentsCount, consumptionPointsCount, feedPointsCount);

                foreach (var kvp in sampleTables)
                {
                    RTLInfoBox.Show($"جدول {kvp.Key} شامل {kvp.Value.Count} رکورد است.", "اطلاعات");
                }

                if (!sampleTables.Any() || sampleTables.All(kvp => kvp.Value.Count == 0))
                {
                    RTLInfoBox.Show("هیچ داده‌ای برای ذخیره‌سازی تولید نشد.", "خطا");
                    return;
                }

                SampleDataRow.Children.Clear();

                foreach (var kvp in sampleTables)
                {
                    var label = new Label
                    {
                        Content = $"جدول نمونه {kvp.Key}",
                        FontWeight = FontWeights.Bold,
                        Margin = new Thickness(0, 10, 0, 5),
                        FlowDirection = FlowDirection.RightToLeft
                    };
                    SampleDataRow.Children.Add(label);

                    var dataTable = ToDataTable(kvp.Value);

                    // ایجاد ScrollViewer با FlowDirection چپ به راست
                    var scrollViewer = new ScrollViewer
                    {
                        HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                        MaxHeight = 400,
                        Margin = new Thickness(0, 0, 0, 10),
                        FlowDirection = FlowDirection.LeftToRight // اسکرول در سمت راست
                    };

                    var dataGrid = new DataGrid
                    {
                        ItemsSource = dataTable.DefaultView,
                        AutoGenerateColumns = true,
                        IsReadOnly = true,
                        FontSize = _currentFontSize,
                        FlowDirection = FlowDirection.RightToLeft // محتوا راست به چپ
                    };

                    scrollViewer.Content = dataGrid;
                    SampleDataRow.Children.Add(scrollViewer);
                }

                SaveSampleData(sampleTables);

                RTLInfoBox.Show("داده‌های نمونه با موفقیت ایجاد و ذخیره شدند.", "موفقیت");
                SampleDataRow.Visibility = Visibility.Visible;
                BtnDeleteSampleData.Visibility = Visibility.Visible;
            }
            catch (FormatException)
            {
                RTLInfoBox.Show("لطفاً مقادیر عددی معتبر وارد کنید.", "خطا");
            }
            catch (StackOverflowException ex)
            {
                RTLInfoBox.Show($"خطای سرریز پشته: {ex.Message}. لطفاً تعداد ردیف‌ها را کاهش دهید یا داده‌های ورودی را بررسی کنید.", "خطا");
            }
            catch (Exception ex)
            {
                RTLInfoBox.Show($"خطا: {ex.Message}", "خطا");
            }
        }
        private DataTable ToDataTable(List<object> items)
        {
            if (items == null || items.Count == 0)
            {
                RTLInfoBox.Show("داده‌های ورودی برای تبدیل به جدول خالی هستند.", "خطا");
                return new DataTable();
            }

            var table = new DataTable();
            var firstItem = items[0];
            var properties = firstItem.GetType().GetProperties();

            // افزودن ستون شماره ردیف
            table.Columns.Add("شماره ردیف", typeof(int));

            // افزودن سایر ستون‌ها با بررسی نوع معتبر
            foreach (var prop in properties)
            {
                var propType = prop.PropertyType;
                if (propType.IsValueType || propType == typeof(string))
                {
                    table.Columns.Add(prop.Name, propType);
                }
                else
                {
                    // برای انواع پیچیده، به جای نوع اصلی از string استفاده می‌کنیم
                    table.Columns.Add(prop.Name, typeof(string));
                }
            }

            // پر کردن جدول با داده‌ها و شماره ردیف
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var values = new List<object> { i + 1 }; // شماره ردیف (شروع از 1)

                foreach (var prop in properties)
                {
                    try
                    {
                        var value = prop.GetValue(item);
                        values.Add(value ?? "");
                    }
                    catch (Exception ex)
                    {
                        // در صورت خطا، مقدار خالی قرار می‌دهیم
                        values.Add("");
                        RTLInfoBox.Show($"خطا در خواندن ویژگی {prop.Name}: {ex.Message}", "هشدار");
                    }
                }

                table.Rows.Add(values.ToArray());
            }

            return table;
        }
        private void SaveSampleData(Dictionary<string, List<object>> sampleTables)
        {
            var fileMappings = new Dictionary<string, string>
            {
                { "فیتینگ‌ها", "FittingsSample.csv" },
                { "پایپ‌ها", "PipesSample.csv" },
                { "اجزای غیر لوله‌ای", "NonPipeComponentsSample.csv" },
                { "نقاط مصرف", "CpointSample.csv" },
                { "نقاط تغذیه", "FeedPointSample.csv" }
            };

            try
            {
                if (!Directory.Exists(TempFolder))
                {
                    Directory.CreateDirectory(TempFolder);
                }
            }
            catch (Exception ex)
            {
                RTLInfoBox.Show($"خطا در ایجاد پوشه موقت: {ex.Message}", "خطا");
                return;
            }

            foreach (var kvp in sampleTables)
            {
                if (fileMappings.TryGetValue(kvp.Key, out string fileName))
                {
                    if (kvp.Value == null || kvp.Value.Count == 0)
                    {
                        RTLInfoBox.Show($"داده‌های {kvp.Key} خالی هستند و نمی‌توانند ذخیره شوند.", "خطا");
                        continue;
                    }

                    try
                    {
                        string fullPath = Path.Combine(TempFolder, fileName);
                        switch (kvp.Key)
                        {
                            case "فیتینگ‌ها":
                                CsvUtility.SaveToCsv(kvp.Value.Cast<Fitting>().ToList(), fullPath);
                                break;
                            case "پایپ‌ها":
                                CsvUtility.SaveToCsv(kvp.Value.Cast<Pipe>().ToList(), fullPath);
                                break;
                            case "اجزای غیر لوله‌ای":
                                CsvUtility.SaveToCsv(kvp.Value.Cast<NonPipeComponent>().ToList(), fullPath);
                                break;
                            case "نقاط مصرف":
                                CsvUtility.SaveToCsv(kvp.Value.Cast<AggregatedConsumptionPoint>().ToList(), fullPath);
                                break;
                            case "نقاط تغذیه":
                                CsvUtility.SaveToCsv(kvp.Value.Cast<FeedingPoint>().ToList(), fullPath);
                                break;
                            default:
                                RTLInfoBox.Show($"نوع داده برای {kvp.Key} ناشناخته است.", "خطا");
                                continue;
                        }
                        RTLInfoBox.Show($"فایل {fileName} با موفقیت ذخیره شد.", "موفقیت");
                    }
                    catch (Exception ex)
                    {
                        RTLInfoBox.Show($"خطا در ذخیره فایل {fileName}: {ex.Message}", "خطا");
                    }
                }
            }
        }

        private void GenerateSampleData_Click(object sender, RoutedEventArgs e)
        {
            if (SampleDataRow.Visibility == Visibility.Visible)
            {
                SampleDataRow.Visibility = Visibility.Collapsed;
                BtnConfirmSampleData.IsEnabled = false;
                BtnDeleteSampleData.Visibility = Visibility.Collapsed;
                SampleDataRow.Children.Clear();
                return;
            }

            bool hasSampleData = _sampleDataFiles.Any(file => File.Exists(file));

            if (hasSampleData)
            {
                if (RTLConfirmationBox.Show("داده‌های نمونه از قبل وجود دارند. آیا می‌خواهید آن‌ها را حذف کنید؟", "تأیید حذف"))
                {
                    try
                    {
                        foreach (string file in _sampleDataFiles)
                        {
                            if (File.Exists(file))
                                File.Delete(file);
                        }
                        RTLInfoBox.Show("داده‌های نمونه قبلی حذف شدند.", "موفقیت");
                    }
                    catch (Exception ex)
                    {
                        RTLInfoBox.Show($"خطا در حذف داده‌های نمونه: {ex.Message}", "خطا");
                        return;
                    }
                }
                else
                {
                    DisplayExistingSampleData();
                    return;
                }
            }

            SampleDataRow.Visibility = Visibility.Visible;

            TxtFittingsCount.Text = "50";
            TxtPipesCount.Text = "100";
            TxtNonPipeComponentsCount.Text = "30";
            TxtConsumptionPointsCount.Text = "80";
            TxtFeedPointsCount.Text = "20";

            BtnConfirmSampleData.IsEnabled = true;
            BtnDeleteSampleData.Visibility = Visibility.Collapsed;
        }
        private void DisplayExistingSampleData()
        {
            SampleDataRow.Children.Clear();
            SampleDataRow.Visibility = Visibility.Visible;
            BtnDeleteSampleData.Visibility = Visibility.Visible;

            foreach (string filePath in _sampleDataFiles)
            {
                if (File.Exists(filePath))
                {
                    string fileName = Path.GetFileName(filePath);
                    string title = _fileTitleMappings.TryGetValue(fileName, out string mappedTitle)
                        ? mappedTitle
                        : fileName;

                    try
                    {
                        var label = new Label
                        {
                            Content = $"جدول نمونه {title}",
                            FontWeight = FontWeights.Bold,
                            Margin = new Thickness(0, 10, 0, 5),
                            FlowDirection = FlowDirection.RightToLeft
                        };
                        SampleDataRow.Children.Add(label);

                        DataTable dataTable = SampleDataViewer.ReadCsvToDataTable(filePath);
                        if (dataTable.Rows.Count > 0)
                        {
                            // افزودن ستون شماره ردیف به DataTable
                            DataTable numberedTable = new DataTable();
                            numberedTable.Columns.Add("شماره ردیف", typeof(int));
                            foreach (DataColumn col in dataTable.Columns)
                            {
                                numberedTable.Columns.Add(col.ColumnName, col.DataType);
                            }

                            // پر کردن جدول جدید با همه ردیف‌ها
                            int rowNumber = 1;
                            foreach (DataRow row in dataTable.Rows)
                            {
                                var newRow = numberedTable.NewRow();
                                newRow["شماره ردیف"] = rowNumber++;
                                foreach (DataColumn col in dataTable.Columns)
                                {
                                    newRow[col.ColumnName] = row[col];
                                }
                                numberedTable.Rows.Add(newRow);
                            }

                            // ایجاد ScrollViewer با FlowDirection چپ به راست
                            var scrollViewer = new ScrollViewer
                            {
                                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                                MaxHeight = 400,
                                Margin = new Thickness(0, 0, 0, 10),
                                FlowDirection = FlowDirection.LeftToRight // اسکرول در سمت راست
                            };

                            var dataGrid = new DataGrid
                            {
                                ItemsSource = numberedTable.DefaultView,
                                AutoGenerateColumns = true,
                                IsReadOnly = true,
                                FontSize = _currentFontSize,
                                FlowDirection = FlowDirection.RightToLeft // محتوا راست به چپ
                            };

                            scrollViewer.Content = dataGrid;
                            SampleDataRow.Children.Add(scrollViewer);

                            RTLInfoBox.Show($"داده‌های {title} با موفقیت بارگذاری شدند.", "موفقیت");
                        }
                        else
                        {
                            RTLInfoBox.Show($"فایل {fileName} خالی است.", "هشدار");
                        }
                    }
                    catch (Exception ex)
                    {
                        RTLInfoBox.Show($"خطا در خواندن فایل {fileName}: {ex.Message}", "خطا");
                    }
                }
            }

            if (SampleDataRow.Children.Count == 0)
            {
                RTLInfoBox.Show("هیچ داده نمونه‌ای برای نمایش یافت نشد.", "هشدار");
                SampleDataRow.Visibility = Visibility.Collapsed;
                BtnDeleteSampleData.Visibility = Visibility.Collapsed;
            }
        }
    }
}