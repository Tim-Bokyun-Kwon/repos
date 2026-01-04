using M3.Dal.Entity;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace M3.API.M3P.Services
{
    public class DalEntityService : IDalEntityService
    {

        private DalEntity ReadEntity(DalEntity entity, List<FilterOption> filters)
        {
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    return harness.Read(entity, filters);
                }
            }
            catch (Exception e)
            {

                return null;
            }
        }

        private void InsertEntity(DalEntity entity)
        {
            using (DalHarness harness = new DalHarness())
            {
                harness.Insert(entity);
            }
        }


        DalEntity IDalEntityService.GetDalEntity(DalEntity entity, List<FilterOption> filters)
        {
            return ReadEntity(entity, filters);
        }

        /// <summary>
        /// Update if entity exists, otherwise, insert new entity.
        /// </summary>
        void IDalEntityService.UpdateDalEntity(DalEntity entity, List<FilterOption> filters)
        {
            DalEntity entityFound = ReadEntity(entity, filters);
            if (entityFound == null)
            {
                InsertEntity(entity);
            }
        }
    }
}
