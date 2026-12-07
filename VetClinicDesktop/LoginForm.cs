using System;
using System.Drawing;
using System.Windows.Forms;
using VetClinic.Services;

namespace VetClinicDesktop
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
           

            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Staff");
            cmbRole.SelectedIndex = 1;

            this.Load += (s, e) => SetupAestheticNavAndCenter();
        }
        protected override void OnPaintBackground(PaintEventArgs e)
{
    if (this.BackgroundImage != null)
    {
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
        e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

        // Aspect ratio barkarar rakhte hue full screen cover karega (no stretching!)
        float imgRatio = (float)BackgroundImage.Width / BackgroundImage.Height;
        float formRatio = (float)ClientSize.Width / Math.Max(1, ClientSize.Height);

        int drawW, drawH, drawX, drawY;
        if (formRatio > imgRatio)
        {
            drawW = ClientSize.Width;
            drawH = (int)(ClientSize.Width / imgRatio);
            drawX = 0;
            drawY = (ClientSize.Height - drawH) / 2;
        }
        else
        {
            drawH = ClientSize.Height;
            drawW = (int)(ClientSize.Height * imgRatio);
            drawX = (ClientSize.Width - drawW) / 2;
            drawY = 0;
        }

        e.Graphics.DrawImage(BackgroundImage, drawX, drawY, drawW, drawH);
    }
    else
    {
        base.OnPaintBackground(e);
    }
}
        private void SetupAestheticNavAndCenter()
        {
            // 1. Card ko clean Square (285 x 285) banakar exact dead-center mein rakhein
            pnlFrosted.Size = new Size(285, 285);
            pnlFrosted.CornerRadius = 22;
            pnlFrosted.FrostOpacity = 165;
            pnlFrosted.Location = new Point(
                (this.ClientSize.Width - pnlFrosted.Width) / 2,
                (this.ClientSize.Height - pnlFrosted.Height) / 2
            );

            // 2. Card ke andar cool slate-charcoal color theory & balanced spacing apply karein
            Color obsidianSlate = Color.FromArgb(30, 36, 43);
            Color softIceInput = Color.FromArgb(245, 248, 252);
            Color mutedStoneLine = Color.FromArgb(130, 142, 156);
            Color charcoalAccent = Color.FromArgb(38, 45, 54);

            int padX = 32;
            int innerW = pnlFrosted.Width - (padX * 2); // 221px

            lblTitle.ForeColor = obsidianSlate;
            lblTitle.Location = new Point(15, 20);
            lblTitle.Size = new Size(pnlFrosted.Width - 30, 30);

            cmbRole.BackColor = softIceInput;
            cmbRole.ForeColor = obsidianSlate;
            cmbRole.Location = new Point(padX, 64);
            cmbRole.Size = new Size(innerW, 29);

            txtUsername.BackColor = softIceInput;
            txtUsername.ForeColor = obsidianSlate;
            txtUsername.Location = new Point(padX, 108);
            txtUsername.Size = new Size(innerW, 22);

            pnlUserLine.BackColor = mutedStoneLine;
            pnlUserLine.Location = new Point(padX, 132);
            pnlUserLine.Size = new Size(innerW, 1);

            txtPassword.BackColor = softIceInput;
            txtPassword.ForeColor = obsidianSlate;
            txtPassword.Location = new Point(padX, 152);
            txtPassword.Size = new Size(innerW, 22);

            pnlPassLine.BackColor = mutedStoneLine;
            pnlPassLine.Location = new Point(padX, 176);
            pnlPassLine.Size = new Size(innerW, 1);

            btnLogin.BackColor = charcoalAccent;
            btnLogin.ForeColor = Color.FromArgb(248, 250, 252);
            btnLogin.Location = new Point(padX, 210);
            btnLogin.Size = new Size(innerW, 38);

            // 3. Brand + Top-right links ko cool slate frosted pills mein set karein
            lblBrand.ForeColor = obsidianSlate;

            Label[] navLabels = { lblHome, lblAbout, lblService, lblContact };
            int rightX = this.ClientSize.Width - 28;
            int baseY = 16;

            for (int i = navLabels.Length - 1; i >= 0; i--)
            {
                Label lbl = navLabels[i];
                lbl.Font = new Font("Segoe UI", 8.2F, FontStyle.Bold);
                lbl.ForeColor = obsidianSlate;
                lbl.AutoSize = false;
                lbl.TextAlign = ContentAlignment.MiddleCenter;

                int pillW = TextRenderer.MeasureText(lbl.Text, lbl.Font).Width + 20;
                int pillH = 26;
                rightX -= pillW;

                FrostedPanel pill = new FrostedPanel
                {
                    Size = new Size(pillW, pillH),
                    Location = new Point(rightX, baseY),
                    CornerRadius = 13,
                    FrostOpacity = 115,
                    Cursor = Cursors.Hand
                };

                lbl.Parent = pill;
                lbl.Dock = DockStyle.Fill;
                lbl.BackColor = Color.Transparent;

                void OnEnter(object? s, EventArgs e)
                {
                    pill.Top = baseY - 2;
                    pill.FrostOpacity = 185;
                }

                void OnLeave(object? s, EventArgs e)
                {
                    pill.Top = baseY;
                    pill.FrostOpacity = 115;
                }

                pill.MouseEnter += OnEnter;
                pill.MouseLeave += OnLeave;
                lbl.MouseEnter += OnEnter;
                lbl.MouseLeave += OnLeave;

                this.Controls.Add(pill);
                pill.BringToFront();

                rightX -= 8;
            }

            pnlFrosted.InvalidateCache();
            this.ActiveControl = txtUsername;
        }
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            try
            {
                if (cmbRole.SelectedItem?.ToString() == "Admin")
                {
                    if(user == "admin" && pass == "admin123")
    {
                        AdminForm adminForm = new AdminForm();
                        this.Hide();
                        adminForm.ShowDialog();
                        this.Show();
                    }
    else
                    {
                        MessageBox.Show("Wrong login details");
                    }
                }
                else
                {
                    StaffServices staffService = new StaffServices();
                    if (staffService.StaffLogin(user, pass))
                    {
                        StaffForm staffForm = new StaffForm();
                        this.Hide();
                        staffForm.ShowDialog();
                        this.Show();
                    }
                    else
                    {
                        MessageBox.Show("Wrong login details");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void frostedPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void pnlFrosted_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblHome_Click(object sender, EventArgs e)
        {

        }
    }
}