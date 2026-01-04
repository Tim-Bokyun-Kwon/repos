using M3.Dal.App.ErrorLog;
using M3.Dal.Entity;
using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Timers;

namespace M3.Dal.Harness
{
    public enum OperationMode
    {
        Debug = 0,
        Production = 1,
        Remote = 2
    }

    public enum DBChangeType
    {
        Update = 1,
        Insert = 2,
        Delete = 3
    }



    public class DalHarness : IDisposable
    {
        public static OperationMode OPERATION_MODE = OperationMode.Production;
        private const int COMMAND_EXECUTION_TIMEOUT = 500;
        public bool ThrowException { get; set; }

        private static System.Timers.Timer backupTimer;
        private static void BackupDatabase(object sender, ElapsedEventArgs e)
        {
            string backupQuery = DBBackupQuery.BackupQuery();
            var files = System.IO.Directory.GetFiles(DBBackupQuery.Path);
            DateTime oneMonthAgo = DateTime.Now.AddMonths(-1);
            List<string> fileNamesToBeDeleted = new List<string>();
            foreach (var file in files)
            {
                var creationTime = System.IO.File.GetCreationTime(file);
                if (oneMonthAgo.CompareTo(creationTime) > 0)
                {
                    fileNamesToBeDeleted.Add(file);
                }
            }
            foreach (var file in fileNamesToBeDeleted)
            {
                System.IO.File.Delete(file);
            }

            using (DalHarness harness = new DalHarness())
            {
                harness.Execute(backupQuery);
            }
        }

        private SqlConnection fConnection;
        private SqlConnection Connection
        {
            get
            {
                if (fConnection == null)
                {
                    fConnection = CreateConnection(false);
                }
                else if (fConnection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#Create connection, current state: {fConnection.State}");
                    fConnection.Dispose();
                    fConnection = CreateConnection(false);
                }

                return fConnection;
            }
        }

        private int m_connectionTryCount = 0;
        private SqlConnection CreateConnection(bool IsRecursive)
        {
            SqlConnection connection = null;
            if (!IsRecursive)
                m_connectionTryCount = 0;

            try
            {
                connection = new SqlConnection(fConnectionString);
                connection.Open();

                if (connection.State != ConnectionState.Open && !IsRecursive && m_connectionTryCount < MAX_COUNT)
                {
                    connection.Dispose();
                    Thread.Sleep(SLEEP_TIME);

                    m_connectionTryCount++;
                    return CreateConnection(true);
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"Exception, {nameof(CreateConnection)} Method:{e.Message}");
                ErrorLog.LogError(e);
                if (IsRecursive && m_connectionTryCount >= MAX_COUNT)
                    return connection;

                Thread.Sleep(DEEP_SLEEP_TIME);
                m_connectionTryCount++;
                return CreateConnection(true);
            }

            return connection;
        }

        private static string fConnectionString;
        public static string ConnectionString => fConnectionString;
        private static object ThemeMaxLock;
        private static Dictionary<string, object> MaxLock;
        private static Dictionary<string, int> fCache;
        private static Dictionary<string, DalEntity> fDalEntities;
        private SQL_Query_Generator fSQLGenerator;

        private const int MAX_COUNT = 3;
        private const int SLEEP_TIME = 300;
        private const int DEEP_SLEEP_TIME = 1000;

        public static void RegisterTheme(string aThemeName, DalEntity entity)
        {
            if (string.IsNullOrEmpty(aThemeName))
                return;

            lock (ThemeMaxLock)
            {
                MaxLock[aThemeName] = new object();
                fDalEntities[aThemeName] = entity;
            }
        }

        public DalEntity CreateEntityByTableName(string tableName)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                return null;

            object themeLock = GetThemeLock(tableName);
            lock (themeLock)
            {
                if (fDalEntities.ContainsKey(tableName))
                {
                    return fDalEntities[tableName].Clone();
                }
                return null;
            }
        }

        public DalHarness()
        {
            fSQLGenerator = new SQL_Query_Generator();
        }

        static DalHarness()
        {
            ThemeMaxLock = new object();
            MaxLock = new Dictionary<string, object>();
            fCache = new Dictionary<string, int>();
            fDalEntities = new Dictionary<string, DalEntity>();
        }


