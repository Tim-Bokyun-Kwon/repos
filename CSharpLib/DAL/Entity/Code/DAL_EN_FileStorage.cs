using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_FileStorage : DalEntity
{
public DAL_EN_FileStorage() : base("FileStorage")
{
}

static DAL_EN_FileStorage()
{
DalHarness.RegisterTheme("FileStorage", new DAL_EN_FileStorage());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldTable_ID = new DalField_Integer("Table_ID");
	Fields.Add("Table_ID", fldTable_ID);
	Table_ID = fldTable_ID;

	DalField_String fldTable_Name = new DalField_String("Table_Name", string.Empty);
	Fields.Add("Table_Name", fldTable_Name);
	Table_Name = fldTable_Name;

	DalField_String fldFILE_NAME = new DalField_String("FILE_NAME", string.Empty);
	Fields.Add("FILE_NAME", fldFILE_NAME);
	FILE_NAME = fldFILE_NAME;

	DalField_Image fldFILE_SOURCE = new DalField_Image("FILE_SOURCE", null);
	Fields.Add("FILE_SOURCE", fldFILE_SOURCE);
	FILE_SOURCE = fldFILE_SOURCE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer Table_ID { get; set; }

public DalField_String Table_Name { get; set; }

public DalField_String FILE_NAME { get; set; }

public DalField_Image FILE_SOURCE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_FileStorage();
}
}
}

