using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{
  public class CashDrawer_Management
  {
    private static string fIPAddress;
    private static int fPort;

    public static void RegisterParameters(string anIPAddress, int aPort)
    {
      fIPAddress = anIPAddress;
      fPort = aPort;
    }

    public static void OpenCashDrawer()
    {
      try
      {
        using (Socket clientSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
        {
          clientSock.NoDelay = false;
          IPAddress ip = IPAddress.Parse(fIPAddress);//need to set correct ip address
          IPEndPoint remoteEP = new IPEndPoint(ip, fPort);//nned to set correct port number
          clientSock.Connect(remoteEP);
          byte[] epsonEscOpenDrawer = new byte[] { (byte)27, (byte)112, (byte)0, (byte)25, (byte)250 };

          clientSock.Send(epsonEscOpenDrawer);
          clientSock.Close();
        }
      }
      catch (Exception e)
      {
        e.ToString();
      }
    }
  }
}