        public static void RegisterConnectionString(string aConnectionString)
        {
            fConnectionString = aConnectionString;

            backupTimer = new System.Timers.Timer();
            backupTimer.Interval = 2 * 60 * 60 * 1000;//every 2hours
            backupTimer.Elapsed += BackupDatabase;
            backupTimer.Start();
        }

        private void DecorateColumns(DataTable aTable, SqlDataReader reader)
        {
            for (int idx = 0; idx < reader.FieldCount; idx++)
            {
                string columnName = reader.GetName(idx);
                aTable.Columns.Add(new DataColumn(columnName));
            }
        }


        public DataTable Execute(string aSql)
        {
            DataTable result = new DataTable();
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"connetion is null or Current State({Connection.State}) is not open.");
                    return result;

                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return Execute(aSql);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = aSql;
                    command.Connection = Connection;
                    command.CommandTimeout = COMMAND_EXECUTION_TIMEOUT;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        DecorateColumns(result, reader);
                        while (reader.Read())
                        {
                            DataRow row = result.NewRow();
                            for (int idx = 0; idx < reader.FieldCount; idx++)
                            {
                                string columnName = reader.GetName(idx);
                                row[idx] = reader[idx];
                            }
                            result.Rows.Add(row);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"Exception, {nameof(Execute)} Method:{e.Message}");
                ErrorLog.LogMessage(aSql);
                ErrorLog.LogError(e);
                if (ThrowException)
                {
                    throw;
                }
            }

            return result;
        }


        public List<DalEntity> ReadEntities(DalEntity aDalEntity, List<FilterOption> aFilters = null, SortOption aSortOption = null)
        {
            List<DalEntity> result = new List<DalEntity>();

            if (aDalEntity == null)
            {
                ErrorLog.LogMessage($"#Read aDalEntity is null, table name is {aDalEntity.TableName}");
                return result;
            }

            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"connetion is null or Current State({Connection.State}) is not open.");

                    return result;

                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return ReadEntities(aDalEntity, aFilters, aSortOption);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetReadQuery(aDalEntity, aFilters, aSortOption);
                    command.Connection = Connection;
                    command.CommandTimeout = COMMAND_EXECUTION_TIMEOUT;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DalEntity newEntity = aDalEntity.Clone();
                            foreach (string key in aDalEntity.Fields.Keys)
                            {
                                object value = reader[key];
                                //fld.Value.IsInit = true;
                                newEntity.Fields[key].IsInit = true;
                                newEntity.Fields[key].ValueAsString = value.ToString();
                            }

                            result.Add(newEntity);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"Exception, {nameof(ReadEntities)} Method:{e.Message}");
                ErrorLog.LogMessage(aDalEntity.GetLogInfo());
                ErrorLog.LogError(e);
                if (ThrowException)
                {
                    throw;
                }
            }


            return result;
        }


        public DalEntity Read(DalEntity aDalEntity, List<FilterOption> aFilters = null, SortOption aSortOption = null)
        {
            if (aDalEntity == null)
            {
                ErrorLog.LogMessage($"#Read aDalEntity is null, table name is {aDalEntity.TableName}");
                return aDalEntity;
            }

            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#Read connetion is null or Current State({Connection.State}) is not open.");
                    return aDalEntity;
                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return Read(aDalEntity, aFilters, aSortOption);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetReadQuery(aDalEntity, aFilters, aSortOption);
                    command.Connection = Connection;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            foreach (KeyValuePair<string, DalField> fld in aDalEntity.Fields)
                            {
                                object value = reader[fld.Key];
                                fld.Value.IsInit = true;
                                if (value == DBNull.Value)
                                    continue;

                                if (fld.Value is DalField_Image dalField_Image)
                                {
                                    fld.Value.ValueAsString = dalField_Image.ValueAsString;
                                }
                                else
                                {
                                    fld.Value.ValueAsString = value.ToString();
                                }
                            }
                        }
                        else
                        {
                            aDalEntity.Key = DalConst.KEY_UNDEFINED;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                aDalEntity.Key = DalConst.KEY_UNDEFINED;
                ErrorLog.LogMessage($"Exception, {nameof(Read)} Method:{e.Message}");
                ErrorLog.LogMessage(aDalEntity.GetLogInfo());
                ErrorLog.LogError(e);
                if (ThrowException)
                {
                    throw;
                }
            }

            return aDalEntity;
        }

        /// <summary>
        /// Update entity if the entity exists, if not, the entity will be inserted
        /// </summary>
        /// <returns></returns>
        public bool Update(DalEntity aDalEntity)
        {
            if (aDalEntity == null || aDalEntity.Key == DalConst.KEY_UNDEFINED || !aDalEntity.HasFieldChanged)
                return false;

            DalEntity entityRead = Read(aDalEntity.Clone());
            if (entityRead.Key == DalConst.KEY_UNDEFINED)
            {
                DalEntity entityInsert = Insert(aDalEntity);
                return entityInsert.Key != DalConst.KEY_UNDEFINED;
            }

            DAL_EN_DBRecords dBRecords = new DAL_EN_DBRecords();
            dBRecords.Entity_Before.Value = entityRead.ToJson().ToString();
            dBRecords.ChangeType.Value = (int)DBChangeType.Update;
            dBRecords.DATE.Value = DateTime.Now;
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#Update connetion is null or Current State({Connection.State}) is not open.");
                    return false;
                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return Update(aDalEntity);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetUpdateQuery(aDalEntity);
                    if (string.IsNullOrEmpty(command.CommandText))
                        return false;

                    command.Connection = Connection;
                    foreach (DalField fld in new List<DalField>(aDalEntity.Fields.Values).FindAll(x => x.IsChanged))
                    {
                        dBRecords.FieldsChanged.Value += string.IsNullOrEmpty(dBRecords.FieldsChanged.Value) ? "" : ",";
                        dBRecords.FieldsChanged.Value += fld.FieldName;
                        if (fld is DalField_Image)
                        {
                            DalField_Image fldImage = fld as DalField_Image;
                            command.Parameters.Add(new SqlParameter(fld.FieldName, fldImage.Value));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter(fld.FieldName, fld.ValueAsString));
                        }
                    }
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.RecordsAffected > 0)
                        {
                            dBRecords.Entity_After.Value = aDalEntity.ToJson().ToString();
                            return true;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"Exception, {nameof(Update)} Method:{e.Message}");
                ErrorLog.LogMessage(aDalEntity.GetLogInfo());
                ErrorLog.LogError(e);
                if (ThrowException)
                {
                    throw;
                }
            }
            finally
            {
                if (aDalEntity.TableName != dBRecords.TableName && !dBRecords.Entity_After.IsNull)
                {
                    Insert(dBRecords);
                }
            }

            return false;
        }

        private object GetThemeLock(string aTableName)
        {
            lock (ThemeMaxLock)
            {
                if (!MaxLock.ContainsKey(aTableName))
                {
                    MaxLock[aTableName] = new object();
                    ErrorLog.LogMessage($"MaxLock Created:{aTableName}");
                }

                return MaxLock[aTableName];

            }
        }


        public int GetMaxKeyFromCache(string aTableName)
        {
            object themeLock = GetThemeLock(aTableName);

            lock (themeLock)
            {
                try
                {
                    if (!fCache.ContainsKey(aTableName))
                    {
                        //ErrorLog.LogMessage($"Retrieved MaxKey:{aTableName}");
                        fCache[aTableName] = GetMaxKey(aTableName);
                    }

                    return ++fCache[aTableName];
                }
                catch (Exception ex)
                {
                    ErrorLog.LogErrorInFile(ex, $"Error Occurred from GetMaxKeyFromCache, ThemeName:{aTableName}");
                    fCache[aTableName] = GetMaxKey(aTableName);

                    return ++fCache[aTableName];
                }
            }
        }

        public DalEntity Insert(DalEntity aDalEntity)
        {
            if (aDalEntity == null)
                return aDalEntity;


            int pKey = aDalEntity.Key != DalConst.KEY_UNDEFINED ? aDalEntity.Key : GetMaxKeyFromCache(aDalEntity.TableName);

            DalField_Integer FLD_PKEY = aDalEntity.Fields[aDalEntity.KeyFieldName] as DalField_Integer;
            if (FLD_PKEY != null)
            {
                FLD_PKEY.Value = pKey;
            }
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#Insert connetion is null or Current State({Connection.State}) is not open.");
                    return aDalEntity;

                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return Insert(aDalEntity);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetInsertQuery(aDalEntity);
                    command.Connection = Connection;
                    foreach (DalField fld in new List<DalField>(aDalEntity.Fields.Values).FindAll(x => !x.IsNull))
                    {
                        if (fld is DalField_Image dalField_Image)
                        {
                            DalField_Image fldImage = fld as DalField_Image;
                            var parameter = new SqlParameter(fld.FieldName, SqlDbType.Image, 0);
                            parameter.Value = dalField_Image.Value;
                            command.Parameters.Add(parameter);
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter(fld.FieldName, fld.ValueAsString));
                        }
                    }

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.RecordsAffected > 0)
                        {
                            return aDalEntity;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                FLD_PKEY.Value = DalConst.KEY_UNDEFINED;
                ErrorLog.LogMessage($"Exception, {nameof(Insert)} Method:{e.Message}");
                ErrorLog.LogMessage(aDalEntity.GetLogInfo());
                ErrorLog.LogError(e);
                if (ThrowException)
                {
                    throw;
                }
            }
            finally
            {
                if (aDalEntity.Key != DalConst.KEY_UNDEFINED && !(aDalEntity is DAL_EN_DBRecords))
                {
                    DAL_EN_DBRecords dBRecords = new DAL_EN_DBRecords();
                    dBRecords.Entity_After.Value = aDalEntity.ToJson().ToString();
                    dBRecords.ChangeType.Value = (int)DBChangeType.Insert;
                    dBRecords.DATE.Value = DateTime.Now;

                    Insert(dBRecords);
                }
            }

            FLD_PKEY.Value = DalConst.KEY_UNDEFINED;

            return aDalEntity;
        }


        public int Delete(DalEntity aDalEntity)
        {
            if (aDalEntity == null || aDalEntity.Key == DalConst.KEY_UNDEFINED)
                return DalConst.KEY_UNDEFINED;

            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#Delete connetion is null or Current State({Connection.State}) is not open.");
                    return DalConst.KEY_UNDEFINED;
                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return Delete(aDalEntity);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetDeleteQuery(aDalEntity);
                    command.Connection = Connection;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.RecordsAffected;
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.LogMessage($"Exception, {nameof(Delete)} Method:{e.Message}");
                ErrorLog.LogMessage(aDalEntity.GetLogInfo());
                ErrorLog.LogError(e);
                return DalConst.KEY_UNDEFINED;
            }
            finally
            {
                if (!(aDalEntity is DAL_EN_DBRecords))
                {
                    DAL_EN_DBRecords dBRecords = new DAL_EN_DBRecords();
                    dBRecords.Entity_Before.Value = aDalEntity.ToJson().ToString();
                    dBRecords.ChangeType.Value = (int)DBChangeType.Delete;
                    dBRecords.DATE.Value = DateTime.Now;

                    Insert(dBRecords);
                }
            }
        }


        private int GetMaxKey(string aTableName)
        {
            try
            {
                if (Connection == null || Connection.State != ConnectionState.Open)
                {
                    ErrorLog.LogMessage($"#GetMaxKey connetion is null or Current State({Connection.State}) is not open.");
                    return DalConst.KEY_UNDEFINED;
                    //Thread.Sleep(DEEP_SLEEP_TIME);
                    //return GetMaxKey(aTableName);
                }

                using (SqlCommand command = new SqlCommand())
                {
                    command.CommandText = fSQLGenerator.GetMaxKey(aTableName);
                    command.Connection = Connection;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        lock (MaxLock)
                        {
                            if (reader.Read())
                            {
                                try
                                {
                                    return reader.GetInt32(0);
                                }
                                catch (Exception innerE)
                                {
                                    innerE.ToString();
                                    return 0;
                                }
                            }
                        }
                    }
                }

                return 0;
            }
            catch (Exception e)
            {
                e.ToString();

                return 0;
            }
        }


        public void Dispose()
        {
            if (fConnection != null)
            {
                //fConnection.Close();
                fConnection.Dispose();
            }

            //GC.SuppressFinalize(this);
        }
    }
}
