using M3.API.M3P.Payment;
using M3.Dal.Entity;
using M3.Dal.Harness;
using System.Collections.Generic;
using System.Globalization;

namespace M3.WebPayment
{
    public class WebPaymentManager
    {
        private static Dictionary<int, SquarePaymentInfo> s_stores;

        public static List<SquarePaymentInfo> GetAllStores()
        {
            return new List<SquarePaymentInfo>(s_stores.Values);
        }

        static WebPaymentManager()
        {
            s_stores = new Dictionary<int, SquarePaymentInfo>();
        }

        /// <summary>
        /// Initialize after setting up Operation Mode
        /// </summary>
        public static void Initialize()
        {
            using (DalHarness harness = new DalHarness())
            {
                var payments = harness.ReadEntities(new DAL_EN_SquareInfo());
                foreach (var payment in payments)
                {
                    DAL_EN_SquareInfo info = payment as DAL_EN_SquareInfo;
                    if (info.Environment.Value == (int)DalHarness.OPERATION_MODE)
                    {
                        s_stores[info.ID_Store.Value] = new SquarePaymentInfo()
                        {
                            AccessToken = info.AccessToken.Value,
                            ApplicationId = info.ApplicationId.Value,
                            LocationId = info.LocationId.Value,
                            ProcessEnvironment = info.Environment.Value == (int)OperationMode.Production ? Square.Environment.Production : Square.Environment.Sandbox
                        };
                    }
                }
            }
        }

        //public static void RegisterStorePaymentInfo(int storeKey, SquarePaymentInfo info)
        //{
        //    s_stores[storeKey] = info;
        //}

        public static SquarePaymentInfo GetPaymentInfo(int storeKey)
        {
            if (s_stores.ContainsKey(storeKey))
            {
                return s_stores[storeKey];
            }

            return new SquarePaymentInfo();
        }
    }
}
