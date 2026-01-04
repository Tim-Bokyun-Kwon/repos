using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Discount_Type : DalEntity
{
public DAL_EN_Discount_Type() : base("Discount_Type")
{
}

static DAL_EN_Discount_Type()
{
DalHarness.RegisterTheme("Discount_Type", new DAL_EN_Discount_Type());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID = new DalField_Integer("ID");
	Fields.Add("ID", fldID);
	ID = fldID;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_Float fldRATE = new DalField_Float("RATE");
	Fields.Add("RATE", fldRATE);
	RATE = fldRATE;

	DalField_Integer fldID_RESTRICTION = new DalField_Integer("ID_RESTRICTION");
	Fields.Add("ID_RESTRICTION", fldID_RESTRICTION);
	ID_RESTRICTION = fldID_RESTRICTION;

	DalField_Boolean fldIsOnlyForEmployee = new DalField_Boolean("IsOnlyForEmployee");
	Fields.Add("IsOnlyForEmployee", fldIsOnlyForEmployee);
	IsOnlyForEmployee = fldIsOnlyForEmployee;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID { get; set; }

public DalField_String NAME { get; set; }

public DalField_Float RATE { get; set; }

public DalField_Integer ID_RESTRICTION { get; set; }

public DalField_Boolean IsOnlyForEmployee { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Discount_Type();
}
}
}

