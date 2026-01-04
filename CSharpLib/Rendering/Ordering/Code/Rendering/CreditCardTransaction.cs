using M3.CreditCardTerminal;
using M3.Dal.Entity;
using M3.Dal.Fields;
using M3.Dal.Harness;
using M3.Printing.Receipt;
using M3.Rendering.Settings;
using M3.Rendering.Tools;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace M3.Rendering.Ordering
{
  public class CreditCardTransaction
  {
    private StackPanel fPanel;
    private DateTime fStart;
    private DateTime fEnd;
    private const string CARD_TYPE_DEBIT = "DEBIT";
    private const string CARD_TYPE_CREDIT = "CREDIT";
    private const int MAX_WAIT_TIME = 120;

    public CreditCardTransaction(StackPanel aPanel)
    {
      fPanel = aPanel;
    }


    public void RenderTransactions(DateTime aStart, DateTime anEnd)
    {
      fStart = aStart;
      fEnd = anEnd;
      fPanel.Children.Clear();

      DBL_SalesSummary dbLogic = new DBL_SalesSummary();
      DataTable payments = dbLogic.GetPayments(aStart, anEnd);
      List<TerminalPaymentInfo> transactions = TerminalManagement.GetTransactions(fStart, fEnd);
      Dictionary<string, Grid> gridLookup = new Dictionary<string, Grid>();
      int rowColorIdx = 0;
      foreach (DataRow row in payments.Rows)
      {
        List<GridInfo> paymentInfo = new List<GridInfo>();
        paymentInfo.Add(new GridInfo() { Component = new TextBlock() { Text = row["DATE"].ToString(), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 }, Width = 1.5 });
        paymentInfo.Add(new GridInfo() { Component = new TextBlock() { Text = row["ID"].ToString(), HorizontalAlignment = HorizontalAlignment.Center, FontSize = 13 } });
        int status = Convert.ToInt32(row["STATUS"].ToString());
        paymentInfo.Add(new GridInfo() { Component = new TextBlock() { Text = Process_Printing.GetStatusDisplay(status), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
        double amount = 0;
        if (!double.TryParse(row["AMOUNT"].ToString(), out amount))
        {
          //do something
        }
        paymentInfo.Add(new GridInfo() { Component = new TextBlock() { Text = amount.ToString("#.##"), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });

        string paymentId = row["PaymentID"].ToString();
        if (status == (int)Ref_Order_Status.FinishPayment)
        {
          DAL_EN_OrderDetails ord = new DAL_EN_OrderDetails();
          ord.PKEY.ValueAsString = row["orderDetailsKey"].ToString();
          ord.TOTAL_AMOUNT.ValueAsString = row["AMOUNT"].ToString();
          ord.Fields.Add("PaymentID", new DalField_String("PaymentID") { Value = paymentId });

          paymentInfo.Add(new GridInfo() { Component = new BTN_Entity(ord, Confirm_Click, "Refund") });
        }
        else if (status == (int)Ref_Order_Status.Refunded)
        {
          paymentInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Refunded", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
        }


        Grid grid = Gen_Grid.RenderGrid(paymentInfo, rowColorIdx++);
        grid.Margin = new Thickness() { Bottom = 5 };
        gridLookup[paymentId] = grid;
      }
      if (transactions != null)
      {
        foreach (TerminalPaymentInfo transaction in transactions)
        {
          Grid grid = null;
          if (gridLookup.ContainsKey(transaction.PaymentId))
          {
            grid = gridLookup[transaction.PaymentId];
            gridLookup.Remove(transaction.PaymentId);
          }
          else
          {
            List<GridInfo> transactionInfo = new List<GridInfo>();
            transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = transaction.ProcessedTime, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
            transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
            transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
            transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = transaction.Amount.Amount.ToString("#.##"), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
            DAL_EN_OrderDetails ord = new DAL_EN_OrderDetails();
            ord.PKEY.Value = DalConst.KEY_UNDEFINED;
            ord.TOTAL_AMOUNT.Value = transaction.Amount.Amount;
            ord.Fields.Add("PaymentID", new DalField_String("PaymentID") { Value = transaction.PaymentId });
            //if ()
            //{
            //  transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = "Debit Card", HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
            //}
            //else
            if (transaction.CardType == CARD_TYPE_CREDIT || transaction.CardType == CARD_TYPE_DEBIT)
            {
              if (transaction.Status == TerminalManagement.SQUARE_STATUS_REFUNDED)
              {
                transactionInfo.Add(new GridInfo() { Component = new TextBlock() { Text = string.Format("Refunded(${0})", transaction.Refund.Amount), HorizontalAlignment = HorizontalAlignment.Left, FontSize = 13 } });
              }
              else
              {
                transactionInfo.Add(new GridInfo() { Component = new BTN_Entity(ord, Confirm_Click, "Refund") });
              }
            }
            grid = Gen_Grid.RenderGrid(transactionInfo);
            grid.Margin = new Thickness() { Bottom = 5 };
          }

          fPanel.Children.Add(grid);
        }
      }
      foreach (Grid refundedGrid in gridLookup.Values)
      {
        fPanel.Children.Add(refundedGrid);
      }
    }

    private void Confirm_Click(object aSender, RoutedEventArgs e)
    {
      YN_Confirmation confirm = new YN_Confirmation(Refund_Click, aSender);
      confirm.Render();
    }

    private void Refund_Click(object sender, RoutedEventArgs e)
    {
      BTN_Entity btn = sender as BTN_Entity;
      DAL_EN_OrderDetails ord = btn.Entity as DAL_EN_OrderDetails;
      //double amount = ord.TOTAL_AMOUNT.Value;
      //List<DalEntity> tipsEn = rHarness.ReadEntities(new DAL_EN_Tips() { ParentKey = ord.Key });
      //foreach (DalEntity tip in tipsEn)
      //{
      //  amount += Convert.ToDouble(tip.Fields["AMOUNT"].ValueAsString);
      //}
      string paymentId = ord.Fields["PaymentID"].ValueAsString;

      TerminalPaymentInfo response = TerminalManagement.Refund(paymentId);
      if (response != null && (response.Status == TerminalManagement.SQAURE_STATUS_PENDING || response.Status == TerminalManagement.SQUARE_STATUS_COMPLETED))
      {
        using (DalHarness harness = new DalHarness())
        {
          if (ord.PKEY.Value != DalConst.KEY_UNDEFINED)
          {
            DAL_EN_OrderDetails ordertails = new DAL_EN_OrderDetails() { Key = ord.PKEY.Value };
            DalEntity en = harness.Read(ordertails);
            if (ordertails.Key != DalConst.KEY_UNDEFINED)
            {
              ordertails.STATUS.ValueAsString = ((int)Ref_Order_Status.Refunded).ToString();
              harness.Update(ordertails);
            }
          }
        }
      }

      RenderTransactions(fStart, fEnd);
    }
  }
}
