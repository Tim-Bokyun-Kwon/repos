using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_MenuCategory : DalEntity
{
public DAL_EN_MenuCategory() : base("MenuCategory")
{
}

static DAL_EN_MenuCategory()
{
DalHarness.RegisterTheme("MenuCategory", new DAL_EN_MenuCategory());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldCAT_ID = new DalField_Integer("CAT_ID");
	Fields.Add("CAT_ID", fldCAT_ID);
	CAT_ID = fldCAT_ID;

	DalField_String fldCAT_DESC = new DalField_String("CAT_DESC", string.Empty);
	Fields.Add("CAT_DESC", fldCAT_DESC);
	CAT_DESC = fldCAT_DESC;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer CAT_ID { get; set; }

public DalField_String CAT_DESC { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_MenuCategory();
}
}
}

