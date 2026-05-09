using M3.Dal.App;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using System;
using System.Collections.Generic;
using System.Threading;

namespace M3.Rendering.Ordering
{
    public class BLP_SalesSummary
    {
        public const string OPTION_DAILY = "Daily";
        public const string OPTION_MONTHLY = "Monthly";
        public const string OPTION_QUATERLY = "Quaterly";

        private DateTime m_targetDate = DateTime.Today;
        private string m_subCode;
        private string m_dateOptions;
        private double m_moduler;
        private int m_code;
        private bool m_inExC;


        public BLP_SalesSummary(DateTime fTargetDate, string subCode, string fDateOptions, double moduler, int fCode, bool inExC)
        {
            m_targetDate = new DateTime(fTargetDate.Ticks);
            m_subCode = subCode;
            m_dateOptions = fDateOptions;
            m_moduler = moduler;
            m_code = fCode;
            m_inExC = inExC;
        }

        private void FindMinMax(List<DAL_EN_OrderDetails> Entities, out int Min, out int Max)
        {
            Min = int.MaxValue;
            Max = DalConst.KEY_UNDEFINED;
            foreach (DalEntity en in Entities)
            {
                if (en.Key < Min)
                {
                    Min = en.Key;
                }
                if (en.Key > Max)
                {
                    Max = en.Key;
                }
            }
        }

        private List<DalEntity> GetOrderDetails(DalEntity anEntity, DateTime aTargetDate)
        {
            //DAL_EN_OrderDetails orderDetailsEn = new DAL_EN_OrderDetails();
            List<FilterOption> filter = GetDateFilter(anEntity, aTargetDate);

            FilterOption statusPaid = new FilterOption();
            statusPaid.Field = anEntity.Fields["STATUS"];
            statusPaid.Field.ValueAsString = ((int)Ref_Order_Status.FinishPayment).ToString();
            statusPaid.OPBefore = FieldOperator.And;
            statusPaid.Operator = FieldOperator.Equal;
            filter.Add(statusPaid);

            Dictionary<string, double> deliveryFeeLookup = new Dictionary<string, double>();
            foreach (string deliveryName in DeliveryManager.GetAllKeys())
            {
                deliveryFeeLookup[deliveryName] = 0;
            }

            using (DalHarness harness = new DalHarness())
            {
                SortOption sort = new SortOption() { Field = anEntity.Fields[anEntity.KeyFieldName], Order = SourtOrder.Asc };
                List<DAL_EN_Order_Item> allItems = new List<DAL_EN_Order_Item>();
                List<DalEntity> orderedDetails = harness.ReadEntities(anEntity, filter, sort);

                return orderedDetails;
            }
        }


        private List<FilterOption> GetDateFilter(DalEntity anEntity, DateTime aTargetDate)
        {
            List<FilterOption> filter = new List<FilterOption>();
            FilterOption dateLow = new FilterOption();
            dateLow.Field = anEntity.Fields["DATE"].Clone();
            dateLow.Field.ValueAsString = m_targetDate.ToString();
            dateLow.OPBefore = FieldOperator.And;
            dateLow.Operator = FieldOperator.GraterThanEqual;
            filter.Add(dateLow);

            FilterOption dateHigh = new FilterOption();
            dateHigh.Field = anEntity.Fields["DATE"].Clone();
            dateHigh.Field.ValueAsString = aTargetDate.ToString();
            dateHigh.OPBefore = FieldOperator.And;
            dateHigh.Operator = FieldOperator.LessThan;
            filter.Add(dateHigh);

            return filter;
        }

        private List<DalEntity> GetDatedEntity(DalEntity anEntity, DateTime aTargetDate)
        {
            using (DalHarness harness = new DalHarness())
            {
                List<FilterOption> filter = GetDateFilter(anEntity, aTargetDate);

                return harness.ReadEntities(anEntity, filter);
            }
        }

        private Dictionary<int, List<DAL_EN_Tips>> GetTipsLookup(List<DalEntity> aTips)
        {
            Dictionary<int, List<DAL_EN_Tips>> tipsLookup = new Dictionary<int, List<DAL_EN_Tips>>();
            foreach (DalEntity en in aTips)
            {
                DAL_EN_Tips tip = en as DAL_EN_Tips;
                if (!tipsLookup.ContainsKey(tip.ID_ORDER.Value))
                {
                    tipsLookup[tip.ID_ORDER.Value] = new List<DAL_EN_Tips>();
                }
                tipsLookup[tip.ID_ORDER.Value].Add(tip);
            }

            return tipsLookup;
        }

