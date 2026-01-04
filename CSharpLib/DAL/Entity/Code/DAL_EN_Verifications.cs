using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Verifications : DalEntity
{
public DAL_EN_Verifications() : base("Verifications")
{
}

static DAL_EN_Verifications()
{
DalHarness.RegisterTheme("Verifications", new DAL_EN_Verifications());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldUser_Id = new DalField_Integer("User_Id");
	Fields.Add("User_Id", fldUser_Id);
	User_Id = fldUser_Id;

	DalField_String fldContact = new DalField_String("Contact", string.Empty);
	Fields.Add("Contact", fldContact);
	Contact = fldContact;

	DalField_String fldVerificationCode = new DalField_String("VerificationCode", string.Empty);
	Fields.Add("VerificationCode", fldVerificationCode);
	VerificationCode = fldVerificationCode;

	DalField_Boolean fldIsVerified = new DalField_Boolean("IsVerified");
	Fields.Add("IsVerified", fldIsVerified);
	IsVerified = fldIsVerified;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer User_Id { get; set; }

public DalField_String Contact { get; set; }

public DalField_String VerificationCode { get; set; }

public DalField_Boolean IsVerified { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Verifications();
}
}
}

