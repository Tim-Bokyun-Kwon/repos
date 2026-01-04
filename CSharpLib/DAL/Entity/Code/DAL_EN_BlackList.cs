using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_BlackList : DalEntity
{
public DAL_EN_BlackList() : base("BlackList")
{
}

static DAL_EN_BlackList()
{
DalHarness.RegisterTheme("BlackList", new DAL_EN_BlackList());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldContact = new DalField_String("Contact", string.Empty);
	Fields.Add("Contact", fldContact);
	Contact = fldContact;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Contact { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_BlackList();
}
}
}

