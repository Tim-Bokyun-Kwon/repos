using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_DBRecords : DalEntity
{
public const int ThemeId = 100;
public DAL_EN_DBRecords() : base("DBRecords")
{
}

static DAL_EN_DBRecords()
{
DalHarness.RegisterTheme("DBRecords", new DAL_EN_DBRecords());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldEntity_Before = new DalField_String("Entity_Before", string.Empty);
	Fields.Add("Entity_Before", fldEntity_Before);
	Entity_Before = fldEntity_Before;

	DalField_String fldEntity_After = new DalField_String("Entity_After", string.Empty);
	Fields.Add("Entity_After", fldEntity_After);
	Entity_After = fldEntity_After;

	DalField_String fldFieldsChanged = new DalField_String("FieldsChanged", string.Empty);
	Fields.Add("FieldsChanged", fldFieldsChanged);
	FieldsChanged = fldFieldsChanged;

	DalField_Integer fldChangeType = new DalField_Integer("ChangeType");
	Fields.Add("ChangeType", fldChangeType);
	ChangeType = fldChangeType;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Entity_Before { get; set; }

public DalField_String Entity_After { get; set; }

public DalField_String FieldsChanged { get; set; }

public DalField_Integer ChangeType { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_DBRecords();
}
}
}

