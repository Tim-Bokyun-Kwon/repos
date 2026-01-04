using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.App
{
  public class Processor_Transaction_Fees
  {
        public static double TaxRate = 0.13;

        private static Dictionary<int, double> fCommisionLookup;

    static Processor_Transaction_Fees()
    {
      fCommisionLookup = new Dictionary<int, double>();
    }

    public static void RegisterCommissionRate(int aDelType, double aRate)
    {
      fCommisionLookup[aDelType] = aRate;
    }


    public static DAL_EN_Transaction_Fee ProcessDalTransactionFee(int anOrderId, double aFee, Ref_Transaction_Type aTransType, DateTime aDate)
    {
      DAL_EN_Transaction_Fee existingFee = new DAL_EN_Transaction_Fee() { ParentKey = anOrderId };
      double feeTax = Math.Round(aFee * TaxRate, 2, MidpointRounding.ToEven);
      aFee = Math.Round(aFee, 2, MidpointRounding.ToEven);

      FilterOption filter = new FilterOption();
      filter.Field = existingFee.TransactionType;
      filter.Field.ValueAsString = ((int)aTransType).ToString();
      filter.OPBefore = FieldOperator.And;
      filter.Operator = FieldOperator.Equal;


      using (DalHarness harness = new DalHarness())
      {
        DalEntity en = harness.Read(existingFee, new List<FilterOption>() { filter });
        if (existingFee.PKEY.Value == DalConst.KEY_UNDEFINED)
        {
          DAL_EN_Transaction_Fee fee = new DAL_EN_Transaction_Fee();
          fee.ID_OrderDetails.Value = anOrderId;
          fee.TransactionType.Value = (int)aTransType;
          fee.FeeAmount.Value = aFee;
          fee.Tax.Value = feeTax;
          fee.DATE.Value = aDate;
          harness.Insert(fee);
        }
        else if (existingFee.FeeAmount.Value != aFee && existingFee.Tax.Value != feeTax)
        {
          existingFee.FeeAmount.Value = aFee;
          existingFee.Tax.Value = feeTax;
          existingFee.DATE.Value = aDate;
          harness.Update(existingFee);
        }
      }

      return existingFee;
    }

    public static DAL_EN_Transaction_Fee ProcessDalDeliveryTransactionFee(int anOrderId, double anAmount, int aDelTypeValue, DateTime aDate)
    {
      if (!fCommisionLookup.ContainsKey(aDelTypeValue))
        return new DAL_EN_Transaction_Fee();

      double fee = anAmount * fCommisionLookup[aDelTypeValue];
      return ProcessDalTransactionFee(anOrderId, fee, Ref_Transaction_Type.Delivery, aDate);
    }

  }
}
