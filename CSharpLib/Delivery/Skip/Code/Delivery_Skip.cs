using M3.Delivery.Base;

namespace M3.Delivery.Skip
{
  public class Delivery_Skip : DeliveryBase
  {
    public const int CONST_TYPE_VALUE = 0;
    public override string ID => "Skip";

    public override int TypeValue => CONST_TYPE_VALUE;

    public override DeliveryBase Clone()
    {
      return new Delivery_Skip() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
    }
  }
}
