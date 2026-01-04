using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;

namespace M3.Store
{
    public class Store_Manager
    {
        private static Dictionary<string, DAL_EN_Store> s_stores = new Dictionary<string, DAL_EN_Store>();

        public static void Initialize()
        {
            using (DalHarness harness = new DalHarness())
            {
                var stores = harness.ReadEntities(new DAL_EN_Store());
                foreach (var dalStore in stores)
                {
                    DAL_EN_Store store = dalStore as DAL_EN_Store;
                    s_stores[store.ID_Store.Value] = store;
                }
            }
        }

        public static List<DAL_EN_Store> GetAllStores()
        {
            return new List<DAL_EN_Store>(s_stores.Values);
        }

        public static DAL_EN_Store GetStore(string pureStoreId)
        {
            if (!string.IsNullOrWhiteSpace(pureStoreId) && s_stores.ContainsKey(pureStoreId))
            {
                return s_stores[pureStoreId];
            }

            return new DAL_EN_Store();
        }

        public static bool UpdateStore(DAL_EN_Store store)
        {
            using (DalHarness harness = new DalHarness())
            {
                return harness.Update(store);
            }
        }

        public List<DAL_EN_StoreHours> GetWorkHours(string storeId)
        {
            List<DAL_EN_StoreHours> result = new List<DAL_EN_StoreHours>();

            DAL_EN_Store store = GetStore(storeId);
            if (store.Key == DalConst.KEY_UNDEFINED)
                return result;

            using (DalHarness harness = new DalHarness())
            {
                var hours = harness.ReadEntities(new DAL_EN_StoreHours() { ParentKey = store.Key });
                result.AddRange(hours.ConvertAll<DAL_EN_StoreHours>(h => h as DAL_EN_StoreHours));
            }

            return result;
        }

        public DAL_EN_StoreHours GetWorkHoursByDayOfWeek(DayOfWeek dayOfWeek, string storeId)
        {
            var workHours = GetWorkHours(storeId);

            return workHours.FirstOrDefault(h => h.DayOfWeek.Value == (int)dayOfWeek);
        }


        public List<DAL_EN_Holidays> GetStoreHolidays(string storeId)
        {
            List<DAL_EN_Holidays> result = new List<DAL_EN_Holidays>();
            DAL_EN_Store store = GetStore(storeId);
            if (store.Key == DalConst.KEY_UNDEFINED)
                return result;

            using (DalHarness harness = new DalHarness())
            {
                var holidays = harness.ReadEntities(new DAL_EN_Holidays() { ParentKey = store.Key });
                result.AddRange(holidays.ConvertAll<DAL_EN_Holidays>(h => h as DAL_EN_Holidays));
            }

            return result;
        }

        public DAL_EN_BlackList FindBlackList(string contact)
        {
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_BlackList blackList = new DAL_EN_BlackList();
                FilterOption contactField = new FilterOption() { Field = blackList.Contact.Clone(), OPBefore = FieldOperator.Equal, Operator = FieldOperator.Equal };
                contactField.Field.ValueAsString = contact;

                var result = harness.ReadEntities(blackList, new List<FilterOption>() { contactField });

                return result.FirstOrDefault() as DAL_EN_BlackList;
            }
        }
    }
}
