using M3.API.M3P.Payment;
using M3.CreditCardTerminal;
using M3.Dal.App.ErrorLog;
using Square;
using Square.Exceptions;
using Square.Models;
using System;
using System.Threading.Tasks;

namespace M3.WebPayment
{
    public class WebPaymentCore
    {
        public static double TaxRate = 0.13;

        public const string PaymentStatus_Complete = "COMPLETED";

        public const int UnitConversionFactor = 100;

        private SquareClient CreateClient(SquarePaymentInfo info)
        {
            return new SquareClient.Builder()
          .Environment(info.ProcessEnvironment)
          .AccessToken(info.AccessToken)
          .UserAgentDetail("M3PWebPayment") // Remove or replace this detail when building your own app
          .Build();
        }


        public async Task<TerminalPaymentInfo> PaymentAsync(WebPaymentProfile profile, SquarePaymentInfo info)
        {
            SquareClient client = CreateClient(info);
            var idempotencyKey = Guid.NewGuid().ToString();
            var PaymentsApi = client.PaymentsApi;

            var retrieveLocationResponse = await client.LocationsApi.RetrieveLocationAsync(locationId: info.LocationId);
            var currency = retrieveLocationResponse.Location.Currency;
            long totalChagred = (long)(Math.Round(profile.Amount, 2, MidpointRounding.ToEven) * WebPaymentCore.UnitConversionFactor);
            var amount = new Money.Builder()
          .Amount(totalChagred)
          .Currency(currency)
          .Build();

            var createPaymentRequest = new CreatePaymentRequest.Builder(
        sourceId: profile.SourceId,
        idempotencyKey: idempotencyKey,
        amountMoney: amount
        ).Build();
            TerminalPaymentInfo result = new TerminalPaymentInfo();
            try
            {
                var response = await PaymentsApi.CreatePaymentAsync(createPaymentRequest);
                result.Status = response.Payment.Status;
                result.TransactionId = response.Payment.OrderId;

            }
            catch (ApiException apiException)
            {
                ErrorLog.LogMessage(apiException.ToString());
                result.Status = string.Join(",", apiException.Errors);
            }

            return result;
        }

        private TerminalPaymentInfo GetPayment(string aPaymentId, SquarePaymentInfo info)
        {

            try
            {
                SquareClient client = CreateClient(info);
                GetPaymentResponse payment = client.PaymentsApi.GetPayment(aPaymentId);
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
            catch (Exception e)
            {
                ErrorLog.LogMessage(e.ToString());
                return null;
            }
        }

        public async Task<TerminalPaymentInfo> RefundAsync(string aPaymentId, SquarePaymentInfo info)
        {
            try
            {
                TerminalPaymentInfo paymentInfo = GetPayment(aPaymentId, info);
                long amount = (long)((paymentInfo.Amount.Amount * 100000 + 5) / 1000);

                SquareClient client = CreateClient(info);
                var retrieveLocationResponse = await client.LocationsApi.RetrieveLocationAsync(locationId: info.LocationId);
                var currency = retrieveLocationResponse.Location.Currency;

                Money amountToRefundMoney = new Money.Builder()
              .Amount(amount)
              .Currency(currency)
              .Build();

                Money appFeeMoney = new Money.Builder()
              .Amount(0)
              .Currency(currency)
              .Build();


                Guid key = Guid.NewGuid();
                RefundPaymentRequest body = new RefundPaymentRequest(key.ToString(), amountToRefundMoney, appFeeMoney, aPaymentId);
                RefundPaymentResponse response = client.RefundsApi.RefundPayment(body);
                TerminalPaymentInfo result = new TerminalPaymentInfo()
                {
                    Status = response.Refund.Status,
                    Refund = new MoneyInfo(response.Refund.AmountMoney.Amount.Value),
                    ProcessedTime = response.Refund.UpdatedAt
                };

                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }
    }
}
