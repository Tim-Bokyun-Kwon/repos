using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace M3.Rendering.Tools
{
  public class TEXT_Entity : TextBox
  {
    public DalEntity Entity;

    public TEXT_Entity(DalEntity anEntity, string aDisplayText) : base()
    {
      Entity = anEntity;
      Text = aDisplayText;
    }
  }
}
