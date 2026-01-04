using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Store : DalEntity
{
public DAL_EN_Store() : base("Store")
{
}

static DAL_EN_Store()
{
DalHarness.RegisterTheme("Store", new DAL_EN_Store());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldID_Store = new DalField_String("ID_Store", string.Empty);
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;
	ParentFieldName = "ID_Store";

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_String fldAddress = new DalField_String("Address", string.Empty);
	Fields.Add("Address", fldAddress);
	Address = fldAddress;

	DalField_String fldContact = new DalField_String("Contact", string.Empty);
	Fields.Add("Contact", fldContact);
	Contact = fldContact;

	DalField_String fldIpAddress = new DalField_String("IpAddress", string.Empty);
	Fields.Add("IpAddress", fldIpAddress);
	IpAddress = fldIpAddress;

	DalField_String fldEmail_Address = new DalField_String("Email_Address", string.Empty);
	Fields.Add("Email_Address", fldEmail_Address);
	Email_Address = fldEmail_Address;

	DalField_String fldEmail_Auth = new DalField_String("Email_Auth", string.Empty);
	Fields.Add("Email_Auth", fldEmail_Auth);
	Email_Auth = fldEmail_Auth;

	DalField_String fldEmail_Host = new DalField_String("Email_Host", string.Empty);
	Fields.Add("Email_Host", fldEmail_Host);
	Email_Host = fldEmail_Host;

	DalField_String fldEmail_Port = new DalField_String("Email_Port", string.Empty);
	Fields.Add("Email_Port", fldEmail_Port);
	Email_Port = fldEmail_Port;

}

public DalField_Integer PKEY { get; set; }

public DalField_String ID_Store { get; set; }

public DalField_String NAME { get; set; }

public DalField_String Address { get; set; }

public DalField_String Contact { get; set; }

public DalField_String IpAddress { get; set; }

public DalField_String Email_Address { get; set; }

public DalField_String Email_Auth { get; set; }

public DalField_String Email_Host { get; set; }

public DalField_String Email_Port { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Store();
}
}
}

