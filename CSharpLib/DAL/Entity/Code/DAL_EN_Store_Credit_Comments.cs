using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Store_Credit_Comments : DalEntity
{
public DAL_EN_Store_Credit_Comments() : base("Store_Credit_Comments")
{
}

static DAL_EN_Store_Credit_Comments()
{
DalHarness.RegisterTheme("Store_Credit_Comments", new DAL_EN_Store_Credit_Comments());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_StoreCredit = new DalField_Integer("ID_StoreCredit");
	Fields.Add("ID_StoreCredit", fldID_StoreCredit);
	ID_StoreCredit = fldID_StoreCredit;
	ID_StoreCredit.ParentTableName = "Store_Credit";

	DalField_String fldComments = new DalField_String("Comments", string.Empty);
	Fields.Add("Comments", fldComments);
	Comments = fldComments;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_StoreCredit { get; set; }

public DalField_String Comments { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Store_Credit_Comments();
}
}
}

