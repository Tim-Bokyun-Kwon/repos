using M3.Dal.Entity;
using M3.Dal.Fields;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Harness
{
    public class SQL_Query_Generator
    {

        private bool HasValidInput(DalField aField)
        {
            if (aField is DalField_DateTime && aField.ValueAsString == DateTime.MinValue.ToString())
                return false;

            return true;
        }
        public string GetUpdateQuery(DalEntity anEntity)
        {
            if (anEntity == null || anEntity.Key == DalConst.KEY_UNDEFINED)
                return string.Empty;

            string sql = string.Format(@"UPDATE {0}
		SET
			", anEntity.TableName);

            string setCaluse = string.Empty;
            foreach (DalField field in anEntity.Fields.Values)
            {
                if (field.IsChanged && HasValidInput(field))
                {
                    setCaluse += (string.IsNullOrEmpty(setCaluse) ? string.Empty : ", ") + $"{field.FieldName}='{field.ValueAsString}'";
                }
            }
            if (string.IsNullOrEmpty(setCaluse))
            {
                return string.Empty;
            }

            sql += setCaluse;
            sql += string.Format("WHERE ({0}='{1}')", anEntity.KeyFieldName, anEntity.Key);

            return sql;
        }

        public string GetReadQuery(DalEntity anEntity, List<FilterOption> aFilters, SortOption aSortOption)
        {
            if (anEntity == null)
                return string.Empty;

            string sql = string.Format("SELECT * FROM {0}", anEntity.TableName);
            string whereClause = " WHERE ";

            if (anEntity.Key != DalConst.KEY_UNDEFINED)
            {
                sql += whereClause + string.Format("({1} = {0})", anEntity.Key, anEntity.KeyFieldName);
            }

            if (anEntity.ParentKey != DalConst.KEY_UNDEFINED)
            {
                sql += string.Format(" {1} ({2} = {0})", anEntity.ParentKey, anEntity.Key > 0 ? "AND" : whereClause, anEntity.ParentFieldName);
            }

            string filterCaluse = string.Empty;
            if (aFilters != null && aFilters.Count > 0)
            {
                bool hasWhereClause = sql.IndexOf("WHERE") >= 0;
                foreach (FilterOption fOption in aFilters)
                {
                    filterCaluse += " " + (hasWhereClause ? FilterOption.ToString(fOption.OPBefore, string.Empty) : " WHERE ") + " (" + fOption.Field.FieldName + FilterOption.ToString(fOption.Operator, fOption.Field.ValueAsString) + ")";
                    hasWhereClause = true;
                }
                sql += filterCaluse;
            }

            if (aSortOption != null)
            {
                sql += string.Format("ORDER BY {0} {1}", aSortOption.Field.FieldName, aSortOption.Order);
            }


            return sql;
        }

        public string GetInsertQuery(DalEntity anEntity)
        {
            if (anEntity == null || anEntity.Key == DalConst.KEY_UNDEFINED)
                return string.Empty;

            string sql = string.Format("INSERT INTO {0}", anEntity.TableName);
            List<DalField> fieldWithvalues = new List<DalField>(anEntity.Fields.Values).FindAll(x => !x.IsNull);
            string fieldsClause = string.Format(" ({0})", string.Join(",", fieldWithvalues.ConvertAll(x => x.FieldName)));
            List<DalField> fields = new List<DalField>(anEntity.Fields.Values);
            List<string> fieldValues = fields.ConvertAll<string>(x => x.ValueAsString);
            string valuesDetails = string.Empty;
            foreach (DalField fld in anEntity.Fields.Values)
            {
                if (!fld.IsNull)
                {
                    valuesDetails += (string.IsNullOrEmpty(valuesDetails) ? string.Empty : ",") + string.Format("@{0}", fld.FieldName);
                }
            }

            string valuesClause = string.Format(" VALUES ({0})", valuesDetails);
            sql += fieldsClause + valuesClause;

            return sql;
        }

        public string GetDeleteQuery(DalEntity anEntity)
        {
            if (anEntity == null)
                return string.Empty;

            string sql = string.Format("DELETE\n FROM {0}", anEntity.TableName);
            string whereClause = "\nWHERE";

            if (anEntity.Key != DalConst.KEY_UNDEFINED)
            {
                whereClause += string.Format(" ({0}={1})", anEntity.KeyFieldName, anEntity.Key);
                return sql + whereClause;
            }
            else if (anEntity.ParentKey != DalConst.KEY_UNDEFINED)
            {
                whereClause += string.Format(" ({0}={1})", anEntity.ParentFieldName, anEntity.ParentKey);
                return sql + whereClause;
            }
            else
            {
                return string.Empty;
            }
        }

        public string GetMaxKey(string aTableName)
        {
            if (string.IsNullOrEmpty(aTableName))
                return string.Empty;

            return string.Format("SELECT MAX(PKEY) FROM {0}", aTableName);
        }
    }
}
