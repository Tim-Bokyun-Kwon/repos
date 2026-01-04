using M3.Dal.Entity;

namespace M3.Rendering.Ordering
{
    public class SalesControl
    {
        private const int Initial_Value = 0;

        private string m_inputCode;
        private int m_code;
        private int m_currentCount;

        public SalesControl(string code)
        {
            m_inputCode = code;
            if (string.IsNullOrWhiteSpace(m_inputCode) || !int.TryParse(m_inputCode, out m_code))
            {
                m_code = int.MaxValue - 1;
            }
            m_currentCount = Initial_Value;
        }

        public bool CanProceed(DAL_EN_OrderDetails od)
        {
            if (od == null || m_code == 0)
                return true;

            bool isHallOrTakeout = od.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.Hall || od.ID_ORDER_TYPE.Value == (int)Ref_Order_Type.TakeOut;
            if (!isHallOrTakeout || m_currentCount < m_code)
            {
                if (isHallOrTakeout)
                {
                    m_currentCount++;
                }

                return true;
            }

            if (m_currentCount == m_code)
            {
                m_currentCount = Initial_Value;
            }

            return false;
        }
    }
}
