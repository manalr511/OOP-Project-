using System.Drawing;
using System.Windows.Forms;

namespace VetClinicDesktop
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lblBrand = new Label();
            lblHome = new Label();
            lblAbout = new Label();
            lblService = new Label();
            lblContact = new Label();
            pnlFrosted = new FrostedPanel();
            lblTitle = new Label();
            cmbRole = new ComboBox();
            txtUsername = new TextBox();
            pnlUserLine = new Panel();
            txtPassword = new TextBox();
            pnlPassLine = new Panel();
            btnLogin = new Button();
            pnlFrosted.SuspendLayout();
            SuspendLayout();
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblBrand.ForeColor = Color.FromArgb(44, 36, 30);
            lblBrand.Location = new Point(36, 22);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(125, 31);
            lblBrand.TabIndex = 0;
            lblBrand.Text = "VETCLINIC";
            // 
            // lblHome
            // 
            lblHome.AutoSize = true;
            lblHome.BackColor = Color.Transparent;
            lblHome.Cursor = Cursors.Hand;
            lblHome.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHome.ForeColor = Color.FromArgb(44, 36, 30);
            lblHome.Location = new Point(664, 22);
            lblHome.Name = "lblHome";
            lblHome.Size = new Size(69, 25);
            lblHome.TabIndex = 1;
            lblHome.Text = "HOME";
            lblHome.Click += lblHome_Click;
            // 
            // lblAbout
            // 
            lblAbout.AutoSize = true;
            lblAbout.BackColor = Color.Transparent;
            lblAbout.Cursor = Cursors.Hand;
            lblAbout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAbout.ForeColor = Color.FromArgb(44, 36, 30);
            lblAbout.Location = new Point(739, 22);
            lblAbout.Name = "lblAbout";
            lblAbout.Size = new Size(76, 25);
            lblAbout.TabIndex = 2;
            lblAbout.Text = "ABOUT";
            // 
            // lblService
            // 
            lblService.AutoSize = true;
            lblService.BackColor = Color.Transparent;
            lblService.Cursor = Cursors.Hand;
            lblService.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblService.ForeColor = Color.FromArgb(44, 36, 30);
            lblService.Location = new Point(821, 22);
            lblService.Name = "lblService";
            lblService.Size = new Size(86, 25);
            lblService.TabIndex = 3;
            lblService.Text = "SERVICE";
            // 
            // lblContact
            // 
            lblContact.AutoSize = true;
            lblContact.BackColor = Color.Transparent;
            lblContact.Cursor = Cursors.Hand;
            lblContact.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblContact.ForeColor = Color.FromArgb(44, 36, 30);
            lblContact.Location = new Point(913, 22);
            lblContact.Name = "lblContact";
            lblContact.Size = new Size(99, 25);
            lblContact.TabIndex = 4;
            lblContact.Text = "CONTACT";
            // 
            // pnlFrosted
            // 
            pnlFrosted.BackColor = Color.FromArgb(245, 240, 232);
            pnlFrosted.Controls.Add(lblTitle);
            pnlFrosted.Controls.Add(cmbRole);
            pnlFrosted.Controls.Add(txtUsername);
            pnlFrosted.Controls.Add(pnlUserLine);
            pnlFrosted.Controls.Add(txtPassword);
            pnlFrosted.Controls.Add(pnlPassLine);
            pnlFrosted.Controls.Add(btnLogin);
            pnlFrosted.CornerRadius = 24;
            pnlFrosted.FrostOpacity = 1;
            pnlFrosted.Location = new Point(362, 127);
            pnlFrosted.Name = "pnlFrosted";
            pnlFrosted.Size = new Size(320, 290);
            pnlFrosted.TabIndex = 5;
            pnlFrosted.Paint += pnlFrosted_Paint;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 36, 30);
            lblTitle.Location = new Point(19, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(280, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LOGIN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbRole
            // 
            cmbRole.BackColor = Color.FromArgb(250, 246, 240);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FlatStyle = FlatStyle.Flat;
            cmbRole.Font = new Font("Segoe UI", 9.5F);
            cmbRole.ForeColor = Color.FromArgb(44, 36, 30);
            cmbRole.Location = new Point(35, 62);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(250, 33);
            cmbRole.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(250, 246, 240);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.ForeColor = Color.FromArgb(44, 36, 30);
            txtUsername.Location = new Point(35, 108);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(250, 27);
            txtUsername.TabIndex = 2;
            // 
            // pnlUserLine
            // 
            pnlUserLine.BackColor = Color.FromArgb(145, 128, 112);
            pnlUserLine.Location = new Point(35, 132);
            pnlUserLine.Name = "pnlUserLine";
            pnlUserLine.Size = new Size(250, 1);
            pnlUserLine.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 246, 240);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(44, 36, 30);
            txtPassword.Location = new Point(35, 154);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(250, 27);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // pnlPassLine
            // 
            pnlPassLine.BackColor = Color.FromArgb(145, 128, 112);
            pnlPassLine.Location = new Point(35, 178);
            pnlPassLine.Name = "pnlPassLine";
            pnlPassLine.Size = new Size(250, 1);
            pnlPassLine.TabIndex = 5;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ActiveCaption;
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.FromArgb(252, 249, 245);
            btnLogin.Location = new Point(35, 212);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(250, 40);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(959, 576);
            Controls.Add(lblBrand);
            Controls.Add(lblHome);
            Controls.Add(lblAbout);
            Controls.Add(lblService);
            Controls.Add(lblContact);
            Controls.Add(pnlFrosted);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Veterinary Clinic";
            pnlFrosted.ResumeLayout(false);
            pnlFrosted.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblBrand;
        private Label lblHome;
        private Label lblAbout;
        private Label lblService;
        private Label lblContact;
        private FrostedPanel pnlFrosted;
        private Label lblTitle;
        private ComboBox cmbRole;
        private TextBox txtUsername;
        private Panel pnlUserLine;
        private TextBox txtPassword;
        private Panel pnlPassLine;
        private Button btnLogin;
    }
}