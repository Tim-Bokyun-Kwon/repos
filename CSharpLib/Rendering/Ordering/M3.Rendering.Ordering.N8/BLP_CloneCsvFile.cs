using M3.Dal.Entity;
using M3.Ordering.OrderDetails;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Rendering.Ordering
{
    public class BLP_CloneCsvFile
    {
        private string m_sourceCsvFile;
        private string m_targetCsvFile;
        private DateTime m_date;
        private string m_option;

        public BLP_CloneCsvFile(string csvFile, DateTime targetDate, string option)
        {
            m_sourceCsvFile = csvFile;
            m_date = targetDate;
            m_option = option;

            string extension = Path.GetExtension(csvFile);
            string fileName = Path.GetFileNameWithoutExtension(csvFile) + "_Copy" + extension;
            string path = Path.GetDirectoryName(csvFile);
            m_targetCsvFile = Path.Combine(path, fileName);
        }

        private HashSet<string> GeneratePayments(DataTable salesData)
        {
            List<string> payments = new List<string>();
            foreach (var row in salesData.Rows)
            {
                //var paymentId = row[""]
            }

            return new HashSet<string>(payments);
        }

        public void Save()
        {
            BLP_SalesSummary bLP_SalesSummary = new BLP_SalesSummary(m_date, "", m_option, 0, 0, false);
            SalesSummaryInfo salesSummaryInfo = bLP_SalesSummary.GenerateSalesSummary();

            SalesInfo info = new SalesInfo()
            {
                OrderDetails = salesSummaryInfo.OrdersForSaveFile,
                PaymentLookup = salesSummaryInfo.PaymentsLookup,
                FeeLookup = salesSummaryInfo.TransactionsLookup,
                Start = m_date,
                End = BLP_SalesSummary.GetEndDate(m_option, m_date)
            };

            BLP_SaveSalesFile blProcess = new BLP_SaveSalesFile(info);
            var table = blProcess.GenerateDataTable();
            HashSet<string> payments = new HashSet<string>();
            foreach (DataRow row in table.Rows)
            {
                if (!string.IsNullOrEmpty(row[BLP_SaveSalesFile.HD_CATEGORY]?.ToString()) && !string.IsNullOrEmpty(row[BLP_SaveSalesFile.HD_TRANS_ID]?.ToString()) && (row[BLP_SaveSalesFile.HD_CATEGORY].ToString() == Ref_Payment_Method.Card.ToString() || (row[BLP_SaveSalesFile.HD_CATEGORY].ToString() == Ref_Payment_Method.Debit.ToString())))
                {
                    payments.Add(row[BLP_SaveSalesFile.HD_TRANS_ID].ToString());
                }
            }

            bool isHeader = true;
            using (StreamWriter writer = new StreamWriter(m_targetCsvFile))
            {
                foreach (string line in File.ReadLines(m_sourceCsvFile))
                {
                    if (isHeader)
                    {
                        writer.WriteLine(line);
                        isHeader = false;
                    }
                    else
                    {
                        string[] values = line.Split(',');
                        if (values.Length > 14 && payments.Contains(values[14]))
                        {
                            writer.WriteLine(line);
                        }
                    }

                }
                writer.Flush();
            }
        }
    }
}
