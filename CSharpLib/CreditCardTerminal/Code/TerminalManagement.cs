using M3.Dal.App.ErrorLog;
using M3.Dal.Harness;
using Square;
using Square.Authentication;
using Square.Exceptions;
using Square.Models;

namespace M3.CreditCardTerminal
{
    public interface IAbortProgress
    {
        bool IsProgressAborted();
        bool ManualFinished();
        void NotifyFinish(string aPaymentID);
        void StatusUpdate(string aStatus);
        void UpdatePaymentWithID(string aPaymentID);
    }

    public enum TerminalMode
    {
        Production = 0,
        Sandbox = 1,
        Custom = 2
    }

    public class TerminalManagement
    {
        private static object TerminalLock;

        private static SquareClient fTerminal;
        private static string fDeviceName;
        private static string fLocationId;
        private static string fAccessToken;
        private static string fCurrency;
        private static string fDeviceId;
        private static GetDeviceCodeResponse fDeviceCode;
        private static List<int> fTipPercentages;
        private static Square.Environment ENVIRONMENT;
        public static TerminalMode MODE;

        private const string SQUARE_PRODUCT_TYPE = "TERMINAL_API";
        public const string SQAURE_STATUS_PENDING = "PENDING";
        private const string SQAURE_STATUS_IN_PROGRESS = "IN_PROGRESS";
        public const string SQUARE_STATUS_COMPLETED = "COMPLETED";
        private const string SQUARE_STATUS_CANCELED = "CANCELED";
        public const string SQUARE_STATUS_REFUNDED = "REFUNDED";
        public const string SQUARE_STATUS_APPROVED = "APPROVED";
        public const string SQUARE_STATUS_FAILED_NETWORK_ERROR = "FAILED NETWORK ERROR";

        private const string RFC3339_FORMAT = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fffffffK";


        public TerminalManagement()
        {
            ENVIRONMENT = Square.Environment.Production;
            MODE = TerminalMode.Production;
        }

        public static void RegisterEnvironment(int aValue)
        {
            ENVIRONMENT = (Square.Environment)aValue;
            MODE = (TerminalMode)aValue;
        }

        static TerminalManagement()
        {
            TerminalLock = new object();
        }


        public static void RegisterTerminalParams(string anAccessToken, string aDeviceName, string aLocationId, string aCurrency, string aDeviceId, string aTippingOptions)
        {
            fDeviceName = aDeviceName;
            fAccessToken = anAccessToken;
            fLocationId = aLocationId;
            fCurrency = aCurrency;
            fDeviceId = aDeviceId;

            fTipPercentages = aTippingOptions.Split(',').Select(x => Int32.Parse(x)).ToList();

            //fTerminal = new SquareClient.Builder()
            //  .Environment(ENVIRONMENT)
            //  .AccessToken(fAccessToken)
            //  .Build();
            fTerminal = new SquareClient.Builder()
                .BearerAuthCredentials(
                   new BearerAuthModel.Builder(
                       fAccessToken
                   )
                .Build())
                .Environment(ENVIRONMENT).Build();


            fDeviceCode = GetDeviceCode();
        }

        public static bool IsTerminalAvailable()
        {
            return fDeviceCode != null;
        }

        public static GetDeviceCodeResponse GetDeviceCode()
        {
            //   Guid key = Guid.NewGuid();

            //   var deviceCode = new DeviceCode.Builder(productType: PRODUCT_TYPE)
            //.Name(fDeviceName)
            //.LocationId(fLocationId)
            //.Build();

            //   var body = new CreateDeviceCodeRequest.Builder(idempotencyKey: key.ToString(), deviceCode: deviceCode)
            //     .Build();

            try
            {
                return fTerminal.DevicesApi.GetDeviceCode(id: fDeviceId);
            }
            catch (ApiException e)
            {
                Console.WriteLine("Failed to make the request");
                Console.WriteLine($"Response Code: {e.ResponseCode}");
                Console.WriteLine($"Exception: {e.Message}");

                fDeviceCode = null;

                return null;
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
                fDeviceCode = null;

                return null;
            }
        }

        private const int MAX_CHECKOUT_WAIT_TIME = 3 * 60;     //seconds
        private const int MAX_PENDING_WAIT_TIME = 20;
        public const int THREAD_SLEEP_DURATION = 1000;
        private const int THREAD_SLEEP_AMOUNT_CHECK = 5 * 100;    //SECONDS
        private const int MAX_TRY_CHECK = 5;

