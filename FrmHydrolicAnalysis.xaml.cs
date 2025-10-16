using ArcGIS.Desktop.Framework;
using ArcGIS.Desktop.Framework.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using MessageBox = ArcGIS.Desktop.Framework.Dialogs.MessageBox;
using ClosedXML.Excel;

namespace Extention30
{
    public partial class FrmHydrolicAnalysis : ProWindow
    {
        private const string TempFolder = @"D:\KurdistanGas\Extention30\Temperory";
        private const int HydraulicFontSize = 12;
        private double _currentFontSize = HydraulicFontSize;

        public FrmHydrolicAnalysis(double currentFontSize)
        {
            _currentFontSize = currentFontSize;
        }

        private HydraulicResults _currentResults;

        // ذخیره اطلاعات شیت‌ها برای هر ردیف
        private readonly Dictionary<string, DataSet> _sheetDataSets = new Dictionary<string, DataSet>();
        private readonly Dictionary<string, List<string>> _sheetNames = new Dictionary<string, List<string>>();

        public FrmHydrolicAnalysis()
        {
            // ایجاد پوشه موقت
            if (!Directory.Exists(TempFolder))
                Directory.CreateDirectory(TempFolder);

            InitializeComponent();

            // استفاده از رویداد Closed
            this.Closed += FrmHydrolicAnalysis_Closed;
        }

        private void FrmHydrolicAnalysis_Closed(object sender, EventArgs e)
        {
            // نمایش پنجره اصلی هنگام بستن این پنجره
            ArcGIS.Desktop.Framework.Contracts.DockPane mainWindow = FrameworkApplication.DockPaneManager.Find("Extention30_FrmMain");
            mainWindow?.Activate();
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string matrixFolder = @"D:\KurdistanGas\Extention30\Data";
                List<string> matrixFiles = Directory.GetFiles(matrixFolder, "NetMatrix_*.json")
                    .OrderByDescending(f => File.GetCreationTime(f))
                    .ToList();

                if (matrixFiles.Count == 0)
                {
                    MessageBox.Show("فایل ماتریس شبکه یافت نشد");
                    return;
                }

                string latestMatrixFile = matrixFiles.First();
                NetworkMatrix networkMatrix = NetworkMatrix.LoadFromFile(latestMatrixFile);

                // انجام محاسبات هیدرولیکی
                _currentResults = HydraulicCalculator.PerformCalculations(networkMatrix);


                // نمایش نتایج
                DisplayResults(_currentResults);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در محاسبات هیدرولیکی: {ex.Message}");
            }
        }

        private void DisplayResults(HydraulicResults results)
        {
            if (results == null) return;

            // ایجاد جدول برای نمایش نتایج
            DataTable resultTable = new DataTable("نتایج محاسبات");
            resultTable.Columns.Add("پارامتر", typeof(string));
            resultTable.Columns.Add("مقدار", typeof(double));
            resultTable.Columns.Add("واحد", typeof(string));

            // افزودن لاین پک
            resultTable.Rows.Add("لاین پک کل شبکه", results.LinePack, "m³");

            // افزودن فشار گره‌ها
            foreach (KeyValuePair<string, double> node in results.NodePressures)
            {
                resultTable.Rows.Add($"فشار گره {node.Key}", node.Value, "bar");
            }

            // افزودن جریان لوله‌ها
            foreach (KeyValuePair<string, double> pipe in results.PipeFlows)
            {
                resultTable.Rows.Add($"جریان لوله {pipe.Key}", pipe.Value, "m³/h");
            }

            // نمایش در DataGrid
            DgResults.ItemsSource = resultTable.DefaultView;
            DgResults.Visibility = Visibility.Visible;

            // نمایش پنل نتایج
            ResultsPanel.Visibility = Visibility.Visible;
        }

        private void BtnExportResults_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentResults == null)
                {
                    MessageBox.Show("ابتدا محاسبات را انجام دهید");
                    return;
                }

                string fileName = $"HydraulicResults_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                string filePath = Path.Combine(TempFolder, fileName);

                // صادر کردن نتایج به اکسل
                ExcelExporter.ExportToExcel(_currentResults, filePath);

                MessageBox.Show($"نتایج با موفقیت در مسیر زیر ذخیره شد:\n{filePath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ذخیره نتایج: {ex.Message}");
            }
        }

        private HydraulicResults Get_currentResults()
        {
            return _currentResults;
        }

        private void BtnShowCharts_Click(object sender, RoutedEventArgs e)
        {
            if (_currentResults == null)
            {
                MessageBox.Show("ابتدا محاسبات را انجام دهید");
                return;
            }

            // استفاده از ChartWindowManager برای نمایش یا فعال‌سازی پنجره نمودارها
            ChartWindowManager.ShowChartWindow(_currentResults);
        }

        // بقیه متدها بدون تغییر باقی می‌مانند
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
            /* unchanged */
        }

        private void ShowSelectedSheet(string rowType, int sheetIndex)
        {
            /* unchanged */
        }

        private void SheetSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /* unchanged */
        }

        private void CreateExcel_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void OpenExcel_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void CopyPath_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void PastePath_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void BtnOpenGraphs_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void BtnExportGraphs_Click(object sender, RoutedEventArgs e)
        {
            /* unchanged */
        }

        private void CbNodes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /* unchanged */
        }

        private void CbPipes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /* unchanged */
        }

        private void DgResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            /* unchanged */
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnFontDecrease_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement font decrease logic
        }

        private void BtnFontReset_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement font reset logic
        }

        private void BtnFontIncrease_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement font increase logic
        }

        private void DeleteExcel_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Implement Excel delete logic
        }

        private void BtnCloseWindow_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("آیا از خروج مطمئن هستید؟", "تایید خروج",
               MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
    }

    public static class ExcelExporter
    {
        public static void ExportToExcel(HydraulicResults results, string filePath)
        {
            using (XLWorkbook workbook = new ClosedXML.Excel.XLWorkbook())
            {
                IXLWorksheet worksheet = workbook.Worksheets.Add("Hydraulic Results");
                worksheet.Cell(1, 1).Value = "پارامتر";
                worksheet.Cell(1, 2).Value = "مقدار";
                worksheet.Cell(1, 3).Value = "واحد";

                int row = 2;
                worksheet.Cell(row, 1).Value = "لاین پک کل شبکه";
                worksheet.Cell(row, 2).Value = results.LinePack;
                worksheet.Cell(row, 3).Value = "m³";
                row++;

                foreach (KeyValuePair<string, double> node in results.NodePressures)
                {
                    worksheet.Cell(row, 1).Value = $"فشار گره {node.Key}";
                    worksheet.Cell(row, 2).Value = node.Value;
                    worksheet.Cell(row, 3).Value = "bar";
                    row++;
                }

                foreach (KeyValuePair<string, double> pipe in results.PipeFlows)
                {
                    worksheet.Cell(row, 1).Value = $"جریان لوله {pipe.Key}";
                    worksheet.Cell(row, 2).Value = pipe.Value;
                    worksheet.Cell(row, 3).Value = "m³/h";
                    row++;
                }

                workbook.SaveAs(filePath);
            }
        }
    }
}