using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_Ref_UserGroup : DalEntity
{
public DAL_EN_Ref_UserGroup() : base("Ref_UserGroup")
{
}

static DAL_EN_Ref_UserGroup()
{
DalHarness.RegisterTheme("Ref_UserGroup", new DAL_EN_Ref_UserGroup());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Integer fldGroupId = new DalField_Integer("GroupId");
	Fields.Add("GroupId", fldGroupId);
	GroupId = fldGroupId;

	DalField_String fldGroupName = new DalField_String("GroupName", string.Empty);
	Fields.Add("GroupName", fldGroupName);
	GroupName = fldGroupName;

	DalField_String fldDESCRIPTION = new DalField_String("DESCRIPTION", string.Empty);
	Fields.Add("DESCRIPTION", fldDESCRIPTION);
	DESCRIPTION = fldDESCRIPTION;

}

public DalField_Integer PKEY { get; set; }

public DalField_Integer GroupId { get; set; }

public DalField_String GroupName { get; set; }

public DalField_String DESCRIPTION { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_Ref_UserGroup();
}
}
}

