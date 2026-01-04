using M3.CreditCardTerminal;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Xceed.Wpf.Toolkit;

namespace M3.Rendering.Tools
{
  public delegate void FinishHandler(object method, double amount, string aPaymentId);

  public class ProgressingSpinner : Popup, IAbortProgress
  {
    private FinishHandler fOKHandler;
    private StackPanel fFrame;
    private object fSender;
    public bool IsAborted = false;
    public bool IsFinished = false;
    private Grid fParent;
    public string Status { get; set; }
    private double fAmount;
    private TextBlock fStatusBlock;
    private DAL_EN_OrderDetails rOrder;

    public ProgressingSpinner(FinishHandler anOKHandler, object aSender, double amount, Grid aParendPnl, DAL_EN_OrderDetails Order)
    {
      fOKHandler = anOKHandler;
      fSender = aSender;
      fParent = aParendPnl;
      fAmount = amount;
      rOrder = Order;
      Init();
    }


    private void Init()
    {
      this.Width = 400;
      this.VerticalOffset = 0;
      this.HorizontalOffset = 0;
      this.Placement = PlacementMode.RelativePoint;
      Border border = Gen_Border.RenderBorder();
      fFrame = new StackPanel();
      border.Child = fFrame;
      this.Child = border;
      DoRender();
    }

    private void DoRender()
    {
      ProgressBar sp = new ProgressBar() { IsIndeterminate = true, Height = 30 };
      fFrame.Children.Add(sp);
      fFrame.Children.Add(Gen_Grid.GenEmptyRow(25));

      fStatusBlock = new TextBlock() { Text = Status, FontSize = 20, HorizontalAlignment = HorizontalAlignment.Center };
      GridInfo statusInfo = new GridInfo() { Component = fStatusBlock };
      fFrame.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { statusInfo }));
      fFrame.Children.Add(Gen_Grid.GenEmptyRow(25));

      List<GridInfo> buttons = new List<GridInfo>();
      //ok.Click += OK_Click;
      Button Ok = new Button() { Content = "Finish" };
      Ok.Click += Finish_Click;

      buttons.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, FontSize = 30 } });
      Button no = new Button() { Content = "Abort Payment Process" };
      no.Click += NO_Click;
      buttons.Add(new GridInfo() { Component = Ok });
      buttons.Add(new GridInfo() { Component = no });

      fFrame.Children.Add(Gen_Grid.RenderGrid(buttons));
    }


    private void UpdateStatus()
    {
      Application.Current.Dispatcher.Invoke((Action)(() =>
      {
        fStatusBlock.Text = Status;
      }));
    }
    public void Render()
    {
      this.IsOpen = true;
    }

    private void Finish_Click(object aSender, RoutedEventArgs e)
    {
      IsFinished = true;
    }


    private void NO_Click(object aSender, RoutedEventArgs e)
    {
      IsAborted = true;
      fParent.IsEnabled = true;
      this.IsOpen = false;
    }

    public bool IsProgressAborted()
    {
      return IsAborted;
    }

    public bool ManualFinished()
    {
      return IsFinished;
    }

    public void NotifyFinish(string aPaymentID)
    {
      //fAmount is long value for credit card terminal. so value will be without period(.)
      //need to devide by 100
      double paymentAmount = fAmount / 100;
      fOKHandler(fSender, paymentAmount, aPaymentID);
    }

    public void StatusUpdate(string aStatus)
    {
      Status = aStatus;
      UpdateStatus();
    }

    public void UpdatePaymentWithID(string aPaymentID)
    {
      ErrorLog.LogMessage($"Requested Amount: {fAmount}, CheckoutId: {aPaymentID} OrderID: {rOrder.ID.Value}");
    }
  }
}
