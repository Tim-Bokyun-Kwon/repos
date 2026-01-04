using M3.Delivery.Base;

namespace M3.Uber
{
  public class Delivery_Uber : DeliveryBase
  {
    public const int CONST_TYPE_VALUE = 1;
    public override string ID => "Uber";

    public override int TypeValue => CONST_TYPE_VALUE;

    public override DeliveryBase Clone()
    {
      return new Delivery_Uber() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
    }
  }
}
