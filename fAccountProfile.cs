using QuanLyQuanBia.DAL;
using QuanLyQuanBia.GUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanBia
{
    public partial class fAccountProfile : Form
    {
        private Account loginAccount;

        public Account LoginAccount
        {
            get { return loginAccount; }
            set
            {
                loginAccount = value;
                ChangeAccount(loginAccount);
            }
        }
        public fAccountProfile(Account acc)
        {
            InitializeComponent();
            this.LoginAccount = acc;
        }

        void ChangeAccount(Account acc)
        {
            txtDisplayName.Text = LoginAccount.DisplayName;
            txtUserName.Text = LoginAccount.Username;

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            string displayName = txtDisplayName.Text;
            string passWord = txtPassWord.Text;
            string newPass = txtNewPass.Text;
            string reEnterPass = txtReEnterPass.Text;

            // 🔥 chỉ đổi tên
            if (newPass == "")
            {
                AccountDAL.Instance.UpdateDisplayName(userName, displayName);

                LoginAccount.DisplayName = displayName;

                UpdateAccount?.Invoke(this, LoginAccount);

                MessageBox.Show("Cập nhật thành công!");
                return;
            }

            // 🔥 check nhập lại pass
            if (newPass != reEnterPass)
            {
                MessageBox.Show("Nhập lại mật khẩu không đúng!");
                return;
            }

            int result = AccountDAL.Instance.UpdateAccount(userName, displayName, passWord, newPass);

            if (result == 1)
            {
                LoginAccount.DisplayName = displayName;

                UpdateAccount?.Invoke(this, LoginAccount);

                MessageBox.Show("Cập nhật thành công!");
            }
            else if (result == 0)
            {
                MessageBox.Show("Sai mật khẩu!");
            }
            else if (result == -1)
            {
                MessageBox.Show("Mật khẩu mới không được trùng mật khẩu cũ!");
            }
        }

        private void txtExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public event EventHandler<Account> UpdateAccount;
    }
}