        private Dictionary<int, List<DAL_EN_Payment>> GetPaymentsLookup(List<DalEntity> aPaymentss)
        {
            Dictionary<int, List<DAL_EN_Payment>> paymtntsLookup = new Dictionary<int, List<DAL_EN_Payment>>();
            foreach (DalEntity en in aPaymentss)
            {
                DAL_EN_Payment payment = en as DAL_EN_Payment;
                if (!paymtntsLookup.ContainsKey(payment.ID_ORDER.Value))
                {
                    paymtntsLookup[payment.ID_ORDER.Value] = new List<DAL_EN_Payment>();
                }
                paymtntsLookup[payment.ID_ORDER.Value].Add(payment);
            }

            return paymtntsLookup;
        }


        private Dictionary<int, List<DAL_EN_Transaction_Fee>> GetTransactionsLookup(List<DalEntity> aTransactions)
        {
            Dictionary<int, List<DAL_EN_Transaction_Fee>> transactionsLookup = new Dictionary<int, List<DAL_EN_Transaction_Fee>>();
            foreach (DalEntity en in aTransactions)
            {
                DAL_EN_Transaction_Fee transaction = en as DAL_EN_Transaction_Fee;
                if (!transactionsLookup.ContainsKey(transaction.ID_OrderDetails.Value))
                {
                    transactionsLookup[transaction.ID_OrderDetails.Value] = new List<DAL_EN_Transaction_Fee>();
                }
                transactionsLookup[transaction.ID_OrderDetails.Value].Add(transaction);
            }

            return transactionsLookup;
        }

        private Dictionary<int, List<DAL_EN_Order_Item>> GetOrderItemssLookup(List<DalEntity> OrderItems)
        {
            Dictionary<int, List<DAL_EN_Order_Item>> orderItemsLookup = new Dictionary<int, List<DAL_EN_Order_Item>>();
            foreach (DalEntity en in OrderItems)
            {
                DAL_EN_Order_Item orderItem = en as DAL_EN_Order_Item;
                if (!orderItemsLookup.ContainsKey(orderItem.ID_ORDER.Value))
                {
                    orderItemsLookup[orderItem.ID_ORDER.Value] = new List<DAL_EN_Order_Item>();
                }
                orderItemsLookup[orderItem.ID_ORDER.Value].Add(orderItem);
            }

            return orderItemsLookup;
        }

        private List<DalEntity> GetOrderItems(int aMinKey, int aMaxKey)
        {
            DAL_EN_Order_Item oItem = new DAL_EN_Order_Item();
            List<FilterOption> filter = new List<FilterOption>();
            FilterOption dateLow = new FilterOption();
            dateLow.Field = oItem.ID_ORDER.Clone();
            dateLow.Field.ValueAsString = aMinKey.ToString();
            dateLow.OPBefore = FieldOperator.And;
            dateLow.Operator = FieldOperator.GraterThanEqual;
            filter.Add(dateLow);

            FilterOption dateHigh = new FilterOption();
            dateHigh.Field = oItem.ID_ORDER.Clone();
            dateHigh.Field.ValueAsString = aMaxKey.ToString();
            dateHigh.OPBefore = FieldOperator.And;
            dateHigh.Operator = FieldOperator.LessThanEqual;
            filter.Add(dateHigh);

            using (DalHarness harness = new DalHarness())
            {
                return harness.ReadEntities(oItem, filter);
            }
        }

        public SalesSummaryInfo GenerateSalesSummary()
        {
            SalesSummaryInfo result = new SalesSummaryInfo();

            List<DAL_EN_OrderDetails> orderedDetails = null;
            List<DalEntity> Tips = null;
            List<DalEntity> payments = null;
            List<DalEntity> transactions = null;
            SalesControl control = new SalesControl(m_subCode);
            DateTime targetDate = GetEndDate(m_dateOptions, m_targetDate);

            var taskOrderDetails = new Thread(() =>
            {
                orderedDetails = GetOrderDetails(new DAL_EN_OrderDetails(), targetDate).ConvertAll(x => x as DAL_EN_OrderDetails);
            });
            taskOrderDetails.Start();
            var taskTips = new Thread(() =>
            {
                Tips = GetDatedEntity(new DAL_EN_Tips(), targetDate);
            });
            taskTips.Start();

            var taskPayments = new Thread(() =>
            {
                payments = GetDatedEntity(new DAL_EN_Payment(), targetDate);
            });
            taskPayments.Start();
            var taskTransactions = new Thread(() =>
            {
                transactions = GetDatedEntity(new DAL_EN_Transaction_Fee(), targetDate);
            });
            taskTransactions.Start();

            result.OrdersForSaveFile = new List<DAL_EN_OrderDetails>();
            result.DeliverySalesLookup = new Dictionary<string, double>();
            result.DeliveryFeeLookup = new Dictionary<string, double>();
            foreach (string deliveryName in DeliveryManager.GetAllKeys())
            {
                result.DeliveryFeeLookup[deliveryName] = 0;
                result.DeliverySalesLookup[deliveryName] = 0;
            }

            result.AllItems = new List<DAL_EN_Order_Item>();

            taskTips.Join();
            Dictionary<int, List<DAL_EN_Tips>> tipsLookup = GetTipsLookup(Tips);

            taskPayments.Join();
            result.PaymentsLookup = GetPaymentsLookup(payments);

            taskTransactions.Join();
            result.TransactionsLookup = GetTransactionsLookup(transactions);

            int min, max;
            taskOrderDetails.Join();
            FindMinMax(orderedDetails, out min, out max);
            List<DalEntity> orderItems = GetOrderItems(min, max);
            Dictionary<int, List<DAL_EN_Order_Item>> orderItemsLookup = GetOrderItemssLookup(orderItems);

            DateTime tipTime = new DateTime(m_targetDate.Year, m_targetDate.Month, m_targetDate.Day, 15, 0, 0);
            int idx = 1;
            m_moduler = m_code != 0 ? m_code / 10.0 : 0;
            bool half = false;
            foreach (DAL_EN_OrderDetails od in orderedDetails)
            {
                if (result.PaymentsLookup.ContainsKey(od.PKEY.Value))
                {
                    DAL_EN_Payment cashP = result.PaymentsLookup[od.PKEY.Value].Find(x => x.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Cash);
                    if (m_inExC && cashP != null)
                        continue;
                }

                if (m_moduler != 0 && od.ID_ORDER_TYPE.Value != (int)Ref_Order_Type.Delievery && ++idx % m_moduler == 0)
                    continue;

                //if (moduler != 0 && ++idx % moduler < 1)
                //{
                //  idx = 1;
                //  if (!half)
                //  {
                //    moduler++;
                //  }
                //  else
                //  {
                //    moduler--;
                //  }
                //  half = !half;
                //  continue;
                //}

                if (!control.CanProceed(od))
                {
                    continue;
                }

                result.SalesTotal += od.AMOUNT.Value;
                //HSTTotal += od.TAX.Value;

                result.OrdersForSaveFile.Add(od);

                //other types of payments  can be store credit, discount, coupon et.
                //these payments should be excluded from sales total
                if (result.PaymentsLookup.ContainsKey(od.PKEY.Value))
                {
                    List<DAL_EN_Payment> otherTypeOfpayments = result.PaymentsLookup[od.PKEY.Value].FindAll(payment => payment.SOURCE_TYPE.Value > (int)Ref_Payment_Method.Cash);
                    double otherTotal = 0;
                    foreach (DAL_EN_Payment p in otherTypeOfpayments)
                    {
                        otherTotal += Math.Round(p.AMOUNT.Value / (1 + Processor_Transaction_Fees.TaxRate), 2, MidpointRounding.ToEven);
                    }

                    result.SalesTotal -= otherTotal > od.AMOUNT.Value ? od.AMOUNT.Value : otherTotal;

                    List<DAL_EN_Payment> cashPayments = result.PaymentsLookup[od.PKEY.Value].FindAll(payment => payment.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Cash);
                    foreach (DAL_EN_Payment cashp in cashPayments)
                    {
                        result.CashTotal += Math.Round(cashp.AMOUNT.Value / (1 + Processor_Transaction_Fees.TaxRate), 2, MidpointRounding.ToEven);
                        List<DAL_EN_Payment> discounts = result.PaymentsLookup[od.PKEY.Value].FindAll(x => x.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Discount);
                        foreach (DAL_EN_Payment discount in discounts)
                        {
                            double discountAmount = Math.Round(discount.AMOUNT.Value / (1 + Processor_Transaction_Fees.TaxRate), 2, MidpointRounding.ToEven);
                            result.CashTotal -= discountAmount;
                        }
                    }
                }

                //tips
                if (od.ID_TIP.Value > 0 && tipsLookup.ContainsKey(od.PKEY.Value))
                {
                    List<DAL_EN_Tips> tips = tipsLookup[od.PKEY.Value];

                    foreach (DAL_EN_Tips tip in tips)
                    {
                        if (od.DATE.Value.CompareTo(tipTime) > 0)
                        {
                            result.TipA += tip.AMOUNT.Value;
                        }
                        else
                        {
                            result.TipB += tip.AMOUNT.Value;
                        }
                    }
                }

                //subtracting discount
                if (result.PaymentsLookup.ContainsKey(od.PKEY.Value))
                {
                    List<DAL_EN_Payment> discounts = result.PaymentsLookup[od.PKEY.Value].FindAll(x => x.SOURCE_TYPE.Value == (int)Ref_Payment_Method.Discount);
                    foreach (DAL_EN_Payment discount in discounts)
                    {
                        double discountAmount = Math.Round(discount.AMOUNT.Value / (1 + Processor_Transaction_Fees.TaxRate), 2, MidpointRounding.ToEven);
                        result.SalesTotal -= discountAmount;
                    }
                }
                //store credit
                //mileage

                //transaction fee
                if (result.TransactionsLookup.ContainsKey(od.PKEY.Value))
                {
                    if (od.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
                    {
                        List<DAL_EN_Transaction_Fee> fees = result.TransactionsLookup[od.Key];
                        foreach (DAL_EN_Transaction_Fee fee in fees)
                        {
                            DeliveryBase delType = DeliveryManager.GetDelivery(od.DELIVERY_TYPE.Value);
                            if (result.DeliveryFeeLookup.ContainsKey(delType.ToString()))
                            {
                                result.DeliveryFeeLookup[delType.ToString()] += fee.FeeAmount.Value;
                                result.DeliverySalesLookup[delType.ToString()] += od.AMOUNT.Value;
                            }
                        }
                    }
                    else
                    {
                        List<DAL_EN_Transaction_Fee> fees = result.TransactionsLookup[od.Key];
                        foreach (DAL_EN_Transaction_Fee fee in fees)
                        {
                            result.CrediFee += fee.FeeAmount.Value;
                        }
                    }
                }

                if (orderItemsLookup.ContainsKey(od.Key))
                {
                    result.AllItems.AddRange(orderItemsLookup[od.Key]);
                }
            }

            return result;
        }

        public static int GetQuater(int targetMonth)
        {
            int quater = (targetMonth + 2) / 3;
            return quater;
        }

        public static DateTime GetStartDateOfQuater(int quater)
        {
            int month = (quater - 1) * 3 + 1;
            return new DateTime(DateTime.Today.Year, month, 1);
        }

        public static DateTime GetEndDate(string option, DateTime target)
        {
            DateTime endDate = DateTime.Now;
            switch (option)
            {
                case BLP_SalesSummary.OPTION_DAILY:
                    endDate = target.AddDays(1);
                    break;
                case BLP_SalesSummary.OPTION_MONTHLY:
                    endDate = target.AddMonths(1);
                    break;
                default:
                    endDate = target.AddMonths(3);
                    break;
            }

            return endDate;
        }

        public static string GetOptionText(string option, DateTime targetDate)
        {
            string result = string.Empty;
            switch (option)
            {
                case BLP_SalesSummary.OPTION_DAILY:
                    result = targetDate.ToShortDateString();
                    break;
                case BLP_SalesSummary.OPTION_MONTHLY:
                    result = targetDate.ToString("MMM - yyyy");
                    break;
                default:
                    int quater = GetQuater(targetDate.Month);
                    DateTime end = GetEndDate(BLP_SalesSummary.OPTION_QUATERLY, targetDate).AddDays(-1);
                    result = $"Q{quater}({targetDate.ToString("MMM")} ~ {end.ToString("MMM")}, {targetDate.ToString("yyyy")})";
                    break;
            }

            return result;
        }
    }
}