        private static CreateTerminalCheckoutRequest CreateCheckoutRequest(long anAmount)
        {
            Money amountMoney = new Money.Builder()
          .Amount(anAmount)
          .Currency(fCurrency)
          .Build();


            TipSettings tipSettings = new TipSettings.Builder()
              .AllowTipping(true)
              .SeparateTipScreen(true)
              .CustomTipField(true)
              //.TipPercentages(fTipPercentages)
              .SmartTipping(true)
              .Build();

            DeviceCheckoutOptions deviceOptions = null;
            if (fDeviceCode != null)
            {
                deviceOptions = new DeviceCheckoutOptions.Builder(deviceId: fDeviceCode.DeviceCode.DeviceId)
                  .SkipReceiptScreen(false)
                  .TipSettings(tipSettings)
                  .Build();
            }
            else
            {
                deviceOptions = new DeviceCheckoutOptions.Builder(deviceId: fDeviceId)
                  .Build();
            }

            TerminalCheckout checkout = new TerminalCheckout.Builder(amountMoney: amountMoney, deviceOptions: deviceOptions)
              .Build();

            Guid key = Guid.NewGuid();

            CreateTerminalCheckoutRequest body = new CreateTerminalCheckoutRequest.Builder(idempotencyKey: key.ToString(), checkout: checkout)
              .Build();

            return body;
        }

