using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;

namespace M3.Ordering.StoreCredit
{
    public class StoreCreditManager
    {
        public const int STORE_CREDIT_MENU_CATEGORY = 1000;
        public const string STORE_CREDIT_DESC = "Store Credit";

        public static Dictionary<int, HashSet<int>> STORE_CREDIT_INVALID_MENU; //key is storeId and value is menuKey
        static StoreCreditManager()
        {
            STORE_CREDIT_INVALID_MENU = new Dictionary<int, HashSet<int>>();
        }

        private static int s_storeCreditMenuCategory = DalConst.KEY_UNDEFINED;

        public static void RegisterStoreCreditMenuCategory()
        {
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_MenuCategory cat = new DAL_EN_MenuCategory();
                    FilterOption catOption = new FilterOption() { Field = cat.CAT_ID.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                    catOption.Field.ValueAsString = STORE_CREDIT_MENU_CATEGORY.ToString();
                    var result = harness.Read(cat, new List<FilterOption>() { catOption });
                    if (result.Key == DalConst.KEY_UNDEFINED)
                    {
                        cat.CAT_ID.Value = STORE_CREDIT_MENU_CATEGORY;
                        cat.CAT_DESC.Value = STORE_CREDIT_DESC;
                        harness.Insert(cat);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e, true);
            }
        }

        public static void RegisterStoreCredit()
        {
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    DAL_EN_MenuCategory cat = new DAL_EN_MenuCategory();
                    FilterOption catOption = new FilterOption() { Field = cat.CAT_ID.Clone(), Operator = FieldOperator.Equal, OPBefore = FieldOperator.And };
                    catOption.Field.ValueAsString = STORE_CREDIT_MENU_CATEGORY.ToString();
                    var result = harness.Read(cat, new List<FilterOption>() { catOption });
                    if (result.Key == DalConst.KEY_UNDEFINED)
                    {
                        cat.CAT_ID.Value = STORE_CREDIT_MENU_CATEGORY;
                        cat.CAT_DESC.Value = STORE_CREDIT_DESC;
                        harness.Insert(cat);

                        s_storeCreditMenuCategory = cat.Key;
                    }
                    else
                    {
                        s_storeCreditMenuCategory = result.Key;
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogError(e);
            }
        }

        public static bool HasStoreCreditOrder(int orderDetailsKey)
        {
            using (DalHarness harness = new DalHarness())
            {
                string query = $"select OrderDetails.* from OrderDetails\r\ninner join Order_Item on Order_Item.ID_ORDER = OrderDetails.PKEY\r\ninner join Menu on Order_Item.ID_MENU = Menu.PKEY\r\ninner join MenuCategory on Menu.ID_CAT = MenuCategory.PKEY\r\nwhere MenuCategory.CAT_ID = {STORE_CREDIT_MENU_CATEGORY} and OrderDetails.PKEY = {orderDetailsKey}\r\n";
                var result = harness.Execute(query);
                return result.Rows.Count > 0;
            }
        }

        public static bool IsStoreCreditCategory(int catkey)
        {
            return catkey == s_storeCreditMenuCategory;
        }

        public static int GetStoreCreditCategory()
        {
            return s_storeCreditMenuCategory;
        }
    }
}
