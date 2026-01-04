using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Gift_Card : DalEntity
{
public DAL_EN_Gift_Card() : base("Gift_Card")
{
}

static DAL_EN_Gift_Card()
{
DalHarness.RegisterTheme("Gift_Card", new DAL_EN_Gift_Card());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_USER = new DalField_Integer("ID_USER");
	Fields.Add("ID_USER", fldID_USER);
	ID_USER = fldID_USER;

	DalField_String fldCODE = new DalField_String("CODE", string.Empty);
	Fields.Add("CODE", fldCODE);
	CODE = fldCODE;

	DalField_Integer fldID_RESTRICTION = new DalField_Integer("ID_RESTRICTION");
	Fields.Add("ID_RESTRICTION", fldID_RESTRICTION);
	ID_RESTRICTION = fldID_RESTRICTION;

	DalField_Float fldVALUE = new DalField_Float("VALUE");
	Fields.Add("VALUE", fldVALUE);
	VALUE = fldVALUE;

	DalField_DateTime fldISSUE_DATE = new DalField_DateTime("ISSUE_DATE");
	Fields.Add("ISSUE_DATE", fldISSUE_DATE);
	ISSUE_DATE = fldISSUE_DATE;

	DalField_DateTime fldEXPIRY_DATE = new DalField_DateTime("EXPIRY_DATE");
	Fields.Add("EXPIRY_DATE", fldEXPIRY_DATE);
	EXPIRY_DATE = fldEXPIRY_DATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_USER { get; set; }

public DalField_String CODE { get; set; }

public DalField_Integer ID_RESTRICTION { get; set; }

public DalField_Float VALUE { get; set; }

public DalField_DateTime ISSUE_DATE { get; set; }

public DalField_DateTime EXPIRY_DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Gift_Card();
}
}
}

