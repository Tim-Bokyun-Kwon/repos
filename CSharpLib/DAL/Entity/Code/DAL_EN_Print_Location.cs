using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Print_Location : DalEntity
{
public DAL_EN_Print_Location() : base("Print_Location")
{
}

protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldDESC = new DalField_String("DESC", string.Empty);
	Fields.Add("DESC", fldDESC);
	DESC = fldDESC;

}

public DalField_Integer PKEY { get; set; }

public DalField_String DESC { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Print_Location();
}
}
}

