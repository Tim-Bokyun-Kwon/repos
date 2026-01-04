using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Threading.Tasks;

namespace M3.API.M3P.Services
{
    [ServiceContract]
    public interface IDalEntityService
    {
        [OperationContract]
        DalEntity GetDalEntity(DalEntity entity, List<FilterOption> filters);


        [OperationContract]
        void UpdateDalEntity(DalEntity entity, List<FilterOption> filters);
    }
}
