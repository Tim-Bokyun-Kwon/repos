using M3.Dal.App;
using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Delivery.Base;
using M3.Devlivery.WebOnline;
using M3.Ordering.StoreCredit;
using M3.Printing.Receipt;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.WebApiClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using Xceed.Wpf.Toolkit.PropertyGrid.Attributes;

namespace M3.Ordering
{
    public class CreateOrderInfo
    {
        public OD_List ODList { get; set; }
        public PaymentInfo PaymentInfo { get; set; }
        public Ref_Order_Type OrderType { get; set; }
        //public string DeliveryNumber { get; set; }
        public DeliveryBase SelectedDelivery { get; set; }
        public Ref_Order_Status Status { get; set; }
        public DateTime OrderNumberDate { get; set; }
        public Dictionary<string, OrderedItem> OrderedItems { get; set; }
        public DAL_EN_Scheduled_OrderDetails ScheduledOrder { get; set; }
        public DAL_EN_OrderDetails CurrentOrderDetails { get; set; }
        public DAL_EN_Comments CurrentComment { get; set; }

        //handlers
        public MainOrderingPageRenderHandler RerenderHandler { get; set; }
        public GoBackToDashboard BackToDashboard { get; set; }
        public ClearEntireOrderedItem ClearEntireOrderedItemHandler { get; set; }
        public double DiscountedAmount { get; set; } = 0;
    }


    public class BLP_ProcessOrderDetails
    {
        private Dictionary<DateTime, int> fOrderNumbers;

        public BLP_ProcessOrderDetails()
        {
            fOrderNumbers = new Dictionary<DateTime, int>();
        }

        public int GetOrderNumber(DateTime anOrderDate)
        {
            DateTime date = new DateTime(anOrderDate.Year, anOrderDate.Month, anOrderDate.Day);
            if (!fOrderNumbers.ContainsKey(date))
            {
                InitOrderNumber(anOrderDate);
            }

            return ++fOrderNumbers[date];
        }

        public void InitOrderNumber(DateTime? anInitDate = null)
        {
            DAL_EN_OrderDetails orderDetail = new DAL_EN_OrderDetails();
            DateTime date = anInitDate.HasValue ? new DateTime(anInitDate.Value.Year, anInitDate.Value.Month, anInitDate.Value.Day) : DateTime.Today;
            FilterOption opLowToday = new FilterOption();
            opLowToday.Field = orderDetail.DATE.Clone();
            opLowToday.Field.ValueAsString = date.ToString();
            opLowToday.Operator = FieldOperator.GraterThanEqual;
            opLowToday.OPBefore = FieldOperator.And;
            FilterOption opHighToday = new FilterOption();
            opHighToday.Field = orderDetail.DATE.Clone();
            opHighToday.Field.ValueAsString = date.AddDays(1).ToString();
            opHighToday.Operator = FieldOperator.LessThan;
            opHighToday.OPBefore = FieldOperator.And;

            List<FilterOption> filters = new List<FilterOption>();
            filters.Add(opLowToday);
            filters.Add(opHighToday);

            int maxOrderNumber = 0;
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> orderedItemsToday = harness.ReadEntities(orderDetail, filters);
                if (orderedItemsToday.Count > 0)
                {
                    foreach (DalEntity en in orderedItemsToday)
                    {
                        DAL_EN_OrderDetails od = en as DAL_EN_OrderDetails;
                        if (maxOrderNumber < od.ID.Value)
                        {
                            maxOrderNumber = od.ID.Value;
                        }
                    }

                    fOrderNumbers[date] = maxOrderNumber;
                }
                else
                {
                    fOrderNumbers[date] = 0;
                }
            }
        }



