using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_OrderDetails : DalEntity
{
public const int ThemeId = 100;
public DAL_EN_OrderDetails() : base("OrderDetails")
{
}

static DAL_EN_OrderDetails()
{
DalHarness.RegisterTheme("OrderDetails", new DAL_EN_OrderDetails());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_ORDER_TYPE = new DalField_Integer("ID_ORDER_TYPE");
	Fields.Add("ID_ORDER_TYPE", fldID_ORDER_TYPE);
	ID_ORDER_TYPE = fldID_ORDER_TYPE;
	ParentFieldName = "ID_ORDER_TYPE";

	DalField_Integer fldID = new DalField_Integer("ID");
	Fields.Add("ID", fldID);
	ID = fldID;

	DalField_Float fldAMOUNT = new DalField_Float("AMOUNT");
	Fields.Add("AMOUNT", fldAMOUNT);
	AMOUNT = fldAMOUNT;

	DalField_Float fldTAX = new DalField_Float("TAX");
	Fields.Add("TAX", fldTAX);
	TAX = fldTAX;

	DalField_Integer fldID_TIP = new DalField_Integer("ID_TIP");
	Fields.Add("ID_TIP", fldID_TIP);
	ID_TIP = fldID_TIP;

	DalField_Float fldTOTAL_AMOUNT = new DalField_Float("TOTAL_AMOUNT");
	Fields.Add("TOTAL_AMOUNT", fldTOTAL_AMOUNT);
	TOTAL_AMOUNT = fldTOTAL_AMOUNT;

	DalField_Integer fldSTATUS = new DalField_Integer("STATUS");
	Fields.Add("STATUS", fldSTATUS);
	STATUS = fldSTATUS;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

	DalField_Integer fldID_USER = new DalField_Integer("ID_USER");
	Fields.Add("ID_USER", fldID_USER);
	ID_USER = fldID_USER;

	DalField_Boolean fldIsMessageSentOut = new DalField_Boolean("IsMessageSentOut");
	Fields.Add("IsMessageSentOut", fldIsMessageSentOut);
	IsMessageSentOut = fldIsMessageSentOut;

	DalField_String fldDELIVERY_ID = new DalField_String("DELIVERY_ID", string.Empty);
	Fields.Add("DELIVERY_ID", fldDELIVERY_ID);
	DELIVERY_ID = fldDELIVERY_ID;

	DalField_Integer fldDELIVERY_TYPE = new DalField_Integer("DELIVERY_TYPE");
	Fields.Add("DELIVERY_TYPE", fldDELIVERY_TYPE);
	DELIVERY_TYPE = fldDELIVERY_TYPE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ORDER_TYPE { get; set; }

public DalField_Integer ID { get; set; }

public DalField_Float AMOUNT { get; set; }

public DalField_Float TAX { get; set; }

public DalField_Integer ID_TIP { get; set; }

public DalField_Float TOTAL_AMOUNT { get; set; }

public DalField_Integer STATUS { get; set; }

public DalField_DateTime DATE { get; set; }

public DalField_Integer ID_USER { get; set; }

public DalField_Boolean IsMessageSentOut { get; set; }

public DalField_String DELIVERY_ID { get; set; }

public DalField_Integer DELIVERY_TYPE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_OrderDetails();
}
}
}

