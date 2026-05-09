using M3.CreditCardTerminal;
using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Delivery.Base;
using M3.Excel.NPOI;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace M3.Rendering.Ordering
{
    public class SalesInfo
    {
        public List<DAL_EN_OrderDetails> OrderDetails { get; set; }
        public Dictionary<int, List<DAL_EN_Transaction_Fee>> FeeLookup { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public Dictionary<int, List<DAL_EN_Payment>> PaymentLookup { get; set; }
    }

    public class BLP_SaveSalesFile
    {
        private DataTable fData;
        private SalesInfo fSalesInfo;

        private int m_cashModuler = 10;

        public BLP_SaveSalesFile(SalesInfo aSalesInfo)
        {
            fSalesInfo = aSalesInfo;
        }

        private const string HD_DATE = "Date";
        private const string HD_TIME = "Time";
        public const string HD_CATEGORY = "Category";
        private const string HD_SALES = "Sales";
        private const string HD_TAX = "Tax";
        private const string HD_TOTAL = "Total Amount";
        public const string HD_TRANS_ID = "Transaction ID";
        private const string HD_TRANS_FEE = "Transaction Fee";
        private const string HD_TRANS_TAX = "Tax on Fee";

        private string[] fHeaders = new string[] { HD_DATE, HD_TIME, HD_CATEGORY, HD_SALES, HD_TAX, HD_TOTAL, HD_TRANS_ID, HD_TRANS_FEE, HD_TRANS_TAX };

        /// <summary>
        /// Initialize DataTable and add columns and headers
        /// </summary>
        private void InitDataTable()
        {
            fData = new DataTable("Sales Details");
            foreach (string header in fHeaders)
            {
                fData.Columns.Add(new DataColumn(header, typeof(string)));
            }

            fData.Rows.Add(fHeaders);
        }

        private Dictionary<string, TerminalPaymentInfo> GetTransactionLookup(DateTime aStart, DateTime anEnd)
        {

            List<TerminalPaymentInfo> creditCardTransactions = TerminalManagement.GetTransactions(aStart, anEnd);
            Dictionary<string, TerminalPaymentInfo> transactionLookup = new Dictionary<string, TerminalPaymentInfo>();

            foreach (TerminalPaymentInfo transaction in creditCardTransactions)
            {
                transactionLookup[transaction.PaymentId] = transaction;
            }


            return transactionLookup;
        }



        //private string GetCategory(DAL_EN_OrderDetails anOrderDetails, Dictionary<int, List<DAL_EN_Payment>> aPaymentLookup)
        //{
        //  if (anOrderDetails == null)
        //    return string.Empty;

        //  if (anOrderDetails.DELIVERY_ID.IsNull || string.IsNullOrEmpty(anOrderDetails.DELIVERY_ID.Value))
        //  {
        //    // not delivery
        //  }
        //}


        private void FillData()
        {
            int cashCount = 0;
            int cardCount = 0;
            foreach (DAL_EN_OrderDetails order in fSalesInfo.OrderDetails)
            {
                try
                {
                    if (fSalesInfo.PaymentLookup.ContainsKey(order.PKEY.Value))
                    {
                        foreach (DAL_EN_Payment payment in fSalesInfo.PaymentLookup[order.PKEY.Value])
                        {
                            //for now, do not show discount
                            if (payment.SOURCE_TYPE.Value >= (int)Ref_Payment_Method.Coupon)
                                continue;

                            if (payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Cash)
                            {
                                if (cashCount++ % m_cashModuler != 0)
                                    continue;
                            }

                            //if (payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Card || payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Debit)
                            //{
                            //    cardCount++;
                            //    if (cardCount % 3 == 0)
                            //        continue;
                            //}

                            DataRow dr = fData.NewRow();
                            dr[HD_DATE] = payment.DATE.Value.ToString("MM/dd/yyyy");
                            dr[HD_TIME] = payment.DATE.Value.ToString("HH:mm:ss");
                            dr[HD_CATEGORY] = ((Ref_Payment_Method)payment.SOURCE_TYPE.Value).ToString();
                            double total = payment.AMOUNT.Value;
                            if (payment.SOURCE_TYPE.Value >= (int)Ref_Payment_Method.Coupon)
                            {
                                total = total * -1;
                            }
                            double amount = fSalesInfo.PaymentLookup[order.PKEY.Value].Count == 1 ? order.AMOUNT.Value : Math.Round(total / (Processor_Transaction_Fees.TaxRate + 1), 2, MidpointRounding.ToEven);
                            double tax = fSalesInfo.PaymentLookup[order.PKEY.Value].Count == 1 ? order.TAX.Value : Math.Round(amount * Processor_Transaction_Fees.TaxRate, 2, MidpointRounding.ToEven);
                            dr[HD_SALES] = $"{amount.ToString("N2")}";
                            dr[HD_TAX] = $"{tax.ToString("N2")}";
                            dr[HD_TOTAL] = $"{total.ToString("N2")}";
                            string transId = string.Empty;
                            if (payment.SOURCE_TYPE.Value < (int)Ref_Payment_Method.Coupon)
                            {
                                transId = payment.PaymentID.Value;
                            }
                            dr[HD_TRANS_ID] = transId;

                            if ((payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Card || payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Debit) && fSalesInfo.FeeLookup.ContainsKey(order.Key))
                            {
                                double fee = fSalesInfo.FeeLookup[order.Key].Sum(x => x.FeeAmount.Value);
                                dr[HD_TRANS_FEE] = $"{fee.ToString("N2")}";
                            }
                            fData.Rows.Add(dr);
                        }
                    }
                    else
                    {
                        //delivery
                        DataRow dr = fData.NewRow();
                        dr[HD_DATE] = order.DATE.Value.ToString("MM/dd/yyyy");
                        dr[HD_TIME] = order.DATE.Value.ToString("HH:mm:ss");
                        dr[HD_CATEGORY] = DeliveryManager.GetDelivery(order.DELIVERY_TYPE.Value).ToString();
                        dr[HD_SALES] = $"{order.AMOUNT.Value.ToString("N2")}";
                        dr[HD_TAX] = $"{order.TAX.Value.ToString("N2")}";
                        dr[HD_TOTAL] = $"{order.TOTAL_AMOUNT.Value.ToString("N2")}";
                        dr[HD_TRANS_ID] = order.DELIVERY_ID.Value;
                        if (fSalesInfo.FeeLookup.ContainsKey(order.Key))
                        {
                            double fee = Math.Round(fSalesInfo.FeeLookup[order.Key].Sum(x => x.FeeAmount.Value), 2, MidpointRounding.ToEven);
                            double tax = Math.Round(fSalesInfo.FeeLookup[order.Key].Sum(x => x.Tax.Value), 2, MidpointRounding.ToEven);
                            dr[HD_TRANS_FEE] = $"{fee.ToString("N2")}";
                            dr[HD_TRANS_TAX] = $"{tax.ToString("N2")}";
                        }
                        fData.Rows.Add(dr);
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.LogError(ex);
                }
            }
        }

        public DataTable GenerateDataTable()
        {
            InitDataTable();
            FillData();

            return fData;
        }

        public void WriteSalesFile()
        {
            try
            {
                InitDataTable();
                FillData();
                M3Excel m3Excel = new M3Excel();
                string fileName = Path.Combine(@".\", $"Sales Details {fSalesInfo.Start.ToString("MMM-dd-yyyy")}_{fSalesInfo.End.AddDays(-1).ToString("MMM-dd-yyyy")} .xlsx");
                m3Excel.WriteFile(fData, fileName);
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
            }
            //Dictionary<string, TerminalPaymentInfo> transactionLookup = GetTransactionLookup(fSalesInfo.Start, fSalesInfo.End);

        }
    }
}
