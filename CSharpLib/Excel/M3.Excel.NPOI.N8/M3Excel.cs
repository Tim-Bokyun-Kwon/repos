
using M3.Dal.App.ErrorLog;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Data;
using System.IO;

namespace M3.Excel.NPOI
{
  public class M3Excel
  {

    private void CreateCell(IRow aRow, DataTable aTable)
    {
      if (aTable == null)
        return;

      foreach (DataColumn column in aTable.Columns)
      {
        ICell cell = aRow.CreateCell(column.Ordinal);
      }
    }

    private IWorkbook GenerateWorkbook(DataTable aTable)
    {
      XSSFWorkbook workbook = new XSSFWorkbook();

      if (aTable != null)
      {
        ISheet sheet = workbook.CreateSheet(aTable.TableName);

        for (int rowIdx = 0; rowIdx < aTable.Rows.Count; rowIdx++)
        {
          try
          {
            IRow row = sheet.CreateRow(rowIdx);
            DataRow dataRow = aTable.Rows[rowIdx];
            CreateCell(row, aTable);
            for (int colIdx = 0; colIdx < aTable.Columns.Count; colIdx++)
            {
              ICell cell = row.GetCell(colIdx);
              cell.SetCellValue(dataRow[colIdx].ToString());
            }
          }
          catch (Exception ex)
          {
            ErrorLog.LogError(ex);
          }
        }
      }

      return workbook;
    }

    public void WriteFile(DataTable aTable, string aFileName)
    {
      IWorkbook workbook = GenerateWorkbook(aTable);
      using (FileStream fs = new FileStream(aFileName, FileMode.Create, FileAccess.Write))
      {
        //byte[] sourceBytes = ms.ToArray();
        //fs.Read(sourceBytes, 0, sourceBytes.Length);
        workbook.Write(fs);
        //fs.Flush();
      }
    }

    public MemoryStream CreateStream(DataTable aTable)
    {
      IWorkbook workbook = GenerateWorkbook(aTable);

      using (MemoryStream ms = new MemoryStream())
      {
        workbook.Write(ms);

        return ms;
      }
    }
  }
}
