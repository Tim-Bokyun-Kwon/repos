using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Ref_Printer : DalEntity
{
public DAL_EN_Ref_Printer() : base("Ref_Printer")
{
}

static DAL_EN_Ref_Printer()
{
DalHarness.RegisterTheme("Ref_Printer", new DAL_EN_Ref_Printer());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

}

public DalField_Integer PKEY { get; set; }

public DalField_String NAME { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Ref_Printer();
}
}
}

