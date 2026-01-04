using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Scheduled_OrderDetails : DalEntity
{
public DAL_EN_Scheduled_OrderDetails() : base("Scheduled_OrderDetails")
{
}

static DAL_EN_Scheduled_OrderDetails()
{
DalHarness.RegisterTheme("Scheduled_OrderDetails", new DAL_EN_Scheduled_OrderDetails());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_ORDER = new DalField_Integer("ID_ORDER");
	Fields.Add("ID_ORDER", fldID_ORDER);
	ID_ORDER = fldID_ORDER;
	ParentFieldName = "ID_ORDER";

	DalField_Integer fldSTATUS = new DalField_Integer("STATUS");
	Fields.Add("STATUS", fldSTATUS);
	STATUS = fldSTATUS;

	DalField_DateTime fldDATE_ISSUED = new DalField_DateTime("DATE_ISSUED");
	Fields.Add("DATE_ISSUED", fldDATE_ISSUED);
	DATE_ISSUED = fldDATE_ISSUED;

	DalField_DateTime fldTARGET_DATE = new DalField_DateTime("TARGET_DATE");
	Fields.Add("TARGET_DATE", fldTARGET_DATE);
	TARGET_DATE = fldTARGET_DATE;

	DalField_Integer fldMINS_ALRERT_BEFORE = new DalField_Integer("MINS_ALRERT_BEFORE");
	Fields.Add("MINS_ALRERT_BEFORE", fldMINS_ALRERT_BEFORE);
	MINS_ALRERT_BEFORE = fldMINS_ALRERT_BEFORE;

	DalField_Integer fldID = new DalField_Integer("ID");
	Fields.Add("ID", fldID);
	ID = fldID;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ORDER { get; set; }

public DalField_Integer STATUS { get; set; }

public DalField_DateTime DATE_ISSUED { get; set; }

public DalField_DateTime TARGET_DATE { get; set; }

public DalField_Integer MINS_ALRERT_BEFORE { get; set; }

public DalField_Integer ID { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Scheduled_OrderDetails();
}
}
}

