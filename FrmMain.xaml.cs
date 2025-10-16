using ArcGIS.Core.Data;
using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Contracts;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using ArcGIS.Desktop.Mapping;
using ExcelDataReader;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Extention30; // Or replace with the correct namespace where ModG1 is defined

namespace Extention30
{
    public partial class FrmMain : ArcGIS.Desktop.Framework.Controls.ProWindow
    {
        private DataSet _excelDataSet;
        private List<string> _sheetNames = new List<string>();
        private object hydraulicResults;

        public FrmMain(object hydraulicResults)
        {
            this.hydraulicResults = hydraulicResults;
        }

        public FrmMain()
        {
            InitializeComponent();
            StartTextTimer();
        }

        private void StartTextTimer()
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                TexT1.Text = ""; // متن را پاک می‌کند تا تریگر فعال شود
                TexT1.FontSize = 14; // اندازه فونت عادی
                TexT1.Foreground = new SolidColorBrush(Color.FromRgb(51, 51, 51)); // رنگ متن عادی
                TexT1.TextAlignment = TextAlignment.Center; // تراز راست به چپ
            };
            timer.Start();
        }

        private async void BtnB1_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // نمایش اعلان شروع
                ModG1 modG1 = new ModG1(TexT1);
                await modG1.RunAsync();

                // دریافت اطلاعات لایه‌ها
                string layersInfo = await MapLayersReader.GetActiveMapLayersInfoAsync();

                // تنظیمات نمایش با راست‌چین بودن
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    TexT1.Text = layersInfo;
                    TexT1.FlowDirection = FlowDirection.RightToLeft;
                    TexT1.FontFamily = new FontFamily("B Nazanin"); // فونت فارسی
                    TexT1.FontSize = 14;
                    TexT1.Foreground = new SolidColorBrush(Color.FromRgb(0, 0, 255));
                });
            }
            catch (Exception ex)
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    TexT1.Text = $"خطا:\n{ex.Message}";
                    TexT1.Foreground = Brushes.Yellow;
                    TexT1.Background = Brushes.DarkRed;
                });
            }
        }

        private List<FeatureLayer> GetFeatureLayersFromGroup(GroupLayer groupLayer)
        {
            List<FeatureLayer> featureLayers = new List<FeatureLayer>();
            foreach (Layer layer in groupLayer.Layers)
            {
                if (layer is FeatureLayer fl)
                {
                    featureLayers.Add(fl);
                }
                else if (layer is GroupLayer gl)
                {
                    featureLayers.AddRange(GetFeatureLayersFromGroup(gl));
                }
            }
            return featureLayers;
        }

        private void BtnFontIncrease_Click(object sender, RoutedEventArgs e)
        {
            this.FontSize += 1;
        }

        private void BtnFontDecrease_Click(object sender, RoutedEventArgs e)
        {
            if (this.FontSize > 10)
            {
                this.FontSize -= 1;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TexT1.Text))
            {
                Clipboard.SetText(TexT1.Text);
                MessageBox.Show(
                    "متن با موفقیت کپی شد",
                    "پیام سیستم",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TexT1.Text = string.Empty;
        }

        private void BtnB8_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // اگر فایل قبلاً انتخاب شده، آن را نمایش می‌دهیم
                if (!string.IsNullOrEmpty(TexT2.Text) && File.Exists(TexT2.Text))
                {
                    ExcelFilePicker.OpenExcelFile(TexT2.Text);
                    return;
                }

                // ایجاد دیالوگ انتخاب فایل
                OpenFileDialog openFileDialog = new OpenFileDialog
                {
                    Filter = "Excel files (*.xlsx;*.xls)|*.xlsx;*.xls|All files (*.*)|*.*",
                    Title = "انتخاب فایل اکسل"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    string filePath = openFileDialog.FileName;

                    ExcelFilePicker excelPicker = new ExcelFilePicker();
                    List<string> sheets;

                    // اصلاح شده: ارسال filePath به عنوان پارامتر اول
                    _excelDataSet = excelPicker.ReadExcelFile(filePath, out sheets);

                    if (_excelDataSet != null && sheets != null && sheets.Count > 0)
                    {
                        TexT2.Text = filePath; // استفاده از مسیر واقعی فایل
                        TexT2.Visibility = Visibility.Visible;
                        BtnB9.Visibility = Visibility.Visible;
                        BtnB10.Visibility = Visibility.Visible;
                        BtnB8.Content = "نمایش فایل ورودی";

                        // ذخیره نام شیت‌ها
                        _sheetNames = sheets;

                        // تنظیم ComboBox
                        SheetComboBox.ItemsSource = _sheetNames;
                        SheetComboBox.SelectedIndex = 0;
                        SheetComboBox.Visibility = _sheetNames.Count > 1 ? Visibility.Visible : Visibility.Collapsed;

                        // نمایش شیت اول در DataGrid
                        ShowSelectedSheet(0);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در انتخاب فایل: {ex.Message}", "خطا");
            }
        }

        private void ShowSelectedSheet(int sheetIndex)
        {
            if (_excelDataSet != null && sheetIndex >= 0 && sheetIndex < _excelDataSet.Tables.Count)
            {
                ExcelDataGrid.ItemsSource = _excelDataSet.Tables[sheetIndex].DefaultView;
                ExcelDataGrid.Visibility = Visibility.Visible;
            }
            else
            {
                ExcelDataGrid.Visibility = Visibility.Collapsed;
            }
        }

        private void SheetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SheetComboBox.SelectedIndex >= 0)
            {
                ShowSelectedSheet(SheetComboBox.SelectedIndex);
            }
        }

        private void BtnB9_Click(object sender, RoutedEventArgs e)
        {
            TexT2.Text = string.Empty;
            TexT2.Visibility = Visibility.Collapsed;
            BtnB9.Visibility = Visibility.Collapsed;
            BtnB10.Visibility = Visibility.Collapsed;
            BtnB8.Content = "انتخاب فایل ورودی";

            // پنهان کردن DataGrid و ComboBox
            ExcelDataGrid.Visibility = Visibility.Collapsed;
            SheetComboBox.Visibility = Visibility.Collapsed;
            SheetComboBox.ItemsSource = null;

            // پاک کردن داده‌ها
            _excelDataSet = null;
            _sheetNames.Clear();
        }

        private void BtnB10_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(TexT2.Text))
            {
                Clipboard.SetText(TexT2.Text);
            }
        }

        private void BtnB11_Click(object sender, RoutedEventArgs e)
        {
            this.FontSize = 14;
        }

        private void BtnB12_Click(object sender, RoutedEventArgs e)
        {
            // مخفی کردن FrmMain
            this.Hide();

            // نمایش FrmNetInfo
            FrmNetInfo netInfoWindow = new FrmNetInfo();
            netInfoWindow.Closed += (s, args) => this.Show(); // نمایش مجدد FrmMain هنگام بستن
            netInfoWindow.Show();
        }

        private void BtnB2_Click(object sender, RoutedEventArgs e)
        {
            // مخفی کردن FrmMain
            this.Hide();

            // نمایش FrmDemandInfo
            FrmDemandInfo netInfoWindow = new FrmDemandInfo();
            netInfoWindow.Closed += (s, args) => this.Show(); // نمایش مجدد FrmMain هنگام بستن
            netInfoWindow.Show();
        }

        private void BtnB3_Click(object sender, RoutedEventArgs e)
        {
            // مخفی کردن FrmMain
            this.Hide();

            // نمایش FrmDemandInfo
            FrmHydrolicAnalysis netInfoWindow = new FrmHydrolicAnalysis();
            netInfoWindow.Closed += (s, args) => this.Show(); // نمایش مجدد FrmMain هنگام بستن
            netInfoWindow.Show();
        }

        private void BtnB4_Click(object sender, RoutedEventArgs e)
        {
            // مخفی کردن FrmMain
            this.Hide();

            // نمایش FrmDemandInfo
            FrmReliabilityCalculation netInfoWindow = new FrmReliabilityCalculation();
            netInfoWindow.Closed += (s, args) => this.Show(); // نمایش مجدد FrmMain هنگام بستن
            netInfoWindow.Show();
        }

        private void BtnShowCharts_Click(object sender, RoutedEventArgs e)
        {
            // مخفی کردن FrmMain
            this.Hide();

            // نمایش فرم جدید برای نمایش چارت‌ها
            ChartsWindow chartsWindow = new ChartsWindow(hydraulicResults as HydraulicResults); // فرض بر این است که متغیر hydraulicResults دارید
            chartsWindow.Closed += (s, args) => this.Show(); // نمایش مجدد FrmMain هنگام بستن
            chartsWindow.Show();
        }
    }
}