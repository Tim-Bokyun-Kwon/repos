using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_StoreHours : DalEntity
{
public const int ThemeId = 100;
public DAL_EN_StoreHours() : base("StoreHours")
{
}

static DAL_EN_StoreHours()
{
DalHarness.RegisterTheme("StoreHours", new DAL_EN_StoreHours());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;
	ParentFieldName = "ID_Store";

	DalField_Integer fldDayOfWeek = new DalField_Integer("DayOfWeek");
	Fields.Add("DayOfWeek", fldDayOfWeek);
	DayOfWeek = fldDayOfWeek;

	DalField_DateTime fldOpenTime = new DalField_DateTime("OpenTime");
	Fields.Add("OpenTime", fldOpenTime);
	OpenTime = fldOpenTime;

	DalField_DateTime fldCloseTime = new DalField_DateTime("CloseTime");
	Fields.Add("CloseTime", fldCloseTime);
	CloseTime = fldCloseTime;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_Store { get; set; }

public DalField_Integer DayOfWeek { get; set; }

public DalField_DateTime OpenTime { get; set; }

public DalField_DateTime CloseTime { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_StoreHours();
}
}
}

