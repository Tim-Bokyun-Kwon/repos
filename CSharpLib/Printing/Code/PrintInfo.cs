using M3.Dal.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{

  public class PrintInfo
  {
    public double Count { get; set; }
    public DAL_EN_Menu Menu;
    public List<DAL_EN_Sub_Menu> SubMenu;
    public DAL_EN_Comments Comment;
  }
}
