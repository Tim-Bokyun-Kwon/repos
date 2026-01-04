using M3.Delivery.Base;

namespace M3.Devlivery.HungryPanda
{
  public class Delivery_DoorDash : DeliveryBase
  {
    public const int CONST_TYPE_VALUE = 4;
    public override string ID => "DoorDash";

    public override int TypeValue => CONST_TYPE_VALUE;

    public override DeliveryBase Clone()
    {
      return new Delivery_DoorDash() { DeliveryNumber = this.DeliveryNumber, m_comissionRate = this.m_comissionRate };
    }
  }
}
