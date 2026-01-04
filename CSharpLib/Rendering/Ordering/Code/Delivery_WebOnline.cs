using M3.Delivery.Base;
using System;
using System.Windows;

namespace M3.Devlivery.WebOnline
{
    public class Delivery_WebOnline : DeliveryBase
    {
        public delegate void OnlineOrderServiceActiveChangedHandler(object sender, EventArgs e);

        public static event OnlineOrderServiceActiveChangedHandler OnlineOrderServiceActiveChanged;

        private static bool m_onlineOrderServiceActive = true;
        public static bool OnlineOrderServiceActive
        {
            get
            {
                return m_onlineOrderServiceActive;
            }
            set
            {
                if (m_onlineOrderServiceActive != value)
                {
                    m_onlineOrderServiceActive = value;
                    OnlineOrderServiceActiveChanged?.Invoke(null, new EventArgs());
                }
            }
        }

        public const int CONST_TYPE_VALUE = 100;
        public override string ID => "Web_Online";

        public override int TypeValue => CONST_TYPE_VALUE;

        public override DeliveryBase Clone()
        {
            return new Delivery_WebOnline() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
        }
    }
}
