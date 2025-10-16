using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows;

namespace Extention30
{
    public static class CSVFilePicker
    {
        public static DataSet ReadCSVFile(string filePath, out List<string> sheets)
        {
            DataSet dataSet = new DataSet();
            DataTable dataTable = new DataTable(Path.GetFileNameWithoutExtension(filePath));

            try
            {
                using (TextFieldParser parser = new TextFieldParser(filePath))
                {
                    parser.TextFieldType = FieldType.Delimited;
                    parser.SetDelimiters(",");
                    parser.HasFieldsEnclosedInQuotes = true;

                    // Read headers
                    if (!parser.EndOfData)
                    {
                        string[] fields = parser.ReadFields();
                        foreach (string field in fields)
                        {
                            dataTable.Columns.Add(field);
                        }
                    }

                    // Read data rows
                    while (!parser.EndOfData)
                    {
                        string[] row = parser.ReadFields();
                        dataTable.Rows.Add(row);
                    }
                }

                dataSet.Tables.Add(dataTable);
                sheets = new List<string> { dataTable.TableName };
                return dataSet;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در خواندن فایل CSV:\n{ex.Message}", "خطا");
                sheets = new List<string>();
                return null;
            }
        }

        public static void OpenCSVFile(string filePath)
        {
            try
            {
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در باز کردن فایل CSV:\n{ex.Message}", "خطا");
            }
        }

        public static bool DeleteCSVFile(string filePath)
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
                MessageBox.Show($"خطا در حذف فایل CSV:\n{ex.Message}", "خطا");
                return false;
            }
        }
    }
}