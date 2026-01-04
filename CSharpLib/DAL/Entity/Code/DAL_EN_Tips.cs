using M3.Dal.Fields;
using M3.Dal.Harness;

namespace M3.Dal.Entity
{
    public class DAL_EN_Tips : DalEntity
{
public DAL_EN_Tips() : base("Tips")
{
}

static DAL_EN_Tips()
{
DalHarness.RegisterTheme("Tips", new DAL_EN_Tips());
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

	DalField_Integer fldID_PAYMENT = new DalField_Integer("ID_PAYMENT");
	Fields.Add("ID_PAYMENT", fldID_PAYMENT);
	ID_PAYMENT = fldID_PAYMENT;

	DalField_Float fldAMOUNT = new DalField_Float("AMOUNT");
	Fields.Add("AMOUNT", fldAMOUNT);
	AMOUNT = fldAMOUNT;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_ORDER { get; set; }

public DalField_Integer ID_PAYMENT { get; set; }

public DalField_Float AMOUNT { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Tips();
}
}
}

