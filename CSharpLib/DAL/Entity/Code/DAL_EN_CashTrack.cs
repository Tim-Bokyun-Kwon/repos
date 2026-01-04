using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{
public class DAL_EN_CashTrack : DalEntity
{
public DAL_EN_CashTrack() : base("CashTrack")
{
}

static DAL_EN_CashTrack()
{
DalHarness.RegisterTheme("CashTrack", new DAL_EN_CashTrack());
}
protected override void RegisterFields()
{
	DalField_Integer fldPKEY = new DalField_Integer("PKEY");
	Fields.Add("PKEY", fldPKEY);
	PKEY = fldPKEY;

	DalField_Float fldSTART_CASH = new DalField_Float("START_CASH");
	Fields.Add("START_CASH", fldSTART_CASH);
	START_CASH = fldSTART_CASH;

	DalField_Float fldEND_CASH = new DalField_Float("END_CASH");
	Fields.Add("END_CASH", fldEND_CASH);
	END_CASH = fldEND_CASH;

	DalField_DateTime fldSTARTDATE = new DalField_DateTime("STARTDATE");
	Fields.Add("STARTDATE", fldSTARTDATE);
	STARTDATE = fldSTARTDATE;

}

public DalField_Integer PKEY { get; set; }

public DalField_Float START_CASH { get; set; }

public DalField_Float END_CASH { get; set; }

public DalField_DateTime STARTDATE { get; set; }

protected override DalEntity CreateEntity()
{
	 return new DAL_EN_CashTrack();
}
}
}

