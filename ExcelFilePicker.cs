using ExcelDataReader;
using OfficeOpenXml; // نیاز به نصب بسته EPPlus از NuGet
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows; // برای MessageBox در WPF

namespace Extention30
{
    public class ExcelFilePicker
    {
        public string FilePath { get; private set; }

        /// <summary>
        /// خواندن فایل اکسل و بازگرداندن مجموعه داده‌ها و نام شیت‌ها
        /// </summary>
        public DataSet ReadExcelFile(string filePath, out List<string> sheetNames)
        {
            sheetNames = new List<string>();
            FilePath = filePath; // ذخیره مسیر فایل

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("مسیر فایل نامعتبر است یا فایل وجود ندارد.", "خطا");
                return null;
            }

            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    // تنظیم کدگذاری برای نسخه‌های قدیمی اکسل
                    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                    using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        // پیکربندی مجموعه داده
                        ExcelDataSetConfiguration dataSetConfig = new ExcelDataSetConfiguration
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration
                            {
                                UseHeaderRow = true // استفاده از سطر اول به عنوان هدر
                            }
                        };

                        // خواندن کل فایل به عنوان مجموعه داده
                        DataSet result = reader.AsDataSet(dataSetConfig);

                        // جمع‌آوری نام شیت‌ها
                        for (int i = 0; i < result.Tables.Count; i++)
                        {
                            sheetNames.Add(result.Tables[i].TableName);
                        }

                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در خواندن فایل اکسل: {ex.Message}", "خطا",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }

        /// <summary>
        /// ایجاد فایل اکسل جدید با ستون‌های مشخص‌شده
        /// </summary>
        public static string CreateNewExcelFile(string filePath, string[] columnHeaders)
        {
            try
            {
                // ایجاد پوشه‌های لازم در مسیر
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // استفاده از EPPlus برای ایجاد فایل اکسل - تنظیم لایسنس
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // برای استفاده غیرتجاری (اصلاح‌شده)
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets.Add("Sheet1");
                    for (int i = 0; i < columnHeaders.Length; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = columnHeaders[i];
                    }
                    package.Save();
                }

                return filePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ایجاد فایل اکسل: {ex.Message}", "خطا");
                return null;
            }
        }

        /// <summary>
        /// ایجاد فایل اکسل از ویژگی‌های انتخاب شده
        /// (پیاده‌سازی موقت - باید با منطق واقعی جایگزین شود)
        /// </summary>
        public static string CreateExcelFromSelectedFeatures(string filePath)
        {
            try
            {
                // ایجاد پوشه‌های لازم در مسیر
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                // ایجاد یک فایل اکسل خالی با EPPlus (به جای WriteAllText که برای متن است)
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // تنظیم لایسنس اینجا هم اگر لازم
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    package.Workbook.Worksheets.Add("Sheet1");
                    package.Save();
                }

                return filePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در ایجاد فایل اکسل: {ex.Message}", "خطا");
                return null;
            }
        }

        /// <summary>
        /// باز کردن فایل اکسل با برنامه پیش‌فرض سیستم
        /// </summary>
        public static void OpenExcelFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("فایل مورد نظر یافت نشد.", "خطا");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در باز کردن فایل: {ex.Message}", "خطا");
            }
        }

        /// <summary>
        /// حذف فایل اکسل
        /// </summary>
        public static bool DeleteExcelFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در حذف فایل: {ex.Message}", "خطا");
                return false;
            }
        }
    }
}