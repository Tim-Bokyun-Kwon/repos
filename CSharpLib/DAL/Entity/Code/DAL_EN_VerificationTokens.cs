using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_VerificationTokens : DalEntity
{
public DAL_EN_VerificationTokens() : base("VerificationTokens")
{
}

static DAL_EN_VerificationTokens()
{
DalHarness.RegisterTheme("VerificationTokens", new DAL_EN_VerificationTokens());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldTheme_ID = new DalField_String("Theme_ID", string.Empty);
	Fields.Add("Theme_ID", fldTheme_ID);
	Theme_ID = fldTheme_ID;

	DalField_Integer fldID_USER = new DalField_Integer("ID_USER");
	Fields.Add("ID_USER", fldID_USER);
	ID_USER = fldID_USER;
	ID_USER.ParentTableName = "Users";
	ID_USER.ParentValueColumn = "CONTACT";

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;

	DalField_String fldToken = new DalField_String("Token", string.Empty);
	Fields.Add("Token", fldToken);
	Token = fldToken;

	DalField_DateTime fldEXPIRY_DATE = new DalField_DateTime("EXPIRY_DATE");
	Fields.Add("EXPIRY_DATE", fldEXPIRY_DATE);
	EXPIRY_DATE = fldEXPIRY_DATE;

	DalField_Boolean fldIsConsumed = new DalField_Boolean("IsConsumed");
	Fields.Add("IsConsumed", fldIsConsumed);
	IsConsumed = fldIsConsumed;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Theme_ID { get; set; }

public DalField_Integer ID_USER { get; set; }

public DalField_Integer ID_Store { get; set; }

public DalField_String Token { get; set; }

public DalField_DateTime EXPIRY_DATE { get; set; }

public DalField_Boolean IsConsumed { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_VerificationTokens();
}
}
}

