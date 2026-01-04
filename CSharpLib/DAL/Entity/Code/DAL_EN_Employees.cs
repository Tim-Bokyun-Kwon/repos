using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Employees : DalEntity
{
public DAL_EN_Employees() : base("Employees")
{
}

static DAL_EN_Employees()
{
DalHarness.RegisterTheme("Employees", new DAL_EN_Employees());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;
	ParentFieldName = "NAME";

	DalField_String fldSIN = new DalField_String("SIN", string.Empty);
	Fields.Add("SIN", fldSIN);
	SIN = fldSIN;

	DalField_String fldCONTACT = new DalField_String("CONTACT", string.Empty);
	Fields.Add("CONTACT", fldCONTACT);
	CONTACT = fldCONTACT;

	DalField_String fldEmailAddress = new DalField_String("EmailAddress", string.Empty);
	Fields.Add("EmailAddress", fldEmailAddress);
	EmailAddress = fldEmailAddress;

	DalField_String fldADDRESS = new DalField_String("ADDRESS", string.Empty);
	Fields.Add("ADDRESS", fldADDRESS);
	ADDRESS = fldADDRESS;

	DalField_Float fldTIP_RATE = new DalField_Float("TIP_RATE");
	Fields.Add("TIP_RATE", fldTIP_RATE);
	TIP_RATE = fldTIP_RATE;

	DalField_Float fldHOUR_RATE = new DalField_Float("HOUR_RATE");
	Fields.Add("HOUR_RATE", fldHOUR_RATE);
	HOUR_RATE = fldHOUR_RATE;

	DalField_Boolean fldIsActive = new DalField_Boolean("IsActive");
	Fields.Add("IsActive", fldIsActive);
	IsActive = fldIsActive;

}

public DalField_Integer PKEY { get; set; }

public DalField_String NAME { get; set; }

public DalField_String SIN { get; set; }

public DalField_String CONTACT { get; set; }

public DalField_String EmailAddress { get; set; }

public DalField_String ADDRESS { get; set; }

public DalField_Float TIP_RATE { get; set; }

public DalField_Float HOUR_RATE { get; set; }

public DalField_Boolean IsActive { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Employees();
}
}
}

