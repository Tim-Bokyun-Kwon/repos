using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Delivery_Price_Sub : DalEntity
{
public DAL_EN_Delivery_Price_Sub() : base("Delivery_Price_Sub")
{
}

static DAL_EN_Delivery_Price_Sub()
{
DalHarness.RegisterTheme("Delivery_Price_Sub", new DAL_EN_Delivery_Price_Sub());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_Sub_Menu = new DalField_Integer("ID_Sub_Menu");
	Fields.Add("ID_Sub_Menu", fldID_Sub_Menu);
	ID_Sub_Menu = fldID_Sub_Menu;
	ParentFieldName = "ID_Sub_Menu";

	DalField_Integer fldDeliveryType = new DalField_Integer("DeliveryType");
	Fields.Add("DeliveryType", fldDeliveryType);
	DeliveryType = fldDeliveryType;

	DalField_Float fldPRICE = new DalField_Float("PRICE");
	Fields.Add("PRICE", fldPRICE);
	PRICE = fldPRICE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_Sub_Menu { get; set; }

public DalField_Integer DeliveryType { get; set; }

public DalField_Float PRICE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Delivery_Price_Sub();
}
}
}

