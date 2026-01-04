using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_AuthenticationInfo : DalEntity
{
public const int ThemeId = 200;
public DAL_EN_AuthenticationInfo() : base("AuthenticationInfo")
{
}

static DAL_EN_AuthenticationInfo()
{
DalHarness.RegisterTheme("AuthenticationInfo", new DAL_EN_AuthenticationInfo());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_Users = new DalField_Integer("ID_Users");
	Fields.Add("ID_Users", fldID_Users);
	ID_Users = fldID_Users;
	ParentFieldName = "ID_Users";

	DalField_String fldPW = new DalField_String("PW", string.Empty);
	Fields.Add("PW", fldPW);
	PW = fldPW;

	DalField_Boolean fldIsEmailVerified = new DalField_Boolean("IsEmailVerified");
	Fields.Add("IsEmailVerified", fldIsEmailVerified);
	IsEmailVerified = fldIsEmailVerified;

	DalField_Boolean fldIsContactNumberVerified = new DalField_Boolean("IsContactNumberVerified");
	Fields.Add("IsContactNumberVerified", fldIsContactNumberVerified);
	IsContactNumberVerified = fldIsContactNumberVerified;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_Users { get; set; }

public DalField_String PW { get; set; }

public DalField_Boolean IsEmailVerified { get; set; }

public DalField_Boolean IsContactNumberVerified { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_AuthenticationInfo();
}
}
}