        private void DeleteExistingOrderItems(DAL_EN_OrderDetails anOrderDetails)
        {
            if (anOrderDetails != null && anOrderDetails.Key != DalConst.KEY_UNDEFINED)
            {
                using (DalHarness harness = new DalHarness())
                {
                    List<DalEntity> orderItems = harness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = anOrderDetails.Key });
                    foreach (DalEntity enItem in orderItems)
                    {
                        DAL_EN_Order_Item item = enItem as DAL_EN_Order_Item;

                        DAL_EN_Sub_Order_Item subItem = new DAL_EN_Sub_Order_Item() { ParentKey = item.Key };
                        harness.Delete(subItem);

                        harness.Delete(item);
                    }
                }
            }
        }


        public void UpdateOrderDetailComment(DAL_EN_OrderDetails anOrderDetails, DAL_EN_Comments aComments)
        {
            if (anOrderDetails == null || anOrderDetails.Key == DalConst.KEY_UNDEFINED || aComments == null)
                return;


            aComments.ThemeId.Value = DAL_EN_OrderDetails.ThemeId;
            aComments.ID_ENTITY.Value = anOrderDetails.Key;
            using (DalHarness harness = new DalHarness())
            {
                if (aComments.Key == DalConst.KEY_UNDEFINED)
                {
                    harness.Insert(aComments);
                }
                else
                {
                    harness.Update(aComments);
                }
            }
        }

        public void UpdateItemComments(DAL_EN_OrderDetails anOrderDetails, Dictionary<string, OrderedItem> OrderedItems)
        {
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> orderItems = harness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = anOrderDetails.Key });
                Dictionary<string, DAL_EN_Order_Item> order_itemLookup = orderItems.ToDictionary(x => x.Fields["ID_MENU"].ValueAsString, x => x as DAL_EN_Order_Item);

                foreach (OrderedItem oitem in OrderedItems.Values)
                {
                    if (oitem.MenuComment != null && oitem.MenuComment.Key == DalConst.KEY_UNDEFINED && order_itemLookup.ContainsKey(oitem.Menu.PKEY.ValueAsString))
                    {
                        oitem.MenuComment.ID_ENTITY.Value = order_itemLookup[oitem.Menu.PKEY.ValueAsString].Key;
                        oitem.MenuComment.ThemeId.Value = DAL_EN_Order_Item.ThemeId;
                        harness.Insert(oitem.MenuComment);
                    }
                }
            }
        }


        public void InsertOrderItems(DAL_EN_OrderDetails anOrderDetails, Dictionary<string, OrderedItem> OrderedItems)
        {
            if (anOrderDetails != null && anOrderDetails.Key != DalConst.KEY_UNDEFINED)
            {
                DeleteExistingOrderItems(anOrderDetails);
                using (DalHarness harness = new DalHarness())
                {
                    foreach (OrderedItem oitem in OrderedItems.Values)
                    {
                        DAL_EN_Order_Item item = new DAL_EN_Order_Item();
                        item.ID_ORDER.Value = anOrderDetails.PKEY.Value;
                        item.ID_MENU.Value = oitem.Menu.PKEY.Value;
                        item.QUANTITY.Value = (int)oitem.Count;

                        harness.Insert(item);
                        if (oitem.MenuComment != null)
                        {
                            oitem.MenuComment.ID_ENTITY.Value = item.Key;
                            oitem.MenuComment.ThemeId.Value = DAL_EN_Order_Item.ThemeId;
                            harness.Insert(oitem.MenuComment);
                        }

                        foreach (DAL_EN_Sub_Menu subMenu in oitem.SelectedSubMenu)
                        {
                            DAL_EN_Sub_Order_Item subItem = new DAL_EN_Sub_Order_Item();
                            subItem.ID_ORDER_ITEM.Value = item.PKEY.Value;
                            subItem.ID_SUB_MENU.Value = subMenu.PKEY.Value;
                            subItem.QUANTITY.Value = 1;

                            harness.Insert(subItem);
                        }
                    }
                }
            }
        }


        public DAL_EN_OrderDetails CreateOrderDetails(CreateOrderInfo anInfo)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_OrderDetails orderDetails = new DAL_EN_OrderDetails();

                orderDetails.ID_ORDER_TYPE.Value = (int)anInfo.OrderType;
                orderDetails.ID.Value = GetOrderNumber(anInfo.OrderNumberDate);
                orderDetails.AMOUNT.Value = anInfo.PaymentInfo.Amount;
                orderDetails.TAX.Value = anInfo.PaymentInfo.Tax;
                orderDetails.TOTAL_AMOUNT.Value = anInfo.PaymentInfo.Total;
                orderDetails.DATE.Value = anInfo.OrderNumberDate;
                if (anInfo.CurrentOrderDetails?.ID_USER.Value > DalConst.KEY_UNDEFINED)
                {
                    orderDetails.ID_USER.Value = anInfo.CurrentOrderDetails.ID_USER.Value;
                }

                if (anInfo.OrderType == Ref_Order_Type.Delievery || anInfo.OrderType == Ref_Order_Type.Online)
                {
                    orderDetails.DELIVERY_ID.Value = anInfo.SelectedDelivery.DeliveryNumber;
                    orderDetails.DELIVERY_TYPE.Value = anInfo.SelectedDelivery.TypeValue;
                }
                else
                {
                    orderDetails.DELIVERY_ID.Value = string.Empty;
                }
                orderDetails.STATUS.Value = (int)anInfo.Status;// Ref_Order_Status.Placed;

                DalEntity result = harness.Insert(orderDetails);
                if (result.Key == DalConst.KEY_UNDEFINED)
                {
                    ErrorLog.LogMessage("#CreateOrderDetails Failed on inserting/n" + result.GetLogInfo());
                }
                InsertOrderItems(orderDetails, anInfo.OrderedItems);

                return orderDetails;
            }
        }

        public async void RemoveExistingStoreCreditUsed(int anOrderDetailsKey, int anUsersKey)
        {

            //this has to be processed through API
            DAL_EN_Payment payment = new DAL_EN_Payment() { ParentKey = anOrderDetailsKey };
            FilterOption method = new FilterOption() { Field = payment.SOURCE_TYPE, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            method.Field.ValueAsString = ((int)Ref_Payment_Method.StoreCredit).ToString();
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> storeCredits = harness.ReadEntities(payment, new List<FilterOption>() { method });
                DAL_EN_Users user = Helper_Users.GetUserByUserKey(anUsersKey);
                WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();

                if (storeCredits.Count > 0 && !user.PKEY.IsNull && user.Key > 0)
                {
                    foreach (DalEntity en in storeCredits)
                    {
                        DAL_EN_Payment st = en as DAL_EN_Payment;
                        var token = await storeCreditManager.GetStoreCreditToken(user.Key);
                        string comments = "User aborted use of store credit";
                        var result = await storeCreditManager.IssueStoreCredit(token, user.Key, st.AMOUNT.Value, anOrderDetailsKey, comments);

                        harness.Delete(st);
                    }
                }
            }
        }


        public int DoCreateOrderDetails(CreateOrderInfo info)
        {
            if (info.CurrentOrderDetails == null || info.CurrentOrderDetails.Key == DalConst.KEY_UNDEFINED)
            {
                info.CurrentOrderDetails = CreateOrderDetails(info);

                return info.CurrentOrderDetails.Key;
            }
            else
            {
                UpdateOrderDetailComment(info.CurrentOrderDetails, info.CurrentComment);
                UpdateItemComments(info.CurrentOrderDetails, info.OrderedItems);
            }

            return DalConst.KEY_UNDEFINED;
        }

        private void UpdateComments(DAL_EN_Comments aComments, DAL_EN_OrderDetails CurrentOrderDetails)
        {
            if (aComments == null)
                return;

            aComments.ThemeId.Value = DAL_EN_OrderDetails.ThemeId;
            aComments.ID_ENTITY.Value = CurrentOrderDetails.Key;
            using (DalHarness harness = new DalHarness())
            {
                if (aComments.Key == DalConst.KEY_UNDEFINED)
                {
                    harness.Insert(aComments);
                }
                else
                {
                    harness.Update(aComments);
                }
            }
        }

        public PaymentInfo GenPaymentInfo(Dictionary<string, OrderedItem> OrderedItems)
        {
            return GenPaymentInfo(OrderedItems, 0);
        }

        public PaymentInfo GenPaymentInfo(Dictionary<string, OrderedItem> OrderedItems, double aDiscountedAmount)
        {
            double subTotal = 0;
            double hst = 0;
            foreach (OrderedItem item in OrderedItems.Values)
            {
                subTotal += item.Price;
                if (!StoreCreditManager.IsStoreCreditCategory(item.Menu.ID_CAT.Value))
                {
                    hst += item.Price * Processor_Transaction_Fees.TaxRate;
                }
            }
            subTotal = Math.Round(subTotal, 2, MidpointRounding.ToEven);
            hst = Math.Round(hst, 2, MidpointRounding.ToEven);
            double grandTotal = subTotal + hst;

            PaymentInfo result = new PaymentInfo();
            result.Amount = subTotal;
            result.Tax = hst;
            result.Tips = 0;

            return result;
        }

        public PaymentInfo CalcTotal(CreateOrderInfo info)
        {
            PaymentInfo result = GenPaymentInfo(info.OrderedItems, info.DiscountedAmount);
            WebApi_StoreCreditManager storeCreditManager = new WebApi_StoreCreditManager();
            if (info?.CurrentOrderDetails != null && info.CurrentOrderDetails.DELIVERY_TYPE.Value == Delivery_WebOnline.CONST_TYPE_VALUE)
            {
                result.requestedStoreCreditAmount = storeCreditManager.GetStoreCreditRequested(info.CurrentOrderDetails.ID_USER.Value, info.CurrentOrderDetails.Key);
            }
            if (info.DiscountedAmount > 0)
            {
                info.ODList.fTotal.Text = string.Format("Sub Total:\t${0:.##}\tDiscounted:\t${3:.##}\nHST(13%):\t${1:.##}\nTotal:\t\t${2:.##}\tAfter Discount:\t${4:.##}", result.Amount, result.Tax, result.Amount + result.Tax, info.DiscountedAmount, result.Amount + result.Tax - info.DiscountedAmount);
            }
            else if (info.PaymentInfo.requestedStoreCreditAmount != 0)
            {
                double storeCredit = info.PaymentInfo.requestedStoreCreditAmount * -1;
                info.ODList.fTotal.Text = string.Format($"Sub Total:\t${result.Amount:.##}\tStore Credit Use:\t${storeCredit:N2}\nHST(13%):\t${result.Tax:N2}\nTotal:\t\t${result.Amount + result.Tax:N2}\tAmount to Pay:\t${result.Total:N2}");
            }
            else
            {
                info.ODList.fTotal.Text = string.Format("Sub Total:\t${0:.##}\nHST(13%):\t${1:.##}\nTotal:\t\t${2:.##}", result.Amount, result.Tax, result.Amount + result.Tax);
            }

            return result;
        }


        private void UpdateOrderDetails(CreateOrderInfo info)
        {
            PaymentInfo payInfo = CalcTotal(info);
            payInfo.requestedStoreCreditAmount = info.PaymentInfo.requestedStoreCreditAmount;
            DAL_EN_OrderDetails CurrentOrderDetails = info.CurrentOrderDetails;

            using (DalHarness harness = new DalHarness())
            {
                if (CurrentOrderDetails != null || CurrentOrderDetails.Key != DalConst.KEY_UNDEFINED)
                {
                    CurrentOrderDetails.AMOUNT.Value = payInfo.Amount;
                    CurrentOrderDetails.TAX.Value = payInfo.Tax;
                    CurrentOrderDetails.TOTAL_AMOUNT.Value = payInfo.Total;
                    CurrentOrderDetails.DATE.Value = DateTime.Now;
                    harness.Update(CurrentOrderDetails);

                    var ScheduledOrder = info.ScheduledOrder;
                    if (ScheduledOrder != null)
                    {
                        ScheduledOrder.DATE_ISSUED.Value = CurrentOrderDetails.DATE.Value;
                        harness.Update(ScheduledOrder);
                    }
                }
            }
        }

        private void UpdateOrderDetailsWithStatus(Ref_Order_Status aStatus, CreateOrderInfo info)
        {
            if (info.CurrentOrderDetails == null)
                return;

            info.CurrentOrderDetails.STATUS.Value = (int)aStatus;

            using (DalHarness harness = new DalHarness())
            {
                harness.Update(info.CurrentOrderDetails);
            }
        }

        public void VoidOrder(CreateOrderInfo info)
        {
            UpdateOrderDetailsWithStatus(Ref_Order_Status.Void, info);
            PrintForVoid(info.OrderedItems.Values.ToList(), info.CurrentOrderDetails, info.CurrentComment);
            //ClearEntireOrderedItems();
            info.ClearEntireOrderedItemHandler?.Invoke();
        }

        private void PrintForVoid(List<OrderedItem> anItemsOrdered, DAL_EN_OrderDetails anOrderdetails, DAL_EN_Comments CurrentComment)
        {
            List<PrintInfo> ordersPrinted = GetPrintInfo(anItemsOrdered);

            Process_Printing pr = new Process_Printing();
            pr.PrintForCook(ordersPrinted, anOrderdetails, CurrentComment);
        }

        public void ManagementPrintOrder(Dictionary<string, OrderedItem> OrderedItems, DAL_EN_OrderDetails CurrentOrderDetails)
        {
            CustomManagementPrintOrder(OrderedItems.Values.ToList(), CurrentOrderDetails);
        }

        public void CustomManagementPrintOrder(List<OrderedItem> anItemsAdded, DAL_EN_OrderDetails anOrderdetails, DAL_EN_Comments aComments = null)
        {
            if (anItemsAdded == null || anItemsAdded.Count == 0)
                return;

            List<PrintInfo> ordersPrinted = GetPrintInfo(anItemsAdded);
            Process_Printing pr = new Process_Printing();
            pr.PrintForManagement(ordersPrinted, anOrderdetails, aComments);
        }

        private List<PrintInfo> GetPrintInfo(List<OrderedItem> anItemsAdded)
        {
            List<PrintInfo> ordersPrinted = new List<PrintInfo>();
            foreach (OrderedItem oi in anItemsAdded)
            {
                ordersPrinted.Add(new PrintInfo() { Count = oi.Count, Menu = oi.GetMenuOrdered(), SubMenu = oi.GetOrderedSubMenus(), Comment = oi.MenuComment });
            }
            ordersPrinted.Sort((T1, T2) => T1.Menu.ID_CAT.Value.CompareTo(T2.Menu.ID_CAT.Value));

            //List<DalEntity> printers = rHarness.ReadEntities(new DAL_EN_Ref_Printer());

            return ordersPrinted;
        }

        private void CustomCookPrintOrder(List<OrderedItem> anItemsAdded, DAL_EN_OrderDetails anOrderdetails, DAL_EN_Comments aComments)
        {
            if (anItemsAdded == null || anItemsAdded.Count == 0)
                return;

            List<PrintInfo> ordersPrinted = GetPrintInfo(anItemsAdded);
            Process_Printing pr = new Process_Printing();
            pr.PrintForCook(ordersPrinted, anOrderdetails, aComments);
        }

        private void CustomCustomerPrintOrder(List<OrderedItem> anItemsAdded, DAL_EN_OrderDetails anOrderdetails, DAL_EN_Comments aComments = null)
        {
            if (anItemsAdded == null || anItemsAdded.Count == 0)
                return;

            List<PrintInfo> ordersPrinted = GetPrintInfo(anItemsAdded);
            Process_Printing pr = new Process_Printing();
            pr.PrintForCustomer(ordersPrinted, anOrderdetails);
        }


        public void PrintOrder(string aButtonContent, CreateOrderInfo info)
        {
            try
            {
                CustomCookPrintOrder(info.OrderedItems.Values.ToList(), info.CurrentOrderDetails, info.CurrentComment);
                CustomManagementPrintOrder(info.OrderedItems.Values.ToList(), info.CurrentOrderDetails, info.CurrentComment);
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
            }
        }


        public Dictionary<string, OrderedItem> GetOrderedItemsCloned(Dictionary<string, OrderedItem> anOrderedItems)
        {
            Dictionary<string, OrderedItem> result = new Dictionary<string, OrderedItem>();
            foreach (KeyValuePair<string, OrderedItem> keyvalue in anOrderedItems)
            {
                result[keyvalue.Key] = keyvalue.Value.Clone();
            }

            return result;
        }


        public int PlaceOrder(string aButtonContent, CreateOrderInfo info)
        {
            try
            {
                int created = DoCreateOrderDetails(info);
                UpdateComments(info.CurrentComment, info.CurrentOrderDetails);

                if (info.OrderType == Ref_Order_Type.Delievery)
                {
                    PrintOrder(aButtonContent, info);
                    UpdateOrderDetailsWithStatus(Ref_Order_Status.FinishPayment, info);
                    Processor_Transaction_Fees.ProcessDalDeliveryTransactionFee(info.CurrentOrderDetails.PKEY.Value, info.CurrentOrderDetails.AMOUNT.Value, info.CurrentOrderDetails.DELIVERY_TYPE.Value, info.CurrentOrderDetails.DATE.Value);
                    CustomManagementPrintOrder(GetOrderedItemsCloned(info.OrderedItems).Values.ToList(), info.CurrentOrderDetails);
                    //ClearEntireOrderedItems();
                    info.ClearEntireOrderedItemHandler?.Invoke();
                }
                else if (info.OrderType == Ref_Order_Type.Schedule)
                {
                    UpdateOrderDetailsWithStatus(Ref_Order_Status.Scheduled, info);
                }
                else if (info.OrderType == Ref_Order_Type.Online)
                {
                    if (aButtonContent == OD_List.ONLINE_ORDER)
                    {
                        PrintOrder(aButtonContent, info);
                        //UpdateOrderDetailsWithStatus(info.Status, info);
                        CustomManagementPrintOrder(GetOrderedItemsCloned(info.OrderedItems).Values.ToList(), info.CurrentOrderDetails);
                    }
                    ////ClearEntireOrderedItems();
                    //info.ClearEntireOrderedItemHandler?.Invoke();
                    info.RerenderHandler?.Invoke(info.OrderType, info.CurrentOrderDetails);
                }
                else
                {
                    if (aButtonContent != "Payment" && info.OrderType == Ref_Order_Type.TakeOut)
                    {
                        UpdateOrderDetailsWithStatus(Ref_Order_Status.NotPaid, info);
                    }
                    if (created != DalConst.KEY_UNDEFINED)
                    {
                        PrintOrder(aButtonContent, info);
                    }
                    info.RerenderHandler?.Invoke(info.OrderType, info.CurrentOrderDetails);
                }

                return created;
            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex);
                info.BackToDashboard?.Invoke(info.OrderType);

                return DalConst.KEY_UNDEFINED;
            }
        }



        public DAL_EN_Comments LoadItemComment(DAL_EN_Order_Item anOrderItem)
        {
            DAL_EN_Comments itemComment = new DAL_EN_Comments();
            using (DalHarness harness = new DalHarness())
            {
                itemComment.ThemeId.Value = DAL_EN_Order_Item.ThemeId;
                itemComment.ID_ENTITY.Value = anOrderItem.Key;
                FilterOption filter = new FilterOption() { Field = itemComment.ThemeId, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                List<FilterOption> option = new List<FilterOption>() { filter };
                harness.Read(itemComment, option);
            }

            return itemComment;
        }


        private string GenerateOrderItemId(DAL_EN_Order_Item item, DAL_EN_OrderDetails anOrderDetails)
        {
            if (item == null || anOrderDetails == null)
                return string.Empty;

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> subItems = harness.ReadEntities(new DAL_EN_Sub_Order_Item() { ParentKey = item.Key });
                List<DAL_EN_Sub_Menu> subMenus = new List<DAL_EN_Sub_Menu>();
                foreach (DalEntity enSubItem in subItems)
                {
                    DAL_EN_Sub_Order_Item subItem = enSubItem as DAL_EN_Sub_Order_Item;
                    DAL_EN_Sub_Menu subMenu = new DAL_EN_Sub_Menu();
                    subMenu.Key = subItem.ID_SUB_MENU.Value;
                    harness.Read(subMenu);
                    if (anOrderDetails.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Delievery)
                    {
                        //update sub item price for delivery
                    }
                    subMenus.Add(subMenu);
                }

                DAL_EN_Comments comment = LoadItemComment(item);

                return OrderedItem.GetOrderedItemId(item.ID_MENU.Value, subMenus, comment);
            }
        }

        public void DoUpdateOrder(CreateOrderInfo info)
        {
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> enOrderItems = harness.ReadEntities(new DAL_EN_Order_Item() { ParentKey = info.CurrentOrderDetails.Key });
                Dictionary<string, DAL_EN_Order_Item> OrderItemsLookup = enOrderItems.ToDictionary(x => GenerateOrderItemId(x as DAL_EN_Order_Item, info.CurrentOrderDetails), x => x as DAL_EN_Order_Item);
                List<OrderedItem> addedItems = new List<OrderedItem>();
                List<OrderedItem> voidItems = new List<OrderedItem>();
                if (info.OrderedItems.Count > 0)
                {
                    foreach (OrderedItem item in info.OrderedItems.Values)
                    {
                        OrderedItem addedItem = item.Clone();
                        DAL_EN_Order_Item itemOld = null;
                        if (OrderItemsLookup.TryGetValue(addedItem.OrderItemId, out itemOld))
                        {
                            if (itemOld.QUANTITY.Value != addedItem.Count)
                            {
                                if (itemOld.QUANTITY.Value > addedItem.Count)
                                {
                                    //void item
                                    itemOld.QUANTITY.Value -= (int)addedItem.Count;
                                    OrderedItem voidItem = item.Clone();
                                    voidItem.Count = itemOld.QUANTITY.Value;

                                    voidItems.Add(voidItem);
                                }
                                else
                                {
                                    //adding
                                    addedItem.Count -= itemOld.QUANTITY.Value;
                                    addedItems.Add(addedItem);
                                }
                            }
                        }
                        else
                        {
                            addedItems.Add(addedItem);
                        }
                    }
                }
                else
                {
                    foreach (DAL_EN_Order_Item item in OrderItemsLookup.Values)
                    {
                        DalEntity menu = harness.Read(new DAL_EN_Menu() { Key = item.ID_MENU.Value });
                        OrderedItem orItem = new OrderedItem(info.ODList, (DAL_EN_Menu)menu);
                        voidItems.Add(orItem);
                    }
                }

                if (info.ScheduledOrder == null)
                {
                    if (info.OrderedItems.Count > 0 && ((addedItems.Count > 0 || voidItems.Count > 0)))
                    {
                        CustomCustomerPrintOrder(GetOrderedItemsCloned(info.OrderedItems).Values.ToList(), info.CurrentOrderDetails);
                    }

                    CustomCookPrintOrder(addedItems, info.CurrentOrderDetails, info.CurrentComment);
                    DAL_EN_OrderDetails voidItemOrder = info.CurrentOrderDetails.Clone() as DAL_EN_OrderDetails;
                    voidItemOrder.STATUS.Value = (int)Ref_Order_Status.Void;
                    CustomCookPrintOrder(voidItems, voidItemOrder, info.CurrentComment);
                }
            }

            if (info.CurrentComment != null && info.CurrentComment.MESSAGE.IsChanged)
            {
                UpdateComments(info.CurrentComment, info.CurrentOrderDetails);
                CustomCookPrintOrder(info.OrderedItems.Values.ToList(), info.CurrentOrderDetails, info.CurrentComment);
            }

            InsertOrderItems(info.CurrentOrderDetails, info.OrderedItems);
            UpdateOrderDetails(info);
        }
    }
}
