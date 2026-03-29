using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanBia.GUI
{
    public class Menu
    {
        private string foodName;
        private int count;
        private float price;
        private float tolalPrice;

        public string FoodName { get => foodName; set => foodName = value; }
        public int Count { get => count; set => count = value; }
        public float Price { get => price; set => price = value; }
        public float TolalPrice { get => tolalPrice; set => tolalPrice = value; }

        public Menu(string foodName, int count, float price, float tolalPrice = 0)
        {
            this.FoodName = foodName;
            this.Count = count;
            this.Price = price;
            this.TolalPrice = tolalPrice;
        }

        public Menu(DataRow row)
        {
            this.FoodName = row["name"].ToString();
            this.Count = (int)row["count"];
            this.Price = (float)Convert.ToDouble(row["price"].ToString());
            this.TolalPrice = (float)Convert.ToDouble(row["totalPrice"].ToString());
        }
    }
}
