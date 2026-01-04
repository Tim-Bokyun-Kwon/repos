using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Delivery_Price : DalEntity
{
public DAL_EN_Delivery_Price() : base("Delivery_Price")
{
}

static DAL_EN_Delivery_Price()
{
DalHarness.RegisterTheme("Delivery_Price", new DAL_EN_Delivery_Price());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_Menu = new DalField_Integer("ID_Menu");
	Fields.Add("ID_Menu", fldID_Menu);
	ID_Menu = fldID_Menu;
	ParentFieldName = "ID_Menu";

	DalField_Integer fldDeliveryType = new DalField_Integer("DeliveryType");
	Fields.Add("DeliveryType", fldDeliveryType);
	DeliveryType = fldDeliveryType;

	DalField_Float fldPRICE = new DalField_Float("PRICE");
			fldPRICE.IsVisible = true;
	Fields.Add("PRICE", fldPRICE);
	PRICE = fldPRICE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_Menu { get; set; }

public DalField_Integer DeliveryType { get; set; }

public DalField_Float PRICE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Delivery_Price();
}
}
}

