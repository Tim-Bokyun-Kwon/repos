using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Printing.Receipt
{
  public class Print_BarCode
  {
    private Font printFont;

    public Print_BarCode()
    {
      printFont = new Font("Calibri", 10);
    }

    public void Print(object sender, PrintPageEventArgs ev)
    {
      //Guid gu = Guid.NewGuid();
      //Zen.Barcode.CodeQrBarcodeDraw barcode = Zen.Barcode.BarcodeDrawFactory.CodeQr;
      //System.Drawing.Image barcodeImage = barcode.Draw(gu.ToString(), 50, 2);

      //ev.Graphics.DrawImage(barcodeImage, new PointF(100, 50));
      //ev.Graphics.DrawString(gu.ToString(), printFont, System.Drawing.Brushes.Black,
      //   0, 150, new StringFormat());
    }
  }
}
