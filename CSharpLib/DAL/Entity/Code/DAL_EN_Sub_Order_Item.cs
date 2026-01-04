using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Sub_Order_Item : DalEntity
{
public DAL_EN_Sub_Order_Item() : base("Sub_Order_Item")
{
}

static DAL_EN_Sub_Order_Item()
{
DalHarness.RegisterTheme("Sub_Order_Item", new DAL_EN_Sub_Order_Item());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_ORDER_ITEM = new DalField_Integer("ID_ORDER_ITEM");
	Fields.Add("ID_ORDER_ITEM", fldID_ORDER_ITEM);
	ID_ORDER_ITEM = fldID_ORDER_ITEM;
	ParentFieldName = "ID_ORDER_ITEM";

	DalField_Integer fldID_SUB_MENU = new DalField_Integer("ID_SUB_MENU");
	Fields.Add("ID_SUB_MENU", fldID_SUB_MENU);
	ID_SUB_MENU = fldID_SUB_MENU;

	DalField_Integer fldID_PRINTER_LOCATION = new DalField_Integer("ID_PRINTER_LOCATION");
	Fields.Add("ID_PRINTER_LOCATION", fldID_PRINTER_LOCATION);
	ID_PRINTER_LOCATION = fldID_PRINTER_LOCATION;

	DalField_Integer fldQUANTITY = new DalField_Integer("QUANTITY");
	Fields.Add("QUANTITY", fldQUANTITY);
	QUANTITY = fldQUANTITY;

	DalField_String fldNOTE = new DalField_String("NOTE", string.Empty);
	Fields.Add("NOTE", fldNOTE);
	NOTE = fldNOTE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ORDER_ITEM { get; set; }

public DalField_Integer ID_SUB_MENU { get; set; }

public DalField_Integer ID_PRINTER_LOCATION { get; set; }

public DalField_Integer QUANTITY { get; set; }

public DalField_String NOTE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Sub_Order_Item();
}
}
}

