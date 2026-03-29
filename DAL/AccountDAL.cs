using QuanLyQuanBia.GUI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanBia.DAL
{
    public class AccountDAL
    {
        private static AccountDAL instance;
        public static AccountDAL Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new AccountDAL();
                }
                return AccountDAL.instance;
            }
            private set
            {
                AccountDAL.instance = value;
            }
        }
        private AccountDAL() { }
        public bool Login(string username, string password)
        {
            string query = "EXEC USP_Login @UserName , @PassWord";
            DataTable result = DataProvider.Instance.ExecuteQuery(query, new object[] { username, password });
            return result.Rows.Count > 0;
        }

        public Account GetAccountByUserName(string username)
        {
            string query = "SELECT * FROM dbo.Account WHERE UserName = N'" + username + "'";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                return new Account(item);
            }
            return null;
        }

        public int UpdateAccount(string userName, string displayName, string passWord, string newPass)
        {
            string query = "EXEC USP_UpdateAccount @userName , @displayName , @passWord , @newPass";

            object result = DataProvider.Instance.ExecuteScalar(query, new object[] { userName, displayName, passWord, newPass });

            if (result == null)
                return -999; // lỗi bất thường

            return Convert.ToInt32(result);
        }

        public void UpdateDisplayName(string userName, string displayName)
        {
            string query = "UPDATE Account SET DisplayName = @displayName WHERE UserName = @userName";
            DataProvider.Instance.ExecuteNonQuery(query, new object[] { displayName, userName });
        }

        public DataTable GetListAccount()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT UserName, DisplayName, Type FROM dbo.Account");
        }

        public bool InsertAccount(string userName, string displayName, int type)
        {
            string query = string.Format("INSERT dbo.Account (UserName, DisplayName, Type) VALUES (N'{0}', N'{1}', {2})", userName, displayName, type);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool UpdateAccountAdmin(string name, string displayname, int type)
        {
            string query = string.Format("UPDATE dbo.Account SET DisplayName = N'{1}', Type = {2} WHERE UserName = N'{0}'", name, displayname, type);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool DeleteAccount(string name)
        {
            string query = string.Format("DELETE dbo.Account WHERE UserName = N'{0}'", name);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }

        public bool ResetPassword(string name)
        {
            string query = string.Format("UPDATE dbo.Account SET PassWord = N'0' WHERE UserName = N'{0}'", name);
            int result = DataProvider.Instance.ExecuteNonQuery(query);
            return result > 0;
        }
    }
}
