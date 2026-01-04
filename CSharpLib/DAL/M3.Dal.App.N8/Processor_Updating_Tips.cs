using M3.CreditCardTerminal;
using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Threading;

namespace M3.Dal.App
{
    public class PaymentTipsInfo
    {
        public DAL_EN_OrderDetails OrderDetails { get; set; }
        public DAL_EN_Payment Payment { get; set; }
        public int CountProcessed = 0;
        public bool IsTipProcessed { get; set; }
        public bool IsTransactionFeeProcessed { get; set; }
    }

    public class Processor_Updating_Tips : IDisposable
    {
        private object fLock;
        private List<PaymentTipsInfo> fPayments;
        private ThreadStart fChildThread;
        private Thread fThread;

        public Processor_Updating_Tips()
        {
            fLock = new object();
            fPayments = new List<PaymentTipsInfo>();
        }

        public void AddPayment(PaymentTipsInfo aPayment)
        {
            if (aPayment == null)
                return;

            lock (fLock)
            {
                fPayments.Add(aPayment);
            }
        }

        private const int SLEEP_TIME = 30 * 1000;
        private const int SLEEP_TIME_FOR_TIPS = 1000;
        private const int MAX_CHECK_UP = 5;

        private DAL_EN_Tips ProcessTip(double aTipAmount, DAL_EN_OrderDetails anOrderDetails, int aPaymentKey)
        {
            DAL_EN_Tips tip = new DAL_EN_Tips();
            tip.ID_ORDER.Value = anOrderDetails.PKEY.Value;

            FilterOption paymentType = new FilterOption() { Field = tip.ID_PAYMENT, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            paymentType.Field.ValueAsString = aPaymentKey.ToString();

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> tips = harness.ReadEntities(tip, new List<FilterOption>() { paymentType });
                if (tips.Count == 0)
                {
                    tip.ID_PAYMENT.Value = (int)Ref_Payment_Method.Card;
                    tip.AMOUNT.Value = aTipAmount;
                    tip.DATE.Value = anOrderDetails.DATE.Value;

                    harness.Insert(tip);
                }
                else
                {
                    tip = tips[0] as DAL_EN_Tips;
                }
            }

            return tip;
        }

        private static bool IsQuit = false;
        private void ProcessTips()
        {
            while (true && !IsQuit)
            {
                lock (fLock)
                {
                    int idx = 0;
                    while (idx < fPayments.Count)
                    {
                        PaymentTipsInfo info = fPayments[idx];
                        if (info.CountProcessed >= MAX_CHECK_UP)
                        {
                            using (DalHarness harness = new DalHarness())
                            {
                                info.OrderDetails.ID_TIP.Value = DalConst.KEY_UNDEFINED;
                                harness.Update(info.OrderDetails);
                            }
                            fPayments.RemoveAt(idx);
                            continue;
                        }
                        else
                        {
                            try
                            {
                                double tips = 0;
                                double transactionFee = 0;
                                using (DalHarness harness = new DalHarness())
                                {
                                    Thread.Sleep(SLEEP_TIME_FOR_TIPS);
                                    TerminalManagement.GetTipAndTransactionFee(info.Payment.PaymentID.Value, out tips, out transactionFee);
                                    if (tips > 0)
                                    {
                                        DAL_EN_Tips tip = ProcessTip(tips, info.OrderDetails, info.Payment.Key);
                                        info.OrderDetails.ID_TIP.Value = tip.PKEY.Value;
                                        harness.Update(info.OrderDetails);
                                        info.IsTipProcessed = true;
                                    }

                                    if (transactionFee > 0)
                                    {
                                        Processor_Transaction_Fees.ProcessDalTransactionFee(info.OrderDetails.PKEY.Value, transactionFee, Ref_Transaction_Type.Card, info.OrderDetails.DATE.Value);
                                        info.IsTransactionFeeProcessed = true;
                                    }

                                    if (info.IsTipProcessed && info.IsTransactionFeeProcessed)
                                    {
                                        fPayments.RemoveAt(idx);
                                    }
                                }
                                info.CountProcessed++;
                            }
                            catch (Exception e)
                            {
                                //M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
                            }
                        }

                        idx++;
                    }
                }

                Thread.Sleep(SLEEP_TIME);
            }
        }

        private void ProcessInitTips()
        {
            DateTime fromTime = DateTime.Today;

            DAL_EN_OrderDetails orderDetailsEn = new DAL_EN_OrderDetails();
            List<FilterOption> filter = new List<FilterOption>();
            FilterOption dateLow = new FilterOption();
            dateLow.Field = orderDetailsEn.DATE.Clone();
            dateLow.Field.ValueAsString = fromTime.ToString();
            dateLow.OPBefore = FieldOperator.And;
            dateLow.Operator = FieldOperator.GraterThanEqual;
            filter.Add(dateLow);

            FilterOption noTip = new FilterOption();
            noTip.Field = orderDetailsEn.ID_TIP;
            noTip.Field.ValueAsString = DalConst.KEY_UNDEFINED.ToString();
            noTip.OPBefore = FieldOperator.And;
            noTip.Operator = FieldOperator.Equal;
            filter.Add(noTip);

            FilterOption statusPaid = new FilterOption();
            statusPaid.Field = orderDetailsEn.STATUS;
            statusPaid.Field.ValueAsString = ((int)Ref_Order_Status.FinishPayment).ToString();
            statusPaid.OPBefore = FieldOperator.And;
            statusPaid.Operator = FieldOperator.Equal;
            filter.Add(statusPaid);
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> orderedDetails = harness.ReadEntities(orderDetailsEn, filter);
                foreach (DalEntity en in orderedDetails)
                {
                    DAL_EN_OrderDetails order = en as DAL_EN_OrderDetails;
                    List<DalEntity> payments = harness.ReadEntities(new DAL_EN_Payment() { ParentKey = order.PKEY.Value });
                    foreach (DalEntity enP in payments)
                    {
                        DAL_EN_Payment payment = enP as DAL_EN_Payment;
                        if (!string.IsNullOrEmpty(payment.PaymentID.Value))
                        {
                            PaymentTipsInfo info = new PaymentTipsInfo()
                            {
                                CountProcessed = 0,
                                OrderDetails = order.Clone() as DAL_EN_OrderDetails,
                                Payment = payment.Clone() as DAL_EN_Payment
                            };
                            AddPayment(info);
                        }
                    }
                }
            }
        }

        public void Start()
        {
            ProcessInitTips();

            fChildThread = new ThreadStart(ProcessTips);
            fThread = new Thread(fChildThread);
            fThread.Start();
        }

        public void Dispose()
        {
            try
            {
                IsQuit = true;
                fThread = null;
            }
            catch (Exception e)
            {
                M3.Dal.App.ErrorLog.ErrorLog.LogError(e);
            }
        }
    }
}
