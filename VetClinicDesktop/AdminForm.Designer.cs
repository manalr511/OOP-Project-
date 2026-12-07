namespace VetClinicDesktop
{
    partial class AdminForm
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

        private Panel pnlMenu;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Panel pnlContent;
        private Label lblTitle;
        private DataGridView dgvAdmin;

        // 1. View All Pets Panel
        private Panel pnlViewAll;
        private Label lblViewAllInfo;

        // 2. Search Pet Panel
        private Panel pnlSearchPet;
        private Label lblSearchPet;
        private TextBox txtSearchPet;
        private Button btnSearchPet;

        // 3. Update Pet Panel
        private Panel pnlUpdatePet;
        private Label lblUpdOldName;
        private TextBox txtUpdOldName;
        private Label lblUpdNewName;
        private TextBox txtUpdNewName;
        private Label lblUpdAge;
        private TextBox txtUpdAge;
        private Label lblUpdBreed;
        private TextBox txtUpdBreed;
        private Label lblUpdOwner;
        private TextBox txtUpdOwner;
        private Label lblUpdDisease;
        private TextBox txtUpdDisease;
        private Button btnUpdatePet;

        // 4. Delete Pet Panel
        private Panel pnlDeletePet;
        private Label lblDelPet;
        private TextBox txtDelPet;
        private Button btnDeletePet;

        // 5. View Appointments Panel
        private Panel pnlAppointments;
        private Label lblAppInfo;

        // 6. View Treatments Panel
        private Panel pnlTreatments;
        private Label lblTreatInfo;

        // 7. View Billing Records Panel
        private Panel pnlBilling;
        private Label lblBillInfo;

        // 8. View Assigned Vets Panel
        private Panel pnlAssignedVets;
        private Label lblVetInfo;

        // 9. View History Logs Panel
        private Panel pnlHistoryLogs;
        private Label lblHistoryInfo;

        // 10. Manage Staff Panel
        private Panel pnlManageStaff;
        private Label lblStaffName;
        private TextBox txtStaffName;
        private Label lblStaffRole;
        private TextBox txtStaffRole;
        private Label lblStaffUser;
        private TextBox txtStaffUser;
        private Label lblStaffPass;
        private TextBox txtStaffPass;
        private Button btnAddStaff;
        private Button btnDeleteStaff;
        private Button btnViewStaff;

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            pnlContent = new Panel();
            lblTitle = new Label();
            pnlViewAll = new Panel();
            lblViewAllInfo = new Label();
            pnlSearchPet = new Panel();
            lblSearchPet = new Label();
            txtSearchPet = new TextBox();
            btnSearchPet = new Button();
            pnlUpdatePet = new Panel();
            lblUpdOldName = new Label();
            txtUpdOldName = new TextBox();
            lblUpdNewName = new Label();
            txtUpdNewName = new TextBox();
            lblUpdAge = new Label();
            txtUpdAge = new TextBox();
            lblUpdBreed = new Label();
            txtUpdBreed = new TextBox();
            lblUpdOwner = new Label();
            txtUpdOwner = new TextBox();
            lblUpdDisease = new Label();
            txtUpdDisease = new TextBox();
            btnUpdatePet = new Button();
            pnlDeletePet = new Panel();
            lblDelPet = new Label();
            txtDelPet = new TextBox();
            btnDeletePet = new Button();
            pnlAppointments = new Panel();
            lblAppInfo = new Label();
            pnlTreatments = new Panel();
            lblTreatInfo = new Label();
            pnlBilling = new Panel();
            lblBillInfo = new Label();
            pnlAssignedVets = new Panel();
            lblVetInfo = new Label();
            pnlHistoryLogs = new Panel();
            lblHistoryInfo = new Label();
            pnlManageStaff = new Panel();
            lblStaffName = new Label();
            txtStaffName = new TextBox();
            lblStaffRole = new Label();
            txtStaffRole = new TextBox();
            lblStaffUser = new Label();
            txtStaffUser = new TextBox();
            lblStaffPass = new Label();
            txtStaffPass = new TextBox();
            btnAddStaff = new Button();
            btnDeleteStaff = new Button();
            btnViewStaff = new Button();
            dgvAdmin = new DataGridView();
            pnlMenu.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlViewAll.SuspendLayout();
            pnlSearchPet.SuspendLayout();
            pnlUpdatePet.SuspendLayout();
            pnlDeletePet.SuspendLayout();
            pnlAppointments.SuspendLayout();
            pnlTreatments.SuspendLayout();
            pnlBilling.SuspendLayout();
            pnlAssignedVets.SuspendLayout();
            pnlHistoryLogs.SuspendLayout();
            pnlManageStaff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdmin).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(40, 50, 65);
            pnlMenu.Controls.Add(button1);
            pnlMenu.Controls.Add(button2);
            pnlMenu.Controls.Add(button3);
            pnlMenu.Controls.Add(button4);
            pnlMenu.Controls.Add(button5);
            pnlMenu.Controls.Add(button6);
            pnlMenu.Controls.Add(button7);
            pnlMenu.Controls.Add(button8);
            pnlMenu.Controls.Add(button9);
            pnlMenu.Controls.Add(button10);
            pnlMenu.Controls.Add(button11);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(230, 620);
            pnlMenu.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(55, 68, 88);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(10, 10);
            button1.Name = "button1";
            button1.Size = new Size(210, 38);
            button1.TabIndex = 0;
            button1.Text = "1. View All Pets";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(55, 68, 88);
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = Color.White;
            button2.Location = new Point(10, 55);
            button2.Name = "button2";
            button2.Size = new Size(210, 38);
            button2.TabIndex = 1;
            button2.Text = "2. Search Pet";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(55, 68, 88);
            button3.FlatStyle = FlatStyle.Flat;
            button3.ForeColor = Color.White;
            button3.Location = new Point(10, 100);
            button3.Name = "button3";
            button3.Size = new Size(210, 38);
            button3.TabIndex = 2;
            button3.Text = "3. Update Pet Record";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(55, 68, 88);
            button4.FlatStyle = FlatStyle.Flat;
            button4.ForeColor = Color.White;
            button4.Location = new Point(10, 145);
            button4.Name = "button4";
            button4.Size = new Size(210, 38);
            button4.TabIndex = 3;
            button4.Text = "4. Delete Pet Record";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(55, 68, 88);
            button5.FlatStyle = FlatStyle.Flat;
            button5.ForeColor = Color.White;
            button5.Location = new Point(10, 190);
            button5.Name = "button5";
            button5.Size = new Size(210, 38);
            button5.TabIndex = 4;
            button5.Text = "5. View Appointments";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(55, 68, 88);
            button6.FlatStyle = FlatStyle.Flat;
            button6.ForeColor = Color.White;
            button6.Location = new Point(10, 235);
            button6.Name = "button6";
            button6.Size = new Size(210, 38);
            button6.TabIndex = 5;
            button6.Text = "6. View Treatment Records";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(55, 68, 88);
            button7.FlatStyle = FlatStyle.Flat;
            button7.ForeColor = Color.White;
            button7.Location = new Point(10, 280);
            button7.Name = "button7";
            button7.Size = new Size(210, 38);
            button7.TabIndex = 6;
            button7.Text = "7. View Billing Records";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(55, 68, 88);
            button8.FlatStyle = FlatStyle.Flat;
            button8.ForeColor = Color.White;
            button8.Location = new Point(10, 325);
            button8.Name = "button8";
            button8.Size = new Size(210, 38);
            button8.TabIndex = 7;
            button8.Text = "8. View Assigned Vets";
            button8.TextAlign = ContentAlignment.MiddleLeft;
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.BackColor = Color.FromArgb(55, 68, 88);
            button9.FlatStyle = FlatStyle.Flat;
            button9.ForeColor = Color.White;
            button9.Location = new Point(10, 370);
            button9.Name = "button9";
            button9.Size = new Size(210, 38);
            button9.TabIndex = 8;
            button9.Text = "9. View History Logs";
            button9.TextAlign = ContentAlignment.MiddleLeft;
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.BackColor = Color.FromArgb(55, 68, 88);
            button10.FlatStyle = FlatStyle.Flat;
            button10.ForeColor = Color.White;
            button10.Location = new Point(10, 415);
            button10.Name = "button10";
            button10.Size = new Size(210, 38);
            button10.TabIndex = 9;
            button10.Text = "10. Manage Staff";
            button10.TextAlign = ContentAlignment.MiddleLeft;
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button11
            // 
            button11.BackColor = Color.Firebrick;
            button11.FlatStyle = FlatStyle.Flat;
            button11.ForeColor = Color.White;
            button11.Location = new Point(10, 480);
            button11.Name = "button11";
            button11.Size = new Size(210, 38);
            button11.TabIndex = 10;
            button11.Text = "11. Logout";
            button11.TextAlign = ContentAlignment.MiddleLeft;
            button11.UseVisualStyleBackColor = false;
            button11.Click += button11_Click;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(pnlViewAll);
            pnlContent.Controls.Add(pnlSearchPet);
            pnlContent.Controls.Add(pnlUpdatePet);
            pnlContent.Controls.Add(pnlDeletePet);
            pnlContent.Controls.Add(pnlAppointments);
            pnlContent.Controls.Add(pnlTreatments);
            pnlContent.Controls.Add(pnlBilling);
            pnlContent.Controls.Add(pnlAssignedVets);
            pnlContent.Controls.Add(pnlHistoryLogs);
            pnlContent.Controls.Add(pnlManageStaff);
            pnlContent.Controls.Add(dgvAdmin);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(804, 620);
            pnlContent.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(15, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "1. View All Pets";
            // 
            // pnlViewAll
            // 
            pnlViewAll.BorderStyle = BorderStyle.FixedSingle;
            pnlViewAll.Controls.Add(lblViewAllInfo);
            pnlViewAll.Location = new Point(15, 50);
            pnlViewAll.Name = "pnlViewAll";
            pnlViewAll.Size = new Size(760, 60);
            pnlViewAll.TabIndex = 1;
            // 
            // lblViewAllInfo
            // 
            lblViewAllInfo.AutoSize = true;
            lblViewAllInfo.Location = new Point(15, 20);
            lblViewAllInfo.Name = "lblViewAllInfo";
            lblViewAllInfo.Size = new Size(292, 25);
            lblViewAllInfo.TabIndex = 0;
            lblViewAllInfo.Text = "Showing all registered pets in clinic:";
            // 
            // pnlSearchPet
            // 
            pnlSearchPet.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchPet.Controls.Add(lblSearchPet);
            pnlSearchPet.Controls.Add(txtSearchPet);
            pnlSearchPet.Controls.Add(btnSearchPet);
            pnlSearchPet.Location = new Point(15, 120);
            pnlSearchPet.Name = "pnlSearchPet";
            pnlSearchPet.Size = new Size(760, 65);
            pnlSearchPet.TabIndex = 2;
            // 
            // lblSearchPet
            // 
            lblSearchPet.AutoSize = true;
            lblSearchPet.Location = new Point(15, 22);
            lblSearchPet.Name = "lblSearchPet";
            lblSearchPet.Size = new Size(92, 25);
            lblSearchPet.TabIndex = 0;
            lblSearchPet.Text = "Pet Name:";
            // 
            // txtSearchPet
            // 
            txtSearchPet.Location = new Point(140, 19);
            txtSearchPet.Name = "txtSearchPet";
            txtSearchPet.Size = new Size(220, 31);
            txtSearchPet.TabIndex = 1;
            // 
            // btnSearchPet
            // 
            btnSearchPet.BackColor = Color.SteelBlue;
            btnSearchPet.FlatStyle = FlatStyle.Flat;
            btnSearchPet.ForeColor = Color.White;
            btnSearchPet.Location = new Point(385, 17);
            btnSearchPet.Name = "btnSearchPet";
            btnSearchPet.Size = new Size(130, 33);
            btnSearchPet.TabIndex = 2;
            btnSearchPet.Text = "Search Pet";
            btnSearchPet.UseVisualStyleBackColor = false;
            btnSearchPet.Click += btnSearchPet_Click;
            // 
            // pnlUpdatePet
            // 
            pnlUpdatePet.BorderStyle = BorderStyle.FixedSingle;
            pnlUpdatePet.Controls.Add(lblUpdOldName);
            pnlUpdatePet.Controls.Add(txtUpdOldName);
            pnlUpdatePet.Controls.Add(lblUpdNewName);
            pnlUpdatePet.Controls.Add(txtUpdNewName);
            pnlUpdatePet.Controls.Add(lblUpdAge);
            pnlUpdatePet.Controls.Add(txtUpdAge);
            pnlUpdatePet.Controls.Add(lblUpdBreed);
            pnlUpdatePet.Controls.Add(txtUpdBreed);
            pnlUpdatePet.Controls.Add(lblUpdOwner);
            pnlUpdatePet.Controls.Add(txtUpdOwner);
            pnlUpdatePet.Controls.Add(lblUpdDisease);
            pnlUpdatePet.Controls.Add(txtUpdDisease);
            pnlUpdatePet.Controls.Add(btnUpdatePet);
            pnlUpdatePet.Location = new Point(15, 195);
            pnlUpdatePet.Name = "pnlUpdatePet";
            pnlUpdatePet.Size = new Size(760, 165);
            pnlUpdatePet.TabIndex = 3;
            // 
            // lblUpdOldName
            // 
            lblUpdOldName.AutoSize = true;
            lblUpdOldName.Location = new Point(15, 18);
            lblUpdOldName.Name = "lblUpdOldName";
            lblUpdOldName.Size = new Size(155, 25);
            lblUpdOldName.TabIndex = 0;
            lblUpdOldName.Text = "Current Pet Name:";
            // 
            // txtUpdOldName
            // 
            txtUpdOldName.Location = new Point(174, 15);
            txtUpdOldName.Name = "txtUpdOldName";
            txtUpdOldName.Size = new Size(175, 31);
            txtUpdOldName.TabIndex = 1;
            
            // 
            // lblUpdNewName
            // 
            lblUpdNewName.AutoSize = true;
            lblUpdNewName.Location = new Point(15, 53);
            lblUpdNewName.Name = "lblUpdNewName";
            lblUpdNewName.Size = new Size(132, 25);
            lblUpdNewName.TabIndex = 2;
            lblUpdNewName.Text = "New Pet Name:";
            // 
            // txtUpdNewName
            // 
            txtUpdNewName.Location = new Point(174, 50);
            txtUpdNewName.Name = "txtUpdNewName";
            txtUpdNewName.Size = new Size(175, 31);
            txtUpdNewName.TabIndex = 3;
            // 
            // lblUpdAge
            // 
            lblUpdAge.AutoSize = true;
            lblUpdAge.Location = new Point(15, 88);
            lblUpdAge.Name = "lblUpdAge";
            lblUpdAge.Size = new Size(88, 25);
            lblUpdAge.TabIndex = 4;
            lblUpdAge.Text = "New Age:";
            // 
            // txtUpdAge
            // 
            txtUpdAge.Location = new Point(174, 88);
            txtUpdAge.Name = "txtUpdAge";
            txtUpdAge.Size = new Size(175, 31);
            txtUpdAge.TabIndex = 5;
            // 
            // lblUpdBreed
            // 
            lblUpdBreed.AutoSize = true;
            lblUpdBreed.Location = new Point(15, 123);
            lblUpdBreed.Name = "lblUpdBreed";
            lblUpdBreed.Size = new Size(101, 25);
            lblUpdBreed.TabIndex = 6;
            lblUpdBreed.Text = "New Breed:";
            // 
            // txtUpdBreed
            // 
            txtUpdBreed.Location = new Point(174, 120);
            txtUpdBreed.Name = "txtUpdBreed";
            txtUpdBreed.Size = new Size(175, 31);
            txtUpdBreed.TabIndex = 7;
            // 
            // lblUpdOwner
            // 
            lblUpdOwner.AutoSize = true;
            lblUpdOwner.Location = new Point(355, 18);
            lblUpdOwner.Name = "lblUpdOwner";
            lblUpdOwner.Size = new Size(108, 25);
            lblUpdOwner.TabIndex = 8;
            lblUpdOwner.Text = "New Owner:";
            // 
            // txtUpdOwner
            // 
            txtUpdOwner.Location = new Point(470, 15);
            txtUpdOwner.Name = "txtUpdOwner";
            txtUpdOwner.Size = new Size(180, 31);
            txtUpdOwner.TabIndex = 9;
            // 
            // lblUpdDisease
            // 
            lblUpdDisease.AutoSize = true;
            lblUpdDisease.Location = new Point(355, 53);
            lblUpdDisease.Name = "lblUpdDisease";
            lblUpdDisease.Size = new Size(116, 25);
            lblUpdDisease.TabIndex = 10;
            lblUpdDisease.Text = "New Disease:";
            // 
            // txtUpdDisease
            // 
            txtUpdDisease.Location = new Point(470, 50);
            txtUpdDisease.Name = "txtUpdDisease";
            txtUpdDisease.Size = new Size(180, 31);
            txtUpdDisease.TabIndex = 11;
            // 
            // btnUpdatePet
            // 
            btnUpdatePet.BackColor = Color.DarkOrange;
            btnUpdatePet.FlatStyle = FlatStyle.Flat;
            btnUpdatePet.ForeColor = Color.White;
            btnUpdatePet.Location = new Point(470, 95);
            btnUpdatePet.Name = "btnUpdatePet";
            btnUpdatePet.Size = new Size(180, 42);
            btnUpdatePet.TabIndex = 12;
            btnUpdatePet.Text = "Update Pet";
            btnUpdatePet.UseVisualStyleBackColor = false;
            btnUpdatePet.Click += btnUpdatePet_Click;
            // 
            // pnlDeletePet
            // 
            pnlDeletePet.BorderStyle = BorderStyle.FixedSingle;
            pnlDeletePet.Controls.Add(lblDelPet);
            pnlDeletePet.Controls.Add(txtDelPet);
            pnlDeletePet.Controls.Add(btnDeletePet);
            pnlDeletePet.Location = new Point(15, 370);
            pnlDeletePet.Name = "pnlDeletePet";
            pnlDeletePet.Size = new Size(760, 65);
            pnlDeletePet.TabIndex = 4;
            // 
            // lblDelPet
            // 
            lblDelPet.AutoSize = true;
            lblDelPet.Location = new Point(15, 22);
            lblDelPet.Name = "lblDelPet";
            lblDelPet.Size = new Size(169, 25);
            lblDelPet.TabIndex = 0;
            lblDelPet.Text = "Pet Name to Delete:";
            // 
            // txtDelPet
            // 
            txtDelPet.Location = new Point(190, 19);
            txtDelPet.Name = "txtDelPet";
            txtDelPet.Size = new Size(220, 31);
            txtDelPet.TabIndex = 1;
            // 
            // btnDeletePet
            // 
            btnDeletePet.BackColor = Color.Firebrick;
            btnDeletePet.FlatStyle = FlatStyle.Flat;
            btnDeletePet.ForeColor = Color.White;
            btnDeletePet.Location = new Point(470, 17);
            btnDeletePet.Name = "btnDeletePet";
            btnDeletePet.Size = new Size(130, 33);
            btnDeletePet.TabIndex = 2;
            btnDeletePet.Text = "Delete Pet";
            btnDeletePet.UseVisualStyleBackColor = false;
            btnDeletePet.Click += btnDeletePet_Click;
            // 
            // pnlAppointments
            // 
            pnlAppointments.BorderStyle = BorderStyle.FixedSingle;
            pnlAppointments.Controls.Add(lblAppInfo);
            pnlAppointments.Location = new Point(15, 445);
            pnlAppointments.Name = "pnlAppointments";
            pnlAppointments.Size = new Size(760, 60);
            pnlAppointments.TabIndex = 5;
            // 
            // lblAppInfo
            // 
            lblAppInfo.AutoSize = true;
            lblAppInfo.Location = new Point(15, 20);
            lblAppInfo.Name = "lblAppInfo";
            lblAppInfo.Size = new Size(290, 25);
            lblAppInfo.TabIndex = 0;
            lblAppInfo.Text = "Showing all booked appointments:";
            // 
            // pnlTreatments
            // 
            pnlTreatments.BorderStyle = BorderStyle.FixedSingle;
            pnlTreatments.Controls.Add(lblTreatInfo);
            pnlTreatments.Location = new Point(15, 515);
            pnlTreatments.Name = "pnlTreatments";
            pnlTreatments.Size = new Size(760, 60);
            pnlTreatments.TabIndex = 6;
            // 
            // lblTreatInfo
            // 
            lblTreatInfo.AutoSize = true;
            lblTreatInfo.Location = new Point(15, 20);
            lblTreatInfo.Name = "lblTreatInfo";
            lblTreatInfo.Size = new Size(253, 25);
            lblTreatInfo.TabIndex = 0;
            lblTreatInfo.Text = "Showing all treatment records:";
            // 
            // pnlBilling
            // 
            pnlBilling.BorderStyle = BorderStyle.FixedSingle;
            pnlBilling.Controls.Add(lblBillInfo);
            pnlBilling.Location = new Point(15, 585);
            pnlBilling.Name = "pnlBilling";
            pnlBilling.Size = new Size(760, 60);
            pnlBilling.TabIndex = 7;
            // 
            // lblBillInfo
            // 
            lblBillInfo.AutoSize = true;
            lblBillInfo.Location = new Point(15, 20);
            lblBillInfo.Name = "lblBillInfo";
            lblBillInfo.Size = new Size(224, 25);
            lblBillInfo.TabIndex = 0;
            lblBillInfo.Text = "Showing all billing records:";
            // 
            // pnlAssignedVets
            // 
            pnlAssignedVets.BorderStyle = BorderStyle.FixedSingle;
            pnlAssignedVets.Controls.Add(lblVetInfo);
            pnlAssignedVets.Location = new Point(15, 655);
            pnlAssignedVets.Name = "pnlAssignedVets";
            pnlAssignedVets.Size = new Size(760, 60);
            pnlAssignedVets.TabIndex = 8;
            // 
            // lblVetInfo
            // 
            lblVetInfo.AutoSize = true;
            lblVetInfo.Location = new Point(15, 20);
            lblVetInfo.Name = "lblVetInfo";
            lblVetInfo.Size = new Size(248, 25);
            lblVetInfo.TabIndex = 0;
            lblVetInfo.Text = "Showing all assigned doctors:";
            // 
            // pnlHistoryLogs
            // 
            pnlHistoryLogs.BorderStyle = BorderStyle.FixedSingle;
            pnlHistoryLogs.Controls.Add(lblHistoryInfo);
            pnlHistoryLogs.Location = new Point(15, 725);
            pnlHistoryLogs.Name = "pnlHistoryLogs";
            pnlHistoryLogs.Size = new Size(760, 60);
            pnlHistoryLogs.TabIndex = 9;
            // 
            // lblHistoryInfo
            // 
            lblHistoryInfo.AutoSize = true;
            lblHistoryInfo.Location = new Point(15, 20);
            lblHistoryInfo.Name = "lblHistoryInfo";
            lblHistoryInfo.Size = new Size(267, 25);
            lblHistoryInfo.TabIndex = 0;
            lblHistoryInfo.Text = "Showing clinic visit & history logs:";
            // 
            // pnlManageStaff
            // 
            pnlManageStaff.BorderStyle = BorderStyle.FixedSingle;
            pnlManageStaff.Controls.Add(lblStaffName);
            pnlManageStaff.Controls.Add(txtStaffName);
            pnlManageStaff.Controls.Add(lblStaffRole);
            pnlManageStaff.Controls.Add(txtStaffRole);
            pnlManageStaff.Controls.Add(lblStaffUser);
            pnlManageStaff.Controls.Add(txtStaffUser);
            pnlManageStaff.Controls.Add(lblStaffPass);
            pnlManageStaff.Controls.Add(txtStaffPass);
            pnlManageStaff.Controls.Add(btnAddStaff);
            pnlManageStaff.Controls.Add(btnDeleteStaff);
            pnlManageStaff.Controls.Add(btnViewStaff);
            pnlManageStaff.Location = new Point(15, 795);
            pnlManageStaff.Name = "pnlManageStaff";
            pnlManageStaff.Size = new Size(760, 145);
            pnlManageStaff.TabIndex = 10;
            // 
            // lblStaffName
            // 
            lblStaffName.AutoSize = true;
            lblStaffName.Location = new Point(15, 18);
            lblStaffName.Name = "lblStaffName";
            lblStaffName.Size = new Size(104, 25);
            lblStaffName.TabIndex = 0;
            lblStaffName.Text = "Staff Name:";
            // 
            // txtStaffName
            // 
            txtStaffName.Location = new Point(130, 15);
            txtStaffName.Name = "txtStaffName";
            txtStaffName.Size = new Size(180, 31);
            txtStaffName.TabIndex = 1;
            // 
            // lblStaffRole
            // 
            lblStaffRole.AutoSize = true;
            lblStaffRole.Location = new Point(15, 53);
            lblStaffRole.Name = "lblStaffRole";
            lblStaffRole.Size = new Size(91, 25);
            lblStaffRole.TabIndex = 2;
            lblStaffRole.Text = "Staff Role:";
            // 
            // txtStaffRole
            // 
            txtStaffRole.Location = new Point(130, 50);
            txtStaffRole.Name = "txtStaffRole";
            txtStaffRole.Size = new Size(180, 31);
            txtStaffRole.TabIndex = 3;
            // 
            // lblStaffUser
            // 
            lblStaffUser.AutoSize = true;
            lblStaffUser.Location = new Point(340, 18);
            lblStaffUser.Name = "lblStaffUser";
            lblStaffUser.Size = new Size(95, 25);
            lblStaffUser.TabIndex = 4;
            lblStaffUser.Text = "Username:";
            // 
            // txtStaffUser
            // 
            txtStaffUser.Location = new Point(430, 15);
            txtStaffUser.Name = "txtStaffUser";
            txtStaffUser.Size = new Size(180, 31);
            txtStaffUser.TabIndex = 5;
            // 
            // lblStaffPass
            // 
            lblStaffPass.AutoSize = true;
            lblStaffPass.Location = new Point(340, 53);
            lblStaffPass.Name = "lblStaffPass";
            lblStaffPass.Size = new Size(91, 25);
            lblStaffPass.TabIndex = 6;
            lblStaffPass.Text = "Password:";
            // 
            // txtStaffPass
            // 
            txtStaffPass.Location = new Point(430, 50);
            txtStaffPass.Name = "txtStaffPass";
            txtStaffPass.Size = new Size(180, 31);
            txtStaffPass.TabIndex = 7;
            // 
            // btnAddStaff
            // 
            btnAddStaff.BackColor = Color.SeaGreen;
            btnAddStaff.FlatStyle = FlatStyle.Flat;
            btnAddStaff.ForeColor = Color.White;
            btnAddStaff.Location = new Point(130, 92);
            btnAddStaff.Name = "btnAddStaff";
            btnAddStaff.Size = new Size(140, 35);
            btnAddStaff.TabIndex = 8;
            btnAddStaff.Text = "Add Staff";
            btnAddStaff.UseVisualStyleBackColor = false;
            btnAddStaff.Click += btnAddStaff_Click;
            // 
            // btnDeleteStaff
            // 
            btnDeleteStaff.BackColor = Color.Firebrick;
            btnDeleteStaff.FlatStyle = FlatStyle.Flat;
            btnDeleteStaff.ForeColor = Color.White;
            btnDeleteStaff.Location = new Point(290, 92);
            btnDeleteStaff.Name = "btnDeleteStaff";
            btnDeleteStaff.Size = new Size(140, 35);
            btnDeleteStaff.TabIndex = 9;
            btnDeleteStaff.Text = "Delete Staff";
            btnDeleteStaff.UseVisualStyleBackColor = false;
            btnDeleteStaff.Click += btnDeleteStaff_Click;
            // 
            // btnViewStaff
            // 
            btnViewStaff.BackColor = Color.SteelBlue;
            btnViewStaff.FlatStyle = FlatStyle.Flat;
            btnViewStaff.ForeColor = Color.White;
            btnViewStaff.Location = new Point(450, 92);
            btnViewStaff.Name = "btnViewStaff";
            btnViewStaff.Size = new Size(160, 35);
            btnViewStaff.TabIndex = 10;
            btnViewStaff.Text = "View All Staff";
            btnViewStaff.UseVisualStyleBackColor = false;
            btnViewStaff.Click += btnViewStaff_Click;
            // 
            // dgvAdmin
            // 
            dgvAdmin.AllowUserToAddRows = false;
            dgvAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvAdmin.ColumnHeadersHeight = 34;
            dgvAdmin.Location = new Point(15, 955);
            dgvAdmin.Name = "dgvAdmin";
            dgvAdmin.ReadOnly = true;
            dgvAdmin.RowHeadersWidth = 62;
            dgvAdmin.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAdmin.Size = new Size(760, 280);
            dgvAdmin.TabIndex = 11;
            // 
            // AdminForm
            // 
            ClientSize = new Size(1034, 620);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Admin Dashboard - Vet Clinic";
            pnlMenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlViewAll.ResumeLayout(false);
            pnlViewAll.PerformLayout();
            pnlSearchPet.ResumeLayout(false);
            pnlSearchPet.PerformLayout();
            pnlUpdatePet.ResumeLayout(false);
            pnlUpdatePet.PerformLayout();
            pnlDeletePet.ResumeLayout(false);
            pnlDeletePet.PerformLayout();
            pnlAppointments.ResumeLayout(false);
            pnlAppointments.PerformLayout();
            pnlTreatments.ResumeLayout(false);
            pnlTreatments.PerformLayout();
            pnlBilling.ResumeLayout(false);
            pnlBilling.PerformLayout();
            pnlAssignedVets.ResumeLayout(false);
            pnlAssignedVets.PerformLayout();
            pnlHistoryLogs.ResumeLayout(false);
            pnlHistoryLogs.PerformLayout();
            pnlManageStaff.ResumeLayout(false);
            pnlManageStaff.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdmin).EndInit();
            ResumeLayout(false);
        }
    }
}