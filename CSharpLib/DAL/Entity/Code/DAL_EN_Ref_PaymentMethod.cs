using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Ref_PaymentMethod : DalEntity
{
public DAL_EN_Ref_PaymentMethod() : base("Ref_PaymentMethod")
{
}

static DAL_EN_Ref_PaymentMethod()
{
DalHarness.RegisterTheme("Ref_PaymentMethod", new DAL_EN_Ref_PaymentMethod());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldMethod = new DalField_String("Method", string.Empty);
	Fields.Add("Method", fldMethod);
	Method = fldMethod;

	DalField_String fldDESCRIPTION = new DalField_String("DESCRIPTION", string.Empty);
	Fields.Add("DESCRIPTION", fldDESCRIPTION);
	DESCRIPTION = fldDESCRIPTION;

}

public DalField_Integer PKEY { get; set; }

public DalField_String Method { get; set; }

public DalField_String DESCRIPTION { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Ref_PaymentMethod();
}
}
}

