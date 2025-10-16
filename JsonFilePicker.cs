using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows;
using Extention30; // Explicit reference to Classes.cs for all gas network classes

namespace Extention30
{
    public static class JsonFilePicker
    {
        public static DataSet ReadJsonFile(string filePath, out List<string> sheets)
        {
            try
            {
                string json = File.ReadAllText(filePath);
                NetworkMatrix matrix = JsonConvert.DeserializeObject<NetworkMatrix>(json);

                // Create summary table
                DataTable summaryTable = new DataTable("مشخصات شبکه");
                summaryTable.Columns.Add("پارامتر");
                summaryTable.Columns.Add("مقدار");

                summaryTable.Rows.Add("تعداد گره‌ها", matrix.Nodes.Count);
                summaryTable.Rows.Add("تعداد لوله‌ها", matrix.Pipes.Count);
               
                DataSet dataSet = new DataSet();
                dataSet.Tables.Add(summaryTable);

                sheets = new List<string> { summaryTable.TableName };
                return dataSet;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در خواندن فایل JSON:\n{ex.Message}", "خطا");
                sheets = new List<string>();
                return null;
            }
        }

        public static void OpenJsonFile(string filePath)
        {
            try
            {
                System.Diagnostics.Process.Start("notepad.exe", filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در باز کردن فایل JSON:\n{ex.Message}", "خطا");
            }
        }

        public static bool DeleteJsonFile(string filePath)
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
                MessageBox.Show($"خطا در حذف فایل JSON:\n{ex.Message}", "خطا");
                return false;
            }
        }
    }
}