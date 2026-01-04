using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_IpManager : DalEntity
{
public DAL_EN_IpManager() : base("IpManager")
{
}

static DAL_EN_IpManager()
{
DalHarness.RegisterTheme("IpManager", new DAL_EN_IpManager());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldAddress = new DalField_String("Address", string.Empty);
	Fields.Add("Address", fldAddress);
	Address = fldAddress;

	DalField_DateTime fldDATE_Created = new DalField_DateTime("DATE_Created");
	Fields.Add("DATE_Created", fldDATE_Created);
	DATE_Created = fldDATE_Created;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Address { get; set; }

public DalField_DateTime DATE_Created { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_IpManager();
}
}
}

