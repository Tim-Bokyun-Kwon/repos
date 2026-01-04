using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace SCHEMA_GEN_CSHARP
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
            string[] files = System.IO.Directory.GetFiles("Schema", "*.xml");
            foreach (string fileName in files)
            {
                using (StringWriter writer = new StringWriter())
                using (StreamReader st = new StreamReader(fileName))
                {
                    List<FieldInfo> fields = new List<FieldInfo>();
                    string tableName = string.Empty;
                    writer.WriteLine(@"using M3.Dal.Fields;
using M3.Dal.Harness;
using System;
using System.Collections.Generic;
using System.Text;

namespace M3.Dal.Entity
{");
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
                            writer.WriteLine(string.Format("public class DAL_EN_{0} : DalEntity", tableName));
                            writer.WriteLine("{");


                            XmlAttribute themeIdAttr = rootNode.Attributes["ThemeId"];
                            if (themeIdAttr != null)
                            {
                                writer.WriteLine(string.Format("public const int ThemeId = {0};", themeIdAttr.Value));
                            }
                            writer.WriteLine(string.Format("public DAL_EN_{0}() : base(\"{0}\")", tableName));
                            writer.WriteLine("{");
                        }
                    }

                    writer.WriteLine("}");
                    writer.WriteLine();


                    writer.WriteLine(string.Format("static DAL_EN_{0}()", tableName));
                    writer.WriteLine("{");
                    writer.WriteLine(string.Format("DalHarness.RegisterTheme(\"{0}\", new DAL_EN_{0}());", tableName));
                    writer.WriteLine("}");

                    writer.WriteLine("protected override void RegisterFields()");
                    writer.WriteLine("{");
                    //for fields
                    foreach (XmlNode node in rootNode.ChildNodes)
                    {
                        FieldInfo fieldInfo = new FieldInfo();

                        //FOR TYPE
                        XmlAttribute typeAttr = node.Attributes["TYPE"];
                        XmlAttribute nameAttr = node.Attributes["Name"];
                        XmlAttribute KeyFieldName = node.Attributes["KeyFieldName"];
                        XmlAttribute parentFieldName = node.Attributes["ParentFieldName"];
                        XmlAttribute parentTableName = node.Attributes["ParentTableName"];
                        XmlAttribute parentValueColumnName = node.Attributes["ParentValueColumn"];
                        XmlAttribute isVisible = node.Attributes["IsVisible"];
                        if (typeAttr != null && nameAttr != null)
                        {
                            switch (typeAttr.Value)
                            {
                                case "INT":
                                    writer.WriteLine(string.Format("\tDalField_Integer fld{0} = new DalField_Integer(\"{0}\");", nameAttr.Value));
                                    break;
                                case "VARCHAR":
                                case "TEXT":
                                    writer.WriteLine(string.Format("\tDalField_String fld{0} = new DalField_String(\"{0}\", string.Empty);", nameAttr.Value));
                                    break;
                                case "FLOAT":
                                    writer.WriteLine(string.Format("\tDalField_Float fld{0} = new DalField_Float(\"{0}\");", nameAttr.Value));
                                    break;
                                case "IMAGE":
                                    writer.WriteLine(string.Format("\tDalField_Image fld{0} = new DalField_Image(\"{0}\", null);", nameAttr.Value));
                                    break;
                                case "DATETIME":
                                    writer.WriteLine(string.Format("\tDalField_DateTime fld{0} = new DalField_DateTime(\"{0}\");", nameAttr.Value));
                                    break;
                                case "BOOL":
                                    writer.WriteLine(string.Format("\tDalField_Boolean fld{0} = new DalField_Boolean(\"{0}\");", nameAttr.Value));
                                    break;
                            }
                            if (isVisible != null && !string.IsNullOrEmpty(isVisible.Value))
                            {
                                writer.WriteLine(string.Format("\tfld{0}.IsVisible = {1};", nameAttr.Value, isVisible.Value));
                            }

                            writer.WriteLine(string.Format("\tFields.Add(\"{0}\", fld{0});", nameAttr.Value));
                            writer.WriteLine(string.Format("\t{0} = fld{0};", nameAttr.Value));
                            if (!string.IsNullOrEmpty(KeyFieldName?.Value) && KeyFieldName.Value.Equals("true", StringComparison.CurrentCultureIgnoreCase))
                            {
                                writer.WriteLine(string.Format("\tKeyFieldName = \"{0}\";", nameAttr.Value));
                            }

                            if (parentFieldName != null && !string.IsNullOrEmpty(parentFieldName.Value) && parentFieldName.Value.Equals("true", StringComparison.CurrentCultureIgnoreCase))
                            {
                                writer.WriteLine(string.Format("\tParentFieldName = \"{0}\";", nameAttr.Value));
                            }

                            if (parentTableName != null && !string.IsNullOrEmpty(parentTableName.Value))
                            {
                                writer.WriteLine(string.Format("\t{0}.ParentTableName = \"{1}\";", nameAttr.Value, parentTableName.Value));
                            }

                            if (parentValueColumnName != null && !string.IsNullOrEmpty(parentValueColumnName.Value))
                            {
                                writer.WriteLine(string.Format("\t{0}.ParentValueColumn = \"{1}\";", nameAttr.Value, parentValueColumnName.Value));
                            }


                            writer.WriteLine();

                            fieldInfo.Name = nameAttr.Value;
                            fieldInfo.Type = typeAttr.Value;
                            fields.Add(fieldInfo);
                        }
                        else
                        {
                            continue;
                        }
                    }
                    writer.WriteLine("}");
                    writer.WriteLine();

                    string pubVaribale = string.Empty;
                    foreach (FieldInfo info in fields)
                    {
                        switch (info.Type)
                        {
                            case "INT":
                                pubVaribale = string.Format("public DalField_Integer {0} ", info.Name);
                                break;
                            case "VARCHAR":
                                pubVaribale = string.Format("public DalField_String {0} ", info.Name);
                                break;
                            case "FLOAT":
                                pubVaribale = string.Format("public DalField_Float {0} ", info.Name);
                                break;
                            case "IMAGE":
                                pubVaribale = string.Format("public DalField_Image {0} ", info.Name);
                                break;
                            case "DATETIME":
                                pubVaribale = string.Format("public DalField_DateTime {0} ", info.Name);
                                break;
                            case "BOOL":
                                pubVaribale = string.Format("public DalField_Boolean {0} ", info.Name);
                                break;
                        }
                        pubVaribale += "{ get; set; }";
                        writer.WriteLine(pubVaribale);
                        writer.WriteLine(string.Empty);
                    }
                    writer.WriteLine(string.Format(@"protected override DalEntity CreateEntity()"));
                    writer.WriteLine("{");
                    writer.WriteLine(string.Format("\t return new DAL_EN_{0}();", tableName));
                    writer.WriteLine("}");

                    writer.WriteLine("}");
                    writer.WriteLine("}");

                    string pathName = "DAL_EN_" + tableName + ".cs";
                    using (StreamWriter fs = new StreamWriter(pathName))//, FileMode.Create))
                    {
                        writer.Close();
                        fs.WriteLine(writer.ToString());
                    }
                }
            }
        }
    }
}
