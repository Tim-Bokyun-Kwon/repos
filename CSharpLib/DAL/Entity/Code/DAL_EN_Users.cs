using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Users : DalEntity
{
public DAL_EN_Users() : base("Users")
{
}

static DAL_EN_Users()
{
DalHarness.RegisterTheme("Users", new DAL_EN_Users());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldCONTACT = new DalField_String("CONTACT", string.Empty);
	Fields.Add("CONTACT", fldCONTACT);
	CONTACT = fldCONTACT;

	DalField_String fldEMAIL = new DalField_String("EMAIL", string.Empty);
	Fields.Add("EMAIL", fldEMAIL);
	EMAIL = fldEMAIL;

	DalField_String fldFNAME = new DalField_String("FNAME", string.Empty);
	Fields.Add("FNAME", fldFNAME);
	FNAME = fldFNAME;

	DalField_String fldLNAME = new DalField_String("LNAME", string.Empty);
	Fields.Add("LNAME", fldLNAME);
	LNAME = fldLNAME;

	DalField_Boolean fldISCONSCENTPROMO = new DalField_Boolean("ISCONSCENTPROMO");
	Fields.Add("ISCONSCENTPROMO", fldISCONSCENTPROMO);
	ISCONSCENTPROMO = fldISCONSCENTPROMO;

	DalField_Float fldSTORE_CREDIT_BALANCE = new DalField_Float("STORE_CREDIT_BALANCE");
	Fields.Add("STORE_CREDIT_BALANCE", fldSTORE_CREDIT_BALANCE);
	STORE_CREDIT_BALANCE = fldSTORE_CREDIT_BALANCE;

	DalField_String fldPW = new DalField_String("PW", string.Empty);
	Fields.Add("PW", fldPW);
	PW = fldPW;

	DalField_String fldToken = new DalField_String("Token", string.Empty);
	Fields.Add("Token", fldToken);
	Token = fldToken;

	DalField_DateTime fldTokenExpiryDate = new DalField_DateTime("TokenExpiryDate");
	Fields.Add("TokenExpiryDate", fldTokenExpiryDate);
	TokenExpiryDate = fldTokenExpiryDate;

	DalField_Boolean fldIsActive = new DalField_Boolean("IsActive");
	Fields.Add("IsActive", fldIsActive);
	IsActive = fldIsActive;

	DalField_Integer fldGroupId = new DalField_Integer("GroupId");
	Fields.Add("GroupId", fldGroupId);
	GroupId = fldGroupId;

}

public DalField_Integer PKEY { get; set; }

public DalField_String CONTACT { get; set; }

public DalField_String EMAIL { get; set; }

public DalField_String FNAME { get; set; }

public DalField_String LNAME { get; set; }

public DalField_Boolean ISCONSCENTPROMO { get; set; }

public DalField_Float STORE_CREDIT_BALANCE { get; set; }

public DalField_String PW { get; set; }

public DalField_String Token { get; set; }

public DalField_DateTime TokenExpiryDate { get; set; }

public DalField_Boolean IsActive { get; set; }

public DalField_Integer GroupId { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Users();
}
}
}

