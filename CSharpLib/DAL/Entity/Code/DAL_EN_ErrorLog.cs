using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Entity
{
  public class DAL_EN_ErrorLog : DalEntity
  {
    public DAL_EN_ErrorLog() : base("ERRORLOG")
    {
    }

    static DAL_EN_ErrorLog()
    {
      DalHarness.RegisterTheme("ERRORLOG", new DAL_EN_ErrorLog());
    }

    protected override void RegisterFields()
    {
      DalField_Integer fldPKEY = new DalField_Integer("PKEY", -1);
      Fields.Add("PKEY", fldPKEY);
      PKEY = fldPKEY;

      DalField_DateTime fldDATE = new DalField_DateTime("DATE");
      Fields.Add("DATE", fldDATE);
      DATE = fldDATE;

      DalField_String fLOG = new DalField_String("LOG", string.Empty);
      Fields.Add("LOG", fLOG);
      LOG = fLOG;

      DalField_String fMessage = new DalField_String("Message", string.Empty);
      Fields.Add("Message", fMessage);
      Message = fMessage;
    }


    public DalField_Integer PKEY { get; set; }

    public DalField_DateTime DATE { get; set; }

    public DalField_String LOG { get; set; }

    public DalField_String Message { get; set; }

    protected override DalEntity CreateEntity()
    {
      return new DAL_EN_ErrorLog();
    }
  }
}
