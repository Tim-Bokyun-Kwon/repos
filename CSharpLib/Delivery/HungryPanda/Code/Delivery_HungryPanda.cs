using M3.Delivery.Base;

namespace M3.Devlivery.HungryPanda
{
  public class Delivery_HungryPanda : DeliveryBase
  {
    public const int CONST_TYPE_VALUE = 3;
    public override string ID => "HungryPanda";

    public override int TypeValue => CONST_TYPE_VALUE;

    public override DeliveryBase Clone()
    {
      return new Delivery_HungryPanda() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
    }
  }
}
