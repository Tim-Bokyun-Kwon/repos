using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Coupon : DalEntity
{
public DAL_EN_Coupon() : base("Coupon")
{
}

static DAL_EN_Coupon()
{
DalHarness.RegisterTheme("Coupon", new DAL_EN_Coupon());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_USER = new DalField_Integer("ID_USER");
	Fields.Add("ID_USER", fldID_USER);
	ID_USER = fldID_USER;

	DalField_Integer fldTYPE = new DalField_Integer("TYPE");
	Fields.Add("TYPE", fldTYPE);
	TYPE = fldTYPE;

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

	DalField_DateTime fldCLAIM_DATE = new DalField_DateTime("CLAIM_DATE");
	Fields.Add("CLAIM_DATE", fldCLAIM_DATE);
	CLAIM_DATE = fldCLAIM_DATE;

	DalField_Boolean fldISCLAIMED = new DalField_Boolean("ISCLAIMED");
	Fields.Add("ISCLAIMED", fldISCLAIMED);
	ISCLAIMED = fldISCLAIMED;

	DalField_Integer fldID_OrderDetails = new DalField_Integer("ID_OrderDetails");
	Fields.Add("ID_OrderDetails", fldID_OrderDetails);
	ID_OrderDetails = fldID_OrderDetails;
	ID_OrderDetails.ParentTableName = "OrderDetails";

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;
	ID_Store.ParentTableName = "Store";

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_USER { get; set; }

public DalField_Integer TYPE { get; set; }

public DalField_String CODE { get; set; }

public DalField_Integer ID_RESTRICTION { get; set; }

public DalField_Float VALUE { get; set; }

public DalField_DateTime ISSUE_DATE { get; set; }

public DalField_DateTime EXPIRY_DATE { get; set; }

public DalField_DateTime CLAIM_DATE { get; set; }

public DalField_Boolean ISCLAIMED { get; set; }

public DalField_Integer ID_OrderDetails { get; set; }

public DalField_Integer ID_Store { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Coupon();
}
}
}

