using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace M3.Dal.Harness
{
  public enum FieldOperator
  {
    None = 0,
    Equal,
    GraterThan,
    GraterThanEqual,
    LessThan,
    LessThanEqual,
    And,
    Or,
    IsNull,
    NotNull,
    In,
    NotIn
  }

  public enum SourtOrder
  {
    Asc,
    Desc
  }
}
