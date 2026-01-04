using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Transaction_Fee : DalEntity
{
public DAL_EN_Transaction_Fee() : base("Transaction_Fee")
{
}

static DAL_EN_Transaction_Fee()
{
DalHarness.RegisterTheme("Transaction_Fee", new DAL_EN_Transaction_Fee());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_OrderDetails = new DalField_Integer("ID_OrderDetails");
	Fields.Add("ID_OrderDetails", fldID_OrderDetails);
	ID_OrderDetails = fldID_OrderDetails;
	ParentFieldName = "ID_OrderDetails";

	DalField_Integer fldTransactionType = new DalField_Integer("TransactionType");
	Fields.Add("TransactionType", fldTransactionType);
	TransactionType = fldTransactionType;

	DalField_Float fldFeeAmount = new DalField_Float("FeeAmount");
	Fields.Add("FeeAmount", fldFeeAmount);
	FeeAmount = fldFeeAmount;

	DalField_Float fldTax = new DalField_Float("Tax");
	Fields.Add("Tax", fldTax);
	Tax = fldTax;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_OrderDetails { get; set; }

public DalField_Integer TransactionType { get; set; }

public DalField_Float FeeAmount { get; set; }

public DalField_Float Tax { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Transaction_Fee();
}
}
}

