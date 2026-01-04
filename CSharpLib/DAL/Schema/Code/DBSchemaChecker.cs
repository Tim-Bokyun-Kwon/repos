using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using System;

namespace M3.Dal.Harness
{
    public class DBSchemaChecker
    {
        private static bool HarnessCustomSchemaCheck()
        {
            DAL_EN_DBRecords _DBRecords = new DAL_EN_DBRecords();
            try
            {
                using (DalHarness harness = new DalHarness())
                {
                    harness.ThrowException = true;
                    harness.Read(_DBRecords);
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"{_DBRecords.TableName} table does not matched with actual database.");
                ErrorLog.LogError(e, noDBLog: false);
                return false;
            }

            return true;
        }

        public static bool CheckDatabaseSchema()
        {
            if (!HarnessCustomSchemaCheck())
                return false;

            bool result = true;
            Type[] entityTypes = typeof(DAL_EN_Users).Assembly.GetTypes();
            using (DalHarness harness = new DalHarness())
            {
                harness.ThrowException = true;
                foreach (Type type in entityTypes)
                {
                    DalEntity entity = Activator.CreateInstance(type) as DalEntity;
                    if (entity != null)
                    {
                        try
                        {
                            harness.Read(entity);
                        }
                        catch (Exception e)
                        {
                            ErrorLog.LogMessage($"{entity.TableName} table does not matched with actual database.");
                            ErrorLog.LogError(e, noDBLog: false);
                            return result = false;
                        }
                    }
                }
            }

            return result;
        }
    }
}
