using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Comments : DalEntity
{
public DAL_EN_Comments() : base("Comments")
{
}

static DAL_EN_Comments()
{
DalHarness.RegisterTheme("Comments", new DAL_EN_Comments());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_ENTITY = new DalField_Integer("ID_ENTITY");
	Fields.Add("ID_ENTITY", fldID_ENTITY);
	ID_ENTITY = fldID_ENTITY;
	ParentFieldName = "ID_ENTITY";

	DalField_Integer fldThemeId = new DalField_Integer("ThemeId");
	Fields.Add("ThemeId", fldThemeId);
	ThemeId = fldThemeId;

	DalField_String fldMESSAGE = new DalField_String("MESSAGE", string.Empty);
	Fields.Add("MESSAGE", fldMESSAGE);
	MESSAGE = fldMESSAGE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ENTITY { get; set; }

public DalField_Integer ThemeId { get; set; }

public DalField_String MESSAGE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Comments();
}
}
}

