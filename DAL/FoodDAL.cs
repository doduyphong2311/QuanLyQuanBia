using QuanLyQuanBia.GUI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanBia.DAL
{
    public class FoodDAL
    {
        private static FoodDAL instance;
        public static FoodDAL Instance
        {
            get { if (instance == null) instance = new FoodDAL(); return instance; }
            private set { instance = value; }
        }
        private FoodDAL() { }

        public List<Food> GetFoodByCategoryID(int id)
        {
            List<Food> list = new List<Food>();
            string query = "SELECT * FROM dbo.Food WHERE idCategory = " + id;
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                Food food = new Food(item);
                list.Add(food);
            }
            return list;
        }

        public List<Food> GetListFood()
        {
            List<Food> list = new List<Food>();
            string query = "SELECT * FROM dbo.Food";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                Food food = new Food(item);
                list.Add(food);
            }
            return list;
        }

        public bool InsertFood(string name, int id, float price)
        {
            string query = string.Format("INSERT dbo.Food (name, idCategory, price) VALUES (N'{0}', {1}, {2})", name, id, price);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool UpdateFood(int idFood, string name, int id, float price)
        {
            string query = string.Format("UPDATE dbo.Food SET name = N'{0}', idCategory = {1}, price = {2} WHERE id = {3}", name, id, price, idFood);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool DeleteFood(int id)
        {
            string deleteBillInfo = "DELETE FROM BillInfo WHERE idFood = @id";
            DataProvider.Instance.ExecuteNonQuery(deleteBillInfo, new object[] { id });

            string query = "DELETE FROM Food WHERE id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });

            return result > 0;
        }

        public List<Food> SearchFoodByName(string name)
        {
            List<Food> listfood = new List<Food>();
            string query = "SELECT * FROM dbo.Food WHERE name COLLATE Latin1_General_CI_AI LIKE @name";

            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { "%" + name + "%" });
            foreach (DataRow item in data.Rows)
            {
                Food food = new Food(item);
                listfood.Add(food);
            }
            return listfood;
        }
    }
}
