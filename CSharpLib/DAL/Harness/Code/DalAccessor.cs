//using M3.Dal.Entity;
//using System;
//using System.Collections.Generic;
//using System.Data.SqlClient;
//using System.Text;

//namespace M3.Dal.Harness
//{
//	public abstract class DalAccessor
//	{
//		private SqlConnection rConnection;
//		public int Key { get; set; }
//		public int ParentKey { get; set; }

//		public DalAccessor(SqlConnection aConnection)
//		{
//			rConnection = aConnection;
//		}

//		public void Update(DalEntity anEntity)
//		{
//			try
//			{
//				using (SqlCommand command = new SqlCommand())
//				{
//					command.CommandText = "select * from menu_test";
//					command.Connection = rConnection;
//					using (SqlDataReader reader = command.ExecuteReader())
//					{
//						while (reader.Read())
//						{

//						}
//					}
//				}
//			}
//			catch (Exception e)
//			{
//				e.ToString();
//			}
//		}

//		public void Insert(DalEntity anEntity)
//		{

//		}
//	}
//}
