using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.WCF.ProcessOnlineRequests
{
  public class OrderDetailInfo
  {
    public int MenuKey { get; set; }
    public int Count { get; set; }
    public int[] SubMenuKeys { get; set; }
    public string Comment { get; set; }
  }
}