        private static string CheckTerminalStatus(IAbortProgress aProgress, string aCheckoutID, long anAmount, bool Retry, DateTime aStart)
        {
            try
            {
                string result = string.Empty;
                GetTerminalCheckoutResponse statusResponse = fTerminal.TerminalApi.GetTerminalCheckout(aCheckoutID);
                string CurrentStatus = statusResponse.Checkout.Status;
                aProgress.StatusUpdate(CurrentStatus);
                if (CurrentStatus == SQUARE_STATUS_COMPLETED || (CurrentStatus == SQAURE_STATUS_PENDING && aProgress.ManualFinished()))
                {
                    if (statusResponse.Checkout.PaymentIds?.Count > 0)
                    {
                        result = statusResponse.Checkout.PaymentIds[0];
                        aProgress.StatusUpdate(SQUARE_STATUS_COMPLETED);
                        aProgress.NotifyFinish(result);
                        return SQUARE_STATUS_COMPLETED;
                    }
                }
                else if (CurrentStatus == SQUARE_STATUS_CANCELED)
                {
                    return SQUARE_STATUS_CANCELED;
                }
                else if (CurrentStatus == SQAURE_STATUS_PENDING || CurrentStatus == SQAURE_STATUS_IN_PROGRESS)
                {
                    ErrorLog.LogMessage($"#Terminal Status:{CurrentStatus}, checkoutId:{aCheckoutID}");
                    //string message = string.Format("Termianl Status: {0}", CurrentStatus);

                    //if (statusResponse.Checkout.PaymentIds != null && statusResponse.Checkout.PaymentIds.Count > 0)
                    //{
                    //  message += string.Format("\nPaymentId:{0}", statusResponse.Checkout.PaymentIds[0]);
                    //}
                    //message += string.Format(" Amount: {0}", anAmount);
                    //ErrorLog.LogMessage(message);
                    //TimeSpan diff = DateTime.Now - aStart;
                    //if (diff.TotalSeconds >= 30 && aProgress.IsAllowFinish())
                    //{
                    //  if (statusResponse.Checkout != null && statusResponse.Checkout.PaymentIds != null && statusResponse.Checkout.PaymentIds.Count > 0)
                    //  {
                    //    result = statusResponse.Checkout.PaymentIds[0];
                    //  }
                    //  //aProgress.StatusUpdate(SQUARE_STATUS_COMPLETED);
                    //  //aProgress.NotifyFinish(result);
                    //  //return SQUARE_STATUS_COMPLETED;
                    //}

                    return CurrentStatus;
                }
                else
                {
                    ErrorLog.LogMessage($"#CheckTerminalStatus/t/t#Unexpected status:{CurrentStatus}");
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
                if (Retry)
                {
                    Thread.Sleep(THREAD_SLEEP_DURATION);
                    ErrorLog.LogMessage($"Retry CheckOutId: {aCheckoutID} Amount: {anAmount}");
                    return CheckTerminalStatus(aProgress, aCheckoutID, anAmount, false, aStart);
                }

                return SQUARE_STATUS_FAILED_NETWORK_ERROR;
            }

            return SQUARE_STATUS_FAILED_NETWORK_ERROR;
        }

        public static string Checkout(long anAmount, IAbortProgress aProgress, out string aReason)
        {
            string result = string.Empty;
            if ((ENVIRONMENT == Square.Environment.Production && fDeviceCode == null) || anAmount <= 0)
            {
                aReason = fDeviceCode == null ? "No Device Code" : "Amount Should be bigger than 0";

                return result;
            }


            aReason = string.Empty;



            Thread th = new Thread(() =>
            {

                lock (TerminalLock)
                {
                    try
                    {
                        CreateTerminalCheckoutRequest body = CreateCheckoutRequest(anAmount);
                        CreateTerminalCheckoutResponse response = fTerminal.TerminalApi.CreateTerminalCheckout(body);
                        aProgress.UpdatePaymentWithID(response.Checkout.Id);
                        DateTime paymentStart = DateTime.MaxValue;
                        bool pendingStarted = false;
                        while (!aProgress.IsProgressAborted() && result != SQUARE_STATUS_COMPLETED && result != SQUARE_STATUS_CANCELED)
                        {
                            Thread.Sleep(THREAD_SLEEP_DURATION);
                            result = CheckTerminalStatus(aProgress, response.Checkout.Id, anAmount, true, paymentStart);
                            if (!pendingStarted && (result == SQAURE_STATUS_PENDING || result == SQAURE_STATUS_IN_PROGRESS))
                            {
                                paymentStart = DateTime.Now;
                                pendingStarted = true;
                            }
                            else if (result == SQUARE_STATUS_CANCELED || result == SQUARE_STATUS_FAILED_NETWORK_ERROR)
                            {
                                break;
                            }
                            else
                            {
                                ErrorLog.LogMessage($"#Checkout/t/t#Unexpected status:{result}");
                            }
                        }

                        if (aProgress.IsProgressAborted())
                        {
                            CancelTerminalCheckoutResponse cancelResponse = fTerminal.TerminalApi.CancelTerminalCheckout(response.Checkout.Id);
                            ErrorLog.LogMessage($"#CancelTerminalCheckoutResponse Status:{cancelResponse.Checkout.Status}, ReferenceId:{cancelResponse.Checkout.ReferenceId}, PaymentIds:{cancelResponse.Checkout.PaymentIds}");
                        }
                    }
                    catch (ApiException e)
                    {
                        ErrorLog.LogMessage("Checkout");
                        ErrorLog.LogMessage($"Response Code: {e.ResponseCode}");
                        ErrorLog.LogMessage($"Exception: {e.Message}");

                        ErrorLog.LogError(e);
                        aProgress.StatusUpdate(SQUARE_STATUS_FAILED_NETWORK_ERROR);

                        return;
                    }
                    catch (Exception e)
                    {
                        ErrorLog.LogError(e);
                        aProgress.StatusUpdate(SQUARE_STATUS_FAILED_NETWORK_ERROR);

                        return;
                    }
                }
            });

            //th.ApartmentState = ApartmentState.STA;
            th.Start();


            return string.Empty;
        }

        public static bool GetAmountPaid(string aPaymentId, out double anAmount)
        {
            lock (TerminalLock)
            {
                anAmount = 0;
                try
                {
                    for (int idx = 0; idx < MAX_TRY_CHECK; idx++)
                    {
                        GetPaymentResponse result = fTerminal.PaymentsApi.GetPayment(paymentId: aPaymentId);
                        if (result.Payment.Status == SQUARE_STATUS_COMPLETED && result.Payment.AmountMoney != null && result.Payment.AmountMoney.Amount.HasValue)
                        {
                            double amountInCent = (double)result.Payment.AmountMoney.Amount.Value;
                            anAmount = amountInCent / 100;

                            return true;
                        }

                        Thread.Sleep(THREAD_SLEEP_AMOUNT_CHECK);
                    }

                    return false;
                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    ErrorLog.LogError(e);
                }

                return false;
            }
        }


        public static bool GetTipAndTransactionFee(string aPaymentId, out double aTip, out double aTransactionFee)
        {

            lock (TerminalLock)
            {
                aTip = 0;
                aTransactionFee = 0;

                if (MODE != TerminalMode.Production)
                    return false;

                try
                {
                    GetPaymentResponse result = fTerminal.PaymentsApi.GetPayment(paymentId: aPaymentId);
                    if (result.Payment.ProcessingFee != null && result.Payment.ProcessingFee.Count > 0)
                    {
                        double feeAmountInCent = (double)result.Payment.ProcessingFee[0].AmountMoney.Amount.Value;
                        aTransactionFee = feeAmountInCent / 100;

                        if (result.Payment.TipMoney != null && result.Payment.TipMoney.Amount.HasValue)
                        {
                            double tipInCent = (double)result.Payment.TipMoney.Amount.Value;
                            aTip = tipInCent / 100;
                        }

                        return true;
                    }

                    return false;
                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    if (DalHarness.OPERATION_MODE == OperationMode.Production)
                    {
                        ErrorLog.LogError(e);
                    }

                    return false;
                }
            }
        }

        public static TerminalPaymentInfo GetPayment(string aPaymentId)
        {
            lock (TerminalLock)
            {
                try
                {
                    GetPaymentResponse payment = fTerminal.PaymentsApi.GetPayment(aPaymentId);
                    TerminalPaymentInfo result = new TerminalPaymentInfo()
                    {
                        Amount = new MoneyInfo(payment.Payment.ApprovedMoney.Amount.Value),
                        PaymentId = payment.Payment.Id
                    };

                    if (payment.Payment.RefundedMoney != null)
                    {
                        result.Refund = new MoneyInfo(payment.Payment.RefundedMoney.Amount.Value);
                    }

                    return result;
                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    ErrorLog.LogError(e);

                    return null;
                }
            }
        }

        public static List<TerminalPaymentInfo> GetTransactions(DateTime aStart, DateTime anEnd)
        {
            lock (TerminalLock)
            {
                try
                {
                    List<TerminalPaymentInfo> result = new List<TerminalPaymentInfo>();
                    ListPaymentsResponse response = fTerminal.PaymentsApi.ListPayments(aStart.ToString(RFC3339_FORMAT), anEnd.ToString(RFC3339_FORMAT));
                    if (response != null && response.Payments != null)
                    {
                        foreach (Payment payment in response.Payments)
                        {
                            TerminalPaymentInfo info = new TerminalPaymentInfo()
                            {
                                PaymentId = payment.Id,
                                ReceiptUrl = payment.ReceiptUrl,
                                TransactionId = payment.ReferenceId,
                                LocationId = payment.LocationId,
                                Amount = new MoneyInfo(payment.ApprovedMoney.Amount.Value),
                                Status = payment.RefundedMoney != null && payment.RefundedMoney.Amount > 0 ? SQUARE_STATUS_REFUNDED : payment.Status,
                                CardBrand = payment.CardDetails.Card.CardBrand,
                                CardType = payment.CardDetails.Card.CardType,
                                Fee = new MoneyInfo(payment.ProcessingFee == null || payment.ProcessingFee.Count == 0 ? 0 : payment.ProcessingFee.Sum(x => x.AmountMoney.Amount.Value)),
                                ProcessedTime = payment.UpdatedAt,
                                Tips = new MoneyInfo(payment.TipMoney != null ? payment.TipMoney.Amount.Value : 0)
                            };

                            if (payment.RefundedMoney != null && payment.RefundedMoney.Amount > 0)
                            {
                                info.Refund = new MoneyInfo(payment.RefundedMoney.Amount.Value);
                            }

                            result.Add(info);
                        }
                    }

                    return result;

                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    ErrorLog.LogError(e);

                    return null;
                }
            }
        }

        public static TerminalPaymentInfo CancelPayment(string aPaymentId)
        {
            lock (TerminalLock)
            {
                try
                {
                    CancelPaymentResponse cancelResponse = fTerminal.PaymentsApi.CancelPayment(aPaymentId);

                    TerminalPaymentInfo result = new TerminalPaymentInfo();
                    if (cancelResponse.Payment != null)
                    {
                        result.Status = cancelResponse.Payment.Status;
                        result.Refund = new MoneyInfo(cancelResponse.Payment.RefundedMoney.Amount.Value);
                    }

                    return result;
                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    ErrorLog.LogError(e);

                    return null;
                }
            }
        }

        public static TerminalPaymentInfo Refund(string aPaymentID)
        {
            lock (TerminalLock)
            {
                try
                {
                    TerminalPaymentInfo paymentInfo = GetPayment(aPaymentID);

                    long amount = (long)((paymentInfo.Amount.Amount * 100000 + 5) / 1000);

                    Money amountMoney = new Money.Builder()
                  .Amount(amount)
                  .Currency(fCurrency)
                  .Build();

                    Guid key = Guid.NewGuid();
                    RefundPaymentRequest body = new RefundPaymentRequest(idempotencyKey: key.ToString(), amountMoney, paymentId: aPaymentID);
                    RefundPaymentResponse response = fTerminal.RefundsApi.RefundPayment(body);
                    TerminalPaymentInfo result = new TerminalPaymentInfo()
                    {
                        Status = response.Refund.Status,
                        Refund = new MoneyInfo(response.Refund.AmountMoney.Amount.Value),
                        ProcessedTime = response.Refund.UpdatedAt
                    };

                    return result;
                }
                catch (ApiException e)
                {
                    Console.WriteLine("Failed to make the request");
                    Console.WriteLine($"Response Code: {e.ResponseCode}");
                    Console.WriteLine($"Exception: {e.Message}");
                    ErrorLog.LogError(e);

                    return null;
                }
            }
        }

    }
}
