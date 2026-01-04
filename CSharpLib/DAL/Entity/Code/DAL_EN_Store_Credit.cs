using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Store_Credit : DalEntity
{
public DAL_EN_Store_Credit() : base("Store_Credit")
{
}

static DAL_EN_Store_Credit()
{
DalHarness.RegisterTheme("Store_Credit", new DAL_EN_Store_Credit());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_USER = new DalField_Integer("ID_USER");
	Fields.Add("ID_USER", fldID_USER);
	ID_USER = fldID_USER;
	ID_USER.ParentTableName = "Users";
	ID_USER.ParentValueColumn = "CONTACT";

	DalField_Integer fldID_OrderDetails = new DalField_Integer("ID_OrderDetails");
	Fields.Add("ID_OrderDetails", fldID_OrderDetails);
	ID_OrderDetails = fldID_OrderDetails;
	ID_OrderDetails.ParentTableName = "OrderDetails";

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;
	ID_Store.ParentTableName = "Store";

	DalField_Integer fldID_RESTRICTION = new DalField_Integer("ID_RESTRICTION");
	Fields.Add("ID_RESTRICTION", fldID_RESTRICTION);
	ID_RESTRICTION = fldID_RESTRICTION;

	DalField_Float fldAMOUNT = new DalField_Float("AMOUNT");
	Fields.Add("AMOUNT", fldAMOUNT);
	AMOUNT = fldAMOUNT;

	DalField_DateTime fldISSUE_DATE = new DalField_DateTime("ISSUE_DATE");
	Fields.Add("ISSUE_DATE", fldISSUE_DATE);
	ISSUE_DATE = fldISSUE_DATE;

	DalField_DateTime fldEXPIRY_DATE = new DalField_DateTime("EXPIRY_DATE");
	Fields.Add("EXPIRY_DATE", fldEXPIRY_DATE);
	EXPIRY_DATE = fldEXPIRY_DATE;

	DalField_String fldComments = new DalField_String("Comments", string.Empty);
	Fields.Add("Comments", fldComments);
	Comments = fldComments;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_USER { get; set; }

public DalField_Integer ID_OrderDetails { get; set; }

public DalField_Integer ID_Store { get; set; }

public DalField_Integer ID_RESTRICTION { get; set; }

public DalField_Float AMOUNT { get; set; }

public DalField_DateTime ISSUE_DATE { get; set; }

public DalField_DateTime EXPIRY_DATE { get; set; }

public DalField_String Comments { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Store_Credit();
}
}
}

