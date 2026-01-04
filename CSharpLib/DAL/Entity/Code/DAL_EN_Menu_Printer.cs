using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Menu_Printer : DalEntity
{
public DAL_EN_Menu_Printer() : base("Menu_Printer")
{
}

static DAL_EN_Menu_Printer()
{
DalHarness.RegisterTheme("Menu_Printer", new DAL_EN_Menu_Printer());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_MENU = new DalField_Integer("ID_MENU");
	Fields.Add("ID_MENU", fldID_MENU);
	ID_MENU = fldID_MENU;
	ParentFieldName = "ID_MENU";

	DalField_Integer fldID_PRINTER = new DalField_Integer("ID_PRINTER");
	Fields.Add("ID_PRINTER", fldID_PRINTER);
	ID_PRINTER = fldID_PRINTER;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_MENU { get; set; }

public DalField_Integer ID_PRINTER { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Menu_Printer();
}
}
}

