using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_AppSettings : DalEntity
{
public DAL_EN_AppSettings() : base("AppSettings")
{
}

static DAL_EN_AppSettings()
{
DalHarness.RegisterTheme("AppSettings", new DAL_EN_AppSettings());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	fldNAME.IsVisible = true;
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_String fldSettingValue = new DalField_String("SettingValue", string.Empty);
	fldSettingValue.IsVisible = true;
	Fields.Add("SettingValue", fldSettingValue);
	SettingValue = fldSettingValue;

}

public DalField_Integer PKEY { get; set; }

public DalField_String NAME { get; set; }

public DalField_String SettingValue { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_AppSettings();
}
}
}

