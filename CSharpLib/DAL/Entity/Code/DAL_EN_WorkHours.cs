using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_WorkHours : DalEntity
{
public DAL_EN_WorkHours() : base("WorkHours")
{
}

static DAL_EN_WorkHours()
{
DalHarness.RegisterTheme("WorkHours", new DAL_EN_WorkHours());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_EMPLOYEES = new DalField_Integer("ID_EMPLOYEES");
	Fields.Add("ID_EMPLOYEES", fldID_EMPLOYEES);
	ID_EMPLOYEES = fldID_EMPLOYEES;
	ParentFieldName = "ID_EMPLOYEES";

	DalField_DateTime fldSTART_TIME = new DalField_DateTime("START_TIME");
	Fields.Add("START_TIME", fldSTART_TIME);
	START_TIME = fldSTART_TIME;

	DalField_DateTime fldEND_TIME = new DalField_DateTime("END_TIME");
	Fields.Add("END_TIME", fldEND_TIME);
	END_TIME = fldEND_TIME;

	DalField_DateTime fldDATE = new DalField_DateTime("DATE");
	Fields.Add("DATE", fldDATE);
	DATE = fldDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_EMPLOYEES { get; set; }

public DalField_DateTime START_TIME { get; set; }

public DalField_DateTime END_TIME { get; set; }

public DalField_DateTime DATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_WorkHours();
}
}
}

