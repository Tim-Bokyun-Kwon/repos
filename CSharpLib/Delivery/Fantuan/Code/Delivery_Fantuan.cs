using M3.Delivery.Base;

namespace M3.Delivery.Fantuan
{
  public class Delivery_Fantuan : DeliveryBase
  {
    public const int CONST_TYPE_VALUE = 2;
    public override string ID => "Fantuan";

    public override int TypeValue => CONST_TYPE_VALUE;

    public override DeliveryBase Clone()
    {
      return new Delivery_Fantuan() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
    }
  }
}
