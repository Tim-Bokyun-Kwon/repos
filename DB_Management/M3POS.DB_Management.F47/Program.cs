using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace M3POS.DB_Management.F47
{
  class Program
  {
    public class FieldInfo
    {
      public string Name { get; set; }
      public string Type { get; set; }
      public bool IsNullable = true;
    }

    static void Main(string[] args)
    {
      string fConnectionString = ConfigurationManager.ConnectionStrings["SQLDBConnection"].ConnectionString;
      SqlConnection fConnection = new SqlConnection(fConnectionString);
      fConnection.Open();
      string[] files = System.IO.Directory.GetFiles("Schema", "*.xml");
      foreach (string fileName in files)
      {
        try
        {
          string sqlQuery = "CREATE TABLE ";
          using (StreamReader st = new StreamReader(fileName))
          {
            string tableName = string.Empty;

            string xml = st.ReadToEnd();
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(xml);

            XmlNode rootNode = doc.SelectSingleNode("Table");
            string nodeName = rootNode.Name;
            //for table name
            if (nodeName == "Table")
            {
              XmlAttribute nameAttr = rootNode.Attributes["Name"];
              if (nameAttr != null)
              {
                tableName = nameAttr.Value;
                sqlQuery += tableName + " (\n";
              }
            }

            if (string.IsNullOrEmpty(tableName))
            {
              return;
            }


            //for fields
            foreach (XmlNode node in rootNode.ChildNodes)
            {
              FieldInfo fieldInfo = new FieldInfo();

              //FOR TYPE
              XmlAttribute typeAttr = node.Attributes["TYPE"];
              XmlAttribute nameAttr = node.Attributes["Name"];
              XmlAttribute uniqueAttr = node.Attributes["UNIQUE"];
              if (typeAttr != null && nameAttr != null)
              {
                string datatype = typeAttr.Value;
                datatype = AdjustDataType(datatype, node);
                sqlQuery += string.Format("\t{0} {1}", nameAttr.Value, datatype);
                if (uniqueAttr != null)
                {
                  sqlQuery += " UNIQUE";
                }

                sqlQuery += ",\n";
              }

            }
            sqlQuery += ");";
          }

          using (SqlCommand command = new SqlCommand())
          {
            command.CommandText = sqlQuery;
            command.Connection = fConnection;
            using (SqlDataReader reader = command.ExecuteReader())
            {
              if (reader.RecordsAffected > 0)
              {

              }
            }
          }
        }
        catch (Exception e)
        {
          e.ToString();
        }
      }
    }

    private static string AdjustDataType(string aDataType, XmlNode aNode)
    {
      if (aDataType.Equals("VARCHAR"))
      {
        XmlAttribute length = aNode.Attributes["LENGTH"];
        if (length == null)
        {
          return aDataType + "(255)";
        }
        else
        {
          return aDataType + string.Format("({0})", length.Value);
        }
      }
      else if (aDataType.Equals("BOOL"))
      {
        return "BIT";
      }

      return aDataType;
    }
  }
}
