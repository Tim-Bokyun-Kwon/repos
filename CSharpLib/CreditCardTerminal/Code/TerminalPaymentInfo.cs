using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.CreditCardTerminal
{
    public class MoneyInfo
    {
        private long fAmount;
        public MoneyInfo(long anAmount)
        {
            fAmount = anAmount;
        }

        public double Amount
        {
            get
            {
                return (double)fAmount / 100;
            }
        }
    }

    public class TerminalPaymentInfo
    {
        public string PaymentId { get; set; }
        public string TransactionId { get; set; }
        public string LocationId { get; set; }
        public string ReceiptUrl { get; set; }
        public string ProcessedTime { get; set; }
        public string Status { get; set; }
        public string CardBrand { get; set; }
        public string CardType { get; set; }
        public MoneyInfo Tips { get; set; }
        public MoneyInfo Fee { get; set; }
        public MoneyInfo Amount { get; set; }
        public MoneyInfo Refund { get; set; }
    }
}
