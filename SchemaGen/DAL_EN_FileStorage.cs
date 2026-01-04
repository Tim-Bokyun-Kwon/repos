using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_FileStorage : DalEntity
{
public DAL_EN_FileStorage() : base("FileStorage")
{
	DalField_Integer fldFILE_ID = new DalField_Integer("FILE_ID", -1);
	Fields.Add("FILE_ID", fldFILE_ID);
	FILE_ID = fldFILE_ID;

	DalField_String fldFILE_NAME = new DalField_String("FILE_NAME", string.Empty);
	Fields.Add("FILE_NAME", fldFILE_NAME);
	FILE_NAME = fldFILE_NAME;

	DalField_Image fldFILE_SOURCE = new DalField_Image("FILE_SOURCE", null);
	Fields.Add("FILE_SOURCE", fldFILE_SOURCE);
	FILE_SOURCE = fldFILE_SOURCE;

}

public DalField_Integer FILE_ID { get; set; }
public DalField_String FILE_NAME { get; set; }
public DalField_Image FILE_SOURCE { get; set; }
}
}

