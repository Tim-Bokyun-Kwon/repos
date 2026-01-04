using M3.API.M3P.Auth;
using M3.API.Notification;
using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Ordering.StoreCredit;
using M3.Store;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace M3.API.Menu
{
    [Route("API/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private const int HOME_CATEGORY = -1;

        private DAL_EN_Store FindStore(string storeId)
        {
            var storeIdDescripted = EncryptionHelper.Decrypt(storeId);
            var storeEntity = Store_Manager.GetStore(storeIdDescripted);

            return storeEntity;
        }

        [HttpGet]
        public ActionResult Get(int aCategory, string storeId)
        {
            if (aCategory == HOME_CATEGORY || string.IsNullOrEmpty(storeId))
            {
                //retun nothing for now

                return Ok();
            }

            var store = FindStore(storeId);

            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Menu catMenu = new DAL_EN_Menu();

                List<FilterOption> filters = new List<FilterOption>();
                FilterOption isActive = new FilterOption() { Field = catMenu.IsActive.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                isActive.Field.ValueAsString = "true";
                filters.Add(isActive);

                FilterOption catMenuFilter = new FilterOption() { Field = catMenu.ID_CAT.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                catMenuFilter.Field.ValueAsString = aCategory.ToString();
                filters.Add(catMenuFilter);

                FilterOption storeFilter = new FilterOption() { Field = catMenu.ID_Store.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                storeFilter.Field.ValueAsString = store.Key.ToString();
                filters.Add(storeFilter);

                List<DalEntity> menuItems = harness.ReadEntities(catMenu, filters);

                List<MenuItemInfo> result = new List<MenuItemInfo>();
                foreach (DalEntity m in menuItems)
                {
                    DAL_EN_Menu menu = m as DAL_EN_Menu;
                    if (StoreCreditManager.IsStoreCreditCategory(menu.ID_CAT.Value))
                    {
                        var subMenus = harness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = menu.Key });

                        if (subMenus.Count(s => s is DAL_EN_Sub_Menu sub && sub.IsActive.Value) != 1)
                        {
                            if (!StoreCreditManager.STORE_CREDIT_INVALID_MENU.ContainsKey(store.Key))
                            {
                                StoreCreditManager.STORE_CREDIT_INVALID_MENU[store.Key] = new HashSet<int>();
                            }

                            if (!StoreCreditManager.STORE_CREDIT_INVALID_MENU[store.Key].Contains(menu.Key))
                            {
                                M3.API.Notification.Notification notification = new M3.API.Notification.Notification();
                                NotificationInfo notificationInfo = new NotificationInfo();
                                notificationInfo.Message = $"The store credit menu ({menu.NAME.Value}) has invalid sub menu.";
                                notificationInfo.EmailAddress = M3.SystemSettings.POSSettings.AdminEmail;
                                notificationInfo.NotificationType = Notification.Notification.NotificationType.Email;
                                notification.SendNotification(notificationInfo);

                                StoreCreditManager.STORE_CREDIT_INVALID_MENU[store.Key].Add(menu.Key);
                            }

                            continue;
                        }

                        DAL_EN_Sub_Menu subMenu = subMenus.FirstOrDefault() as DAL_EN_Sub_Menu;
                        if (subMenu != null && subMenu.Key != DalConst.KEY_UNDEFINED)
                        {
                            menu.DESCRIPTION.Value = subMenu.NAME.Value;
                        }
                    }
                    MenuItemInfo info = new MenuItemInfo();
                    info.Category = menu.ID_CAT.Value;
                    info.Menu = menu.ToJson();
                    result.Add(info);
                }

                return new JsonResult(result);
            }
        }


        [HttpGet]
        [Route("GetStoreCreditCategory")]
        public ActionResult GetStoreCreditCategory(string storeId)
        {
            return Ok(StoreCreditManager.GetStoreCreditCategory());
        }


        [HttpGet]
        [Route("GetSubMenuItems")]
        public ActionResult GetSubMenuItems(int aMenuKey, string storeId)
        {
            DAL_EN_Store store = FindStore(storeId);
            if (aMenuKey == DalConst.KEY_UNDEFINED || string.IsNullOrEmpty(storeId) || store.Key == DalConst.KEY_UNDEFINED)
                return BadRequest("Invalid Key");

            List<object> result = new List<object>();

            DAL_EN_Sub_Menu subMenu = new DAL_EN_Sub_Menu();
            subMenu.ParentKey = aMenuKey;
            List<FilterOption> filters = new List<FilterOption>();
            FilterOption isActive = new FilterOption() { Field = subMenu.IsActive.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            isActive.Field.ValueAsString = "true";
            filters.Add(isActive);

            FilterOption storeOption = new FilterOption() { Field = subMenu.ID_Store.Clone(), OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
            storeOption.Field.ValueAsString = store.Key.ToString();
            filters.Add(storeOption);

            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> subItems = harness.ReadEntities(subMenu, filters);
                foreach (DalEntity item in subItems)
                {
                    result.Add(item.ToJson());
                }
            }

            return new JsonResult(result);
        }



        [HttpGet]
        [Route("MenuOption")]
        public ActionResult MenuOption(int menuKey)
        {
            List<object> result = new List<object>();
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> menuOptions = harness.ReadEntities(new DAL_EN_Sub_Menu() { ParentKey = menuKey });
                result.AddRange(menuOptions.ConvertAll(x => x.ToJson()));
            }

            return new JsonResult(result);
        }

        [HttpGet]
        [Route("GetMenuCategory")]
        public ActionResult GetMenuCategory()
        {
            List<object> result = new List<object>();
            using (DalHarness harness = new DalHarness())
            {
                List<DalEntity> cats = harness.ReadEntities(new DAL_EN_MenuCategory());
                result.AddRange(cats.ConvertAll(x => x.ToJson()));
            }

            return new JsonResult(result);
        }
    }
}
