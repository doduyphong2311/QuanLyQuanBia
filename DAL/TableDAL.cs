using QuanLyQuanBia.GUI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanBia.DAL
{
    public class TableDAL
    {
            private static TableDAL instance;
            public static TableDAL Instance
            {
                get
                {
                    if (instance == null)
                    {
                        instance = new TableDAL();
                    }
                    return TableDAL.instance;
                }
                private set
                {
                    TableDAL.instance = value;
                }
            }

        public static int TableWidth = 130;
        public static int TableHeight = 130;
        private TableDAL() { }
        public List<Table> LoadTableList()
        {
            List<Table> tableList = new List<Table>();

            DataTable data = DataProvider.Instance.ExecuteQuery("EXEC USP_GetTableList");
            foreach (DataRow item in data.Rows)
            {
                Table table = new Table(item);
                tableList.Add(table);
            }

            return tableList;
        }
        public void SwitchTable(int id1, int id2)
        {
            string query = "EXEC USP_SwitchTable @idTable1 , @idTable2";
            DataProvider.Instance.ExecuteNonQuery(query, new object[] { id1, id2 });
        }


    }
}
