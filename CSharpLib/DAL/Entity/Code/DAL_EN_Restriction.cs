using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Restriction : DalEntity
{
public DAL_EN_Restriction() : base("Restriction")
{
}

static DAL_EN_Restriction()
{
DalHarness.RegisterTheme("Restriction", new DAL_EN_Restriction());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_TYPE = new DalField_Integer("ID_TYPE");
	Fields.Add("ID_TYPE", fldID_TYPE);
	ID_TYPE = fldID_TYPE;

	DalField_Float fldMIN_AMOUNT = new DalField_Float("MIN_AMOUNT");
	Fields.Add("MIN_AMOUNT", fldMIN_AMOUNT);
	MIN_AMOUNT = fldMIN_AMOUNT;

	DalField_Integer fldID_EMPLOYEE = new DalField_Integer("ID_EMPLOYEE");
	Fields.Add("ID_EMPLOYEE", fldID_EMPLOYEE);
	ID_EMPLOYEE = fldID_EMPLOYEE;

	DalField_String fldNOTE = new DalField_String("NOTE", string.Empty);
	Fields.Add("NOTE", fldNOTE);
	NOTE = fldNOTE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_TYPE { get; set; }

public DalField_Float MIN_AMOUNT { get; set; }

public DalField_Integer ID_EMPLOYEE { get; set; }

public DalField_String NOTE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Restriction();
}
}
}

