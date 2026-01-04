using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Order_Type : DalEntity
{
public DAL_EN_Order_Type() : base("Order_Type")
{
}

static DAL_EN_Order_Type()
{
DalHarness.RegisterTheme("Order_Type", new DAL_EN_Order_Type());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldTYPE = new DalField_Integer("TYPE");
	Fields.Add("TYPE", fldTYPE);
	TYPE = fldTYPE;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_Integer fldROW_IDX = new DalField_Integer("ROW_IDX");
	Fields.Add("ROW_IDX", fldROW_IDX);
	ROW_IDX = fldROW_IDX;

	DalField_Integer fldCOLUMN_IDX = new DalField_Integer("COLUMN_IDX");
	Fields.Add("COLUMN_IDX", fldCOLUMN_IDX);
	COLUMN_IDX = fldCOLUMN_IDX;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer TYPE { get; set; }

public DalField_String NAME { get; set; }

public DalField_Integer ROW_IDX { get; set; }

public DalField_Integer COLUMN_IDX { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Order_Type();
}
}
}

