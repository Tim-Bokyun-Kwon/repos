using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering;
using M3.Rendering.Ordering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.WCF.ProcessOnlineRequests
{
    public class BLP_ProcessRequestedOrder
    {

        public BLP_ProcessRequestedOrder()
        {
        }


        private OrderedItem GenOrderedItem(OrderDetailInfo anInfo, OD_List OrderList)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Menu menu = new DAL_EN_Menu() { Key = anInfo.MenuKey };
                harness.Read(menu);
                OrderedItem item = new OrderedItem(OrderList, menu);
                item.Count = anInfo.Count;
                List<DAL_EN_Sub_Menu> subMenus = new List<DAL_EN_Sub_Menu>();
                foreach (int submenuKey in anInfo.SubMenuKeys)
                {
                    DAL_EN_Sub_Menu subMenu = new DAL_EN_Sub_Menu() { Key = submenuKey };
                    harness.Read(subMenu);
                    subMenus.Add(subMenu);
                }
                item.UpdateSubMenus(subMenus);
                DAL_EN_Comments comment = new DAL_EN_Comments();
                comment.ThemeId.Value = DAL_EN_Order_Item.ThemeId;
                comment.MESSAGE.Value = anInfo.Comment;
                item.UpdateComment(comment);

                return item;
            }
        }

        private DAL_EN_OrderDetails GetCurrentOrderDetail(OnlineOrderInfo anOrderInfo)
        {
            DAL_EN_OrderDetails CurrentOrderDetails = new DAL_EN_OrderDetails();
            CurrentOrderDetails.DATE.Value = anOrderInfo.Date;
            CurrentOrderDetails.AMOUNT.Value = anOrderInfo.PayInfo.Amount;
            CurrentOrderDetails.TAX.Value = anOrderInfo.PayInfo.Tax;
            CurrentOrderDetails.TOTAL_AMOUNT.Value = anOrderInfo.PayInfo.Total;
            CurrentOrderDetails.ID_USER.Value = anOrderInfo.UserKey;

            return CurrentOrderDetails;
        }

        private CreateOrderInfo GenCreateInfo(OnlineOrderInfo anOrderInfo)
        {
            CreateOrderInfo info = new CreateOrderInfo();
            info.Status = anOrderInfo.Order_Status;
            info.SelectedDelivery = null;
            info.OrderNumberDate = anOrderInfo.Date;
            info.OrderType = Ref_Order_Type.Online;
            info.PaymentInfo = anOrderInfo.PayInfo;

            return info;
        }


        private List<DAL_EN_Sub_Menu> GetSubMenus(OrderDetailInfo detailinfo, DalHarness aHarness)
        {
            List<DAL_EN_Sub_Menu> subMenus = new List<DAL_EN_Sub_Menu>();
            if (detailinfo.SubMenuKeys != null && detailinfo.SubMenuKeys.Length > 0)
            {
                foreach (int subMenuKey in detailinfo.SubMenuKeys)
                {
                    DAL_EN_Sub_Menu submenu = new DAL_EN_Sub_Menu() { Key = subMenuKey };
                    aHarness.Read(submenu);
                    subMenus.Add(submenu);
                }
            }

            return subMenus;
        }

        private Dictionary<string, OrderedItem> GetOrdereditems(OnlineOrderInfo anOrderInfo)
        {
            Dictionary<string, OrderedItem> orderedItems = new Dictionary<string, OrderedItem>();

            using (DalHarness harness = new DalHarness())
            {
                //read online price

                foreach (OrderDetailInfo detailinfo in anOrderInfo.OrderDetails)
                {
                    DAL_EN_Menu menu = new DAL_EN_Menu() { Key = detailinfo.MenuKey };
                    harness.Read(menu);

                    //overide price with online price

                    OrderedItem item = new OrderedItem(null, menu);
                    item.Count = detailinfo.Count;
                    List<DAL_EN_Sub_Menu> subMenus = GetSubMenus(detailinfo, harness);
                    item.UpdateSubMenus(subMenus);

                    if (!string.IsNullOrEmpty(detailinfo.Comment))
                    {
                        item.MenuComment = new DAL_EN_Comments();
                        item.MenuComment.ThemeId.Value = DAL_EN_Order_Item.ThemeId;
                        item.MenuComment.MESSAGE.Value = detailinfo.Comment;
                    }


                    orderedItems[item.GetId()] = item;
                }
            }

            return orderedItems;
        }

        public int ProcessOrder(OnlineOrderInfo anOrderInfo)
        {
            try
            {
                CreateOrderInfo info = GenCreateInfo(anOrderInfo);
                DAL_EN_OrderDetails CurrentOrderDetails = GetCurrentOrderDetail(anOrderInfo);
                info.CurrentOrderDetails = CurrentOrderDetails;
                info.OrderedItems = GetOrdereditems(anOrderInfo);

                BLP_ProcessOrderDetails blp = new BLP_ProcessOrderDetails();
                return blp.PlaceOrder(OD_List.BTN_PLACE_ORDER, info);
            }
            catch (Exception e)
            {
                return DalConst.KEY_UNDEFINED;
            }
        }
    }
}
