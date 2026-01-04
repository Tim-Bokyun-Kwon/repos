using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Menu : DalEntity
{
public DAL_EN_Menu() : base("Menu")
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY", -1);
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_Float fldPRICE = new DalField_Float("PRICE", 0);
	Fields.Add("PRICE", fldPRICE);
	PRICE = fldPRICE;

	DalField_Integer fldIMAGE_ID = new DalField_Integer("IMAGE_ID", -1);
	Fields.Add("IMAGE_ID", fldIMAGE_ID);
	IMAGE_ID = fldIMAGE_ID;

	DalField_String fldDESCRIPTION = new DalField_String("DESCRIPTION", string.Empty);
	Fields.Add("DESCRIPTION", fldDESCRIPTION);
	DESCRIPTION = fldDESCRIPTION;

}

public DalField_Integer PKEY { get; set; }
public DalField_String NAME { get; set; }
public DalField_Float PRICE { get; set; }
public DalField_Integer IMAGE_ID { get; set; }
public DalField_String DESCRIPTION { get; set; }
}
}

