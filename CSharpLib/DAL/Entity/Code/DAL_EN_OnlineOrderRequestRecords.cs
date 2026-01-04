using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_OnlineOrderRequestRecords : DalEntity
{
public const int ThemeId = 100;
public DAL_EN_OnlineOrderRequestRecords() : base("OnlineOrderRequestRecords")
{
}

static DAL_EN_OnlineOrderRequestRecords()
{
DalHarness.RegisterTheme("OnlineOrderRequestRecords", new DAL_EN_OnlineOrderRequestRecords());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldRequests = new DalField_String("Requests", string.Empty);
	Fields.Add("Requests", fldRequests);
	Requests = fldRequests;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Requests { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_OnlineOrderRequestRecords();
}
}
}

