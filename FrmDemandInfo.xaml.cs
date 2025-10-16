using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Controls;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using MessageBox = ArcGIS.Desktop.Framework.Dialogs.MessageBox;

namespace Extention30
{
    public partial class FrmDemandInfo : ProWindow
    {
        private const string TempFolder = @"D:\KurdistanGas\Extention30\Temperory";
        private double _currentFontSize = 12;

        // ذخیره اطلاعات شیت‌ها برای هر ردیف
        private readonly Dictionary<string, DataSet> _sheetDataSets = new Dictionary<string, DataSet>();
        private readonly Dictionary<string, List<string>> _sheetNames = new Dictionary<string, List<string>>();

        public FrmDemandInfo()
        {
            // ایجاد پوشه موقت
            if (!Directory.Exists(TempFolder))
                Directory.CreateDirectory(TempFolder);

            InitializeComponent();

            // استفاده از رویداد Closed
            this.Closed += FrmDemandInfo_Closed;
        }

        private void FrmDemandInfo_Closed(object sender, EventArgs e)
        {
            // نمایش پنجره اصلی هنگام بستن این پنجره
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
                        // Special handling for network matrix (JSON files)
                        if (rowType == "NetworkMatrix")
                        {
                            // ... [کد JSON بدون تغییر] ...
                        }
                        else // For other rows (Excel/CSV)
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
                                    // اصلاح شده: ارسال filePath به عنوان پارامتر اول
                                    dataSet = picker.ReadExcelFile(filePath, out sheets);
                                }
                                else if (extension == ".csv")
                                {
                                    dataSet = CSVFilePicker.ReadCSVFile(filePath, out sheets);
                                }
                                else
                                {
                                    MessageBox.Show("فرمت فایل پشتیبانی نمی‌شود", "خطا");
                                    return;
                                }

