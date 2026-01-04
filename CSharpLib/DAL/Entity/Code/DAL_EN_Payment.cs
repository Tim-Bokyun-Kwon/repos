using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Payment : DalEntity
{
public DAL_EN_Payment() : base("Payment")
{
}

static DAL_EN_Payment()
{
DalHarness.RegisterTheme("Payment", new DAL_EN_Payment());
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

	DalField_Integer fldSOURCE_TYPE = new DalField_Integer("SOURCE_TYPE");
	Fields.Add("SOURCE_TYPE", fldSOURCE_TYPE);
	SOURCE_TYPE = fldSOURCE_TYPE;

	DalField_Integer fldID_SOURCE = new DalField_Integer("ID_SOURCE");
	Fields.Add("ID_SOURCE", fldID_SOURCE);
	ID_SOURCE = fldID_SOURCE;

	DalField_Float fldAMOUNT = new DalField_Float("AMOUNT");
	Fields.Add("AMOUNT", fldAMOUNT);
	AMOUNT = fldAMOUNT;

	DalField_String fldPaymentID = new DalField_String("PaymentID", string.Empty);
	Fields.Add("PaymentID", fldPaymentID);
	PaymentID = fldPaymentID;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ORDER { get; set; }

public DalField_Integer SOURCE_TYPE { get; set; }

public DalField_Integer ID_SOURCE { get; set; }

public DalField_Float AMOUNT { get; set; }

public DalField_String PaymentID { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Payment();
}
}
}

