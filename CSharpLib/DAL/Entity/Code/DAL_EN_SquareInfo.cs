using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_SquareInfo : DalEntity
{
public DAL_EN_SquareInfo() : base("SquareInfo")
{
}

static DAL_EN_SquareInfo()
{
DalHarness.RegisterTheme("SquareInfo", new DAL_EN_SquareInfo());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldID_Store = new DalField_Integer("ID_Store");
	Fields.Add("ID_Store", fldID_Store);
	ID_Store = fldID_Store;
	ParentFieldName = "ID_Store";

	DalField_String fldAccessToken = new DalField_String("AccessToken", string.Empty);
	Fields.Add("AccessToken", fldAccessToken);
	AccessToken = fldAccessToken;

	DalField_String fldLocationId = new DalField_String("LocationId", string.Empty);
	Fields.Add("LocationId", fldLocationId);
	LocationId = fldLocationId;

	DalField_String fldApplicationId = new DalField_String("ApplicationId", string.Empty);
	Fields.Add("ApplicationId", fldApplicationId);
	ApplicationId = fldApplicationId;

	DalField_Integer fldEnvironment = new DalField_Integer("Environment");
	Fields.Add("Environment", fldEnvironment);
	Environment = fldEnvironment;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer ID_Store { get; set; }

public DalField_String AccessToken { get; set; }

public DalField_String LocationId { get; set; }

public DalField_String ApplicationId { get; set; }

public DalField_Integer Environment { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_SquareInfo();
}
}
}

