namespace QuanLyQuanBia
{
    partial class fAccountProfile
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel2 = new Panel();
            txtUserName = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            txtDisplayName = new TextBox();
            label2 = new Label();
            panel3 = new Panel();
            txtPassWord = new TextBox();
            label3 = new Label();
            panel4 = new Panel();
            txtNewPass = new TextBox();
            label4 = new Label();
            panel5 = new Panel();
            txtReEnterPass = new TextBox();
            label5 = new Label();
            btnUpdate = new Button();
            txtExit = new Button();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.Controls.Add(txtUserName);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(12, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(443, 55);
            panel2.TabIndex = 1;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(179, 17);
            txtUserName.Name = "txtUserName";
            txtUserName.ReadOnly = true;
            txtUserName.Size = new Size(250, 27);
            txtUserName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 13);
            label1.Name = "label1";
            label1.Size = new Size(169, 28);
            label1.TabIndex = 0;
            label1.Text = "Tên Đăng Nhập: ";
            // 
            // panel1
            // 
            panel1.Controls.Add(txtDisplayName);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 73);
            panel1.Name = "panel1";
            panel1.Size = new Size(443, 55);
            panel1.TabIndex = 2;
            // 
            // txtDisplayName
            // 
            txtDisplayName.Location = new Point(179, 17);
            txtDisplayName.Name = "txtDisplayName";
            txtDisplayName.Size = new Size(250, 27);
            txtDisplayName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 13);
            label2.Name = "label2";
            label2.Size = new Size(142, 28);
            label2.TabIndex = 0;
            label2.Text = "Tên Hiển Thị: ";
            // 
            // panel3
            // 
            panel3.Controls.Add(txtPassWord);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(12, 134);
            panel3.Name = "panel3";
            panel3.Size = new Size(443, 55);
            panel3.TabIndex = 2;
            // 
            // txtPassWord
            // 
            txtPassWord.Location = new Point(179, 17);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.Size = new Size(250, 27);
            txtPassWord.TabIndex = 1;
            txtPassWord.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(13, 13);
            label3.Name = "label3";
            label3.Size = new Size(115, 28);
            label3.TabIndex = 0;
            label3.Text = "Mật Khẩu: ";
            // 
            // panel4
            // 
            panel4.Controls.Add(txtNewPass);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(12, 195);
            panel4.Name = "panel4";
            panel4.Size = new Size(443, 55);
            panel4.TabIndex = 3;
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(179, 17);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(250, 27);
            txtNewPass.TabIndex = 1;
            txtNewPass.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(13, 13);
            label4.Name = "label4";
            label4.Size = new Size(159, 28);
            label4.TabIndex = 0;
            label4.Text = "Mật Khẩu Mới: ";
            // 
            // panel5
            // 
            panel5.Controls.Add(txtReEnterPass);
            panel5.Controls.Add(label5);
            panel5.Location = new Point(12, 256);
            panel5.Name = "panel5";
            panel5.Size = new Size(443, 77);
            panel5.TabIndex = 4;
            // 
            // txtReEnterPass
            // 
            txtReEnterPass.Location = new Point(179, 17);
            txtReEnterPass.Name = "txtReEnterPass";
            txtReEnterPass.Size = new Size(250, 27);
            txtReEnterPass.TabIndex = 1;
            txtReEnterPass.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 13);
            label5.Name = "label5";
            label5.Size = new Size(159, 57);
            label5.TabIndex = 0;
            label5.Text = "Nhập Lại Mật Khẩu: ";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(222, 339);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 37);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập Nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtExit
            // 
            txtExit.Location = new Point(338, 339);
            txtExit.Name = "txtExit";
            txtExit.Size = new Size(94, 37);
            txtExit.TabIndex = 6;
            txtExit.Text = "Thoát";
            txtExit.UseVisualStyleBackColor = true;
            txtExit.Click += txtExit_Click;
            // 
            // fAccountProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(471, 385);
            Controls.Add(txtExit);
            Controls.Add(btnUpdate);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "fAccountProfile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông Tin Cá Nhân";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private TextBox txtUserName;
        private Label label1;
        private Panel panel1;
        private TextBox txtDisplayName;
        private Label label2;
        private Panel panel3;
        private TextBox txtPassWord;
        private Label label3;
        private Panel panel4;
        private TextBox txtNewPass;
        private Label label4;
        private Panel panel5;
        private TextBox txtReEnterPass;
        private Label label5;
        private Button btnUpdate;
        private Button txtExit;
    }
}