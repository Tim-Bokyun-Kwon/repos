using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Sub_Menu : DalEntity
{
public DAL_EN_Sub_Menu() : base("Sub_Menu")
{
}

static DAL_EN_Sub_Menu()
{
DalHarness.RegisterTheme("Sub_Menu", new DAL_EN_Sub_Menu());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_MENUE = new DalField_Integer("ID_MENUE");
	Fields.Add("ID_MENUE", fldID_MENUE);
	ID_MENUE = fldID_MENUE;
	ParentFieldName = "ID_MENUE";

	DalField_String fldNAME = new DalField_String("NAME", string.Empty);
	fldNAME.IsVisible = true;
	Fields.Add("NAME", fldNAME);
	NAME = fldNAME;

	DalField_Float fldPRICE = new DalField_Float("PRICE");
	fldPRICE.IsVisible = true;
	Fields.Add("PRICE", fldPRICE);
	PRICE = fldPRICE;

	DalField_Integer fldIMAGE_ID = new DalField_Integer("IMAGE_ID");
	Fields.Add("IMAGE_ID", fldIMAGE_ID);
	IMAGE_ID = fldIMAGE_ID;

	DalField_String fldDESCRIPTION = new DalField_String("DESCRIPTION", string.Empty);
	fldDESCRIPTION.IsVisible = true;
	Fields.Add("DESCRIPTION", fldDESCRIPTION);
	DESCRIPTION = fldDESCRIPTION;

	DalField_Boolean fldIsActive = new DalField_Boolean("IsActive");
	fldIsActive.IsVisible = true;
	Fields.Add("IsActive", fldIsActive);
	IsActive = fldIsActive;

	DalField_Boolean fldIsSoldOut = new DalField_Boolean("IsSoldOut");
	fldIsSoldOut.IsVisible = true;
	Fields.Add("IsSoldOut", fldIsSoldOut);
	IsSoldOut = fldIsSoldOut;

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_MENUE { get; set; }

public DalField_String NAME { get; set; }

public DalField_Float PRICE { get; set; }

public DalField_Integer IMAGE_ID { get; set; }

public DalField_String DESCRIPTION { get; set; }

public DalField_Boolean IsActive { get; set; }

public DalField_Boolean IsSoldOut { get; set; }

public DalField_Integer ID_Store { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Sub_Menu();
}
}
}