                                if (dataSet != null && sheets != null && sheets.Count > 0)
                                {
                                    _sheetDataSets[rowType] = dataSet;
                                    _sheetNames[rowType] = sheets;

                                    textBox.Text = filePath;
                                    textBox.Visibility = Visibility.Visible;

                                    comboBox.ItemsSource = sheets;
                                    comboBox.SelectedIndex = 0;
                                    comboBox.Visibility = sheets.Count > 1 ? Visibility.Visible : Visibility.Collapsed;

                                    ShowSelectedSheet(rowType, 0);
                                    dataGrid.Visibility = Visibility.Visible;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطا در انتخاب فایل: {ex.Message}", "خطا");
                }
            }
        }
        private void ShowSelectedSheet(string rowType, int sheetIndex)
        {
            if (_sheetDataSets.ContainsKey(rowType) &&
                _sheetNames.ContainsKey(rowType) &&
                sheetIndex >= 0 &&
                sheetIndex < _sheetNames[rowType].Count)
            {
                DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
                if (dataGrid != null)
                {
                    dataGrid.ItemsSource = _sheetDataSets[rowType].Tables[sheetIndex].DefaultView;
                }
            }
        }

        private void SheetSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox comboBox = sender as ComboBox;
            if (comboBox?.SelectedIndex >= 0 && comboBox.Tag is string rowType)
            {
                ShowSelectedSheet(rowType, comboBox.SelectedIndex);
            }
        }

        private void CreateExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                try
                {
                    string fileName = $"{rowType}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                    string filePath = Path.Combine(TempFolder, fileName);

                    string resultPath = ExcelFilePicker.CreateExcelFromSelectedFeatures(filePath);
                    if (!string.IsNullOrEmpty(resultPath))
                    {
                        // نمایش مسیر فایل در TextBox
                        TextBox txtPath = this.FindName($"Txt{rowType}Path") as TextBox;
                        if (txtPath != null)
                        {
                            txtPath.Text = resultPath;
                            txtPath.Visibility = Visibility.Visible;
                        }

                        // نمایش پنل عملیات
                        StackPanel actionsPanel = this.FindName($"{rowType}Actions") as StackPanel;
                        if (actionsPanel != null)
                        {
                            actionsPanel.Visibility = Visibility.Visible;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطا در ایجاد فایل: {ex.Message}", "خطا");
                }
            }
        }

        private void OpenExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox txtPath = this.FindName($"Txt{rowType}Path") as TextBox;
                if (txtPath != null && !string.IsNullOrEmpty(txtPath.Text))
                {
                    try
                    {
                        ExcelFilePicker.OpenExcelFile(txtPath.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در باز کردن فایل: {ex.Message}", "خطا");
                    }
                }
            }
        }

        private void CopyPath_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox txtPath = this.FindName($"Txt{rowType}Path") as TextBox;
                if (txtPath != null && !string.IsNullOrEmpty(txtPath.Text))
                {
                    try
                    {
                        Clipboard.SetText(txtPath.Text);
                        MessageBox.Show("آدرس فایل در کلیپ‌برد کپی شد.", "موفقیت");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"خطا در کپی کردن آدرس: {ex.Message}", "خطا");
                    }
                }
            }
        }

        private void DeleteExcel_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string rowType)
            {
                TextBox txtPath = this.FindName($"Txt{rowType}Path") as TextBox;
                if (txtPath != null && !string.IsNullOrEmpty(txtPath.Text))
                {
                    if (MessageBox.Show("آیا از حذف این فایل مطمئن هستید؟", "تایید حذف",
                        MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            bool result = ExcelFilePicker.DeleteExcelFile(txtPath.Text);
                            if (result)
                            {
                                ResetRow(rowType);
                                MessageBox.Show("فایل با موفقیت حذف شد.", "موفقیت");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"خطا در حذف فایل: {ex.Message}", "خطا");
                        }
                    }
                }
            }
        }

        private void ResetRow(string rowType)
        {
            TextBox txtPath = this.FindName($"Txt{rowType}Path") as TextBox;
            DataGrid dataGrid = this.FindName($"Dg{rowType}Content") as DataGrid;
            ComboBox comboBox = this.FindName($"Cmb{rowType}Sheets") as ComboBox;
            StackPanel actionsPanel = this.FindName($"{rowType}Actions") as StackPanel;

            if (txtPath != null && dataGrid != null && comboBox != null)
            {
                txtPath.Text = string.Empty;
                txtPath.Visibility = Visibility.Collapsed;

                dataGrid.ItemsSource = null;
                dataGrid.Visibility = Visibility.Collapsed;

                comboBox.ItemsSource = null;
                comboBox.Visibility = Visibility.Collapsed;

                if (actionsPanel != null)
                {
                    actionsPanel.Visibility = Visibility.Collapsed;
                }

                // پاک کردن داده‌های ذخیره شده
                if (_sheetDataSets.ContainsKey(rowType))
                    _sheetDataSets.Remove(rowType);

                if (_sheetNames.ContainsKey(rowType))
                    _sheetNames.Remove(rowType);
            }
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("آیا از خروج مطمئن هستید؟", "تایید خروج",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnFontDecrease_Click(object sender, RoutedEventArgs e)
        {
            ChangeFontSize(-1);
        }

        private void BtnFontReset_Click(object sender, RoutedEventArgs e)
        {
            ResetFontSize();
        }

        private void BtnFontIncrease_Click(object sender, RoutedEventArgs e)
        {
            ChangeFontSize(1);
        }

        private void ChangeFontSize(double delta)
        {
            _currentFontSize += delta;
            _currentFontSize = Math.Max(8, Math.Min(24, _currentFontSize));
            UpdateFontSizes();
        }

        private void ResetFontSize()
        {
            _currentFontSize = 12;
            UpdateFontSizes();
        }

        private void UpdateFontSizes()
        {
            foreach (object control in MainPanel.Children)
            {
                if (control is Border border && border.Child is StackPanel panel)
                {
                    UpdatePanelFontSize(panel);
                }
            }
        }

        private void UpdatePanelFontSize(StackPanel panel)
        {
            foreach (object child in panel.Children)
            {
                if (child is Button button)
                {
                    button.FontSize = _currentFontSize;
                }
                else if (child is StackPanel subPanel)
                {
                    UpdatePanelFontSize(subPanel);
                }
                else if (child is TextBox textBox)
                {
                    textBox.FontSize = _currentFontSize;
                }
                else if (child is DataGrid dataGrid)
                {
                    dataGrid.FontSize = _currentFontSize;
                }
                else if (child is ComboBox comboBox)
                {
                    comboBox.FontSize = _currentFontSize;
                }
            }
        }
    }

    public partial class ChartsWindow : Window
    {
        public ChartsWindow(HydraulicResults results)
        {
            InitializeComponent();
            // Use results to populate charts
        }
    }
}