namespace VetClinicDesktop
{
    partial class StaffForm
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
        private Button btnMenu1;
        private Button btnMenu2;
        private Button btnMenu3;
        private Button btnMenu4;
        private Button btnMenu5;
        private Button btnMenu6;
        private Button btnMenu7;
        private Button btnMenu8;
        private Button btnMenu9;
        private Button btnMenu10;
        private Button btnMenu11;
        private Panel pnlContent;
        private Label lblTitle;
        private DataGridView dgvPets;

        // 1. Add Pet Panel
        private Panel pnlAddPet;
        private Label lblAddName;
        private TextBox txtAddName;
        private Label lblAddAge;
        private TextBox txtAddAge;
        private Label lblAddBreed;
        private TextBox txtAddBreed;
        private Label lblAddOwner;
        private TextBox txtAddOwner;
        private Label lblAddDisease;
        private TextBox txtAddDisease;
        private Button btnAddPet;

        // 2. View All Pets Panel
        private Panel pnlViewAll;
        private Label lblViewAllInfo;
        private Button btnRefreshAll;

        // 3. Search Pet Panel
        private Panel pnlSearch;
        private Label lblSearchPet;
        private TextBox txtSearchPet;
        private Button btnSearchPet;

        // 4. Update Pet Panel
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

        // 5. Book Appointment Panel
        private Panel pnlAppointment;
        private Label lblAppPet;
        private TextBox txtAppPet;
        private Label lblAppDate;
        private TextBox txtAppDate;
        private Button btnBookApp;

        // 6. Add Treatment Panel
        private Panel pnlTreatment;
        private Label lblTreatPet;
        private TextBox txtTreatPet;
        private Label lblTreatVal;
        private TextBox txtTreatVal;
        private Button btnSaveTreat;

        // 7. Generate Bill Panel
        private Panel pnlBill;
        private Label lblBPet;
        private TextBox txtBillPetName;
        private Label lblCF;
        private TextBox txtCFee;
        private Label lblMF;
        private TextBox txtMedFee;
        private Label lblTF;
        private TextBox txtTreatFee;
        private Button btnCalcBill;

        // 8. Assign Patient To Vet Panel
        private Panel pnlAssignVet;
        private Label lblVetPet;
        private TextBox txtVetPet;
        private Label lblVetName;
        private TextBox txtVetName;
        private Button btnAssignVet;

        // 9. View Pets By Owner Panel
        private Panel pnlByOwner;
        private Label lblOwnerSearch;
        private TextBox txtOwnerSearch;
        private Button btnSearchOwner;

        // 10. View Pets By Age Panel
        private Panel pnlByAge;
        private Label lblByAgeInfo;
        private Button btnSortAge;

        private void InitializeComponent()
        {
            pnlMenu = new Panel();
            btnMenu1 = new Button();
            btnMenu2 = new Button();
            btnMenu3 = new Button();
            btnMenu4 = new Button();
            btnMenu5 = new Button();
            btnMenu6 = new Button();
            btnMenu7 = new Button();
            btnMenu8 = new Button();
            btnMenu9 = new Button();
            btnMenu10 = new Button();
            btnMenu11 = new Button();
            pnlContent = new Panel();
            lblTitle = new Label();
            pnlAddPet = new Panel();
            lblAddName = new Label();
            txtAddName = new TextBox();
            lblAddAge = new Label();
            txtAddAge = new TextBox();
            lblAddBreed = new Label();
            txtAddBreed = new TextBox();
            lblAddOwner = new Label();
            txtAddOwner = new TextBox();
            lblAddDisease = new Label();
            txtAddDisease = new TextBox();
            btnAddPet = new Button();
            pnlViewAll = new Panel();
            lblViewAllInfo = new Label();
            pnlSearch = new Panel();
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
            pnlAppointment = new Panel();
            lblAppPet = new Label();
            txtAppPet = new TextBox();
            lblAppDate = new Label();
            txtAppDate = new TextBox();
            btnBookApp = new Button();
            pnlTreatment = new Panel();
            lblTreatPet = new Label();
            txtTreatPet = new TextBox();
            lblTreatVal = new Label();
            txtTreatVal = new TextBox();
            btnSaveTreat = new Button();
            pnlBill = new Panel();
            lblBPet = new Label();
            txtBillPetName = new TextBox();
            lblCF = new Label();
            txtCFee = new TextBox();
            lblMF = new Label();
            txtMedFee = new TextBox();
            lblTF = new Label();
            txtTreatFee = new TextBox();
            btnCalcBill = new Button();
            pnlAssignVet = new Panel();
            lblVetPet = new Label();
            txtVetPet = new TextBox();
            lblVetName = new Label();
            txtVetName = new TextBox();
            btnAssignVet = new Button();
            pnlByOwner = new Panel();
            lblOwnerSearch = new Label();
            txtOwnerSearch = new TextBox();
            btnSearchOwner = new Button();
            pnlByAge = new Panel();
            lblByAgeInfo = new Label();
            dgvPets = new DataGridView();
            pnlMenu.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlAddPet.SuspendLayout();
            pnlViewAll.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlUpdatePet.SuspendLayout();
            pnlAppointment.SuspendLayout();
            pnlTreatment.SuspendLayout();
            pnlBill.SuspendLayout();
            pnlAssignVet.SuspendLayout();
            pnlByOwner.SuspendLayout();
            pnlByAge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(40, 50, 65);
            pnlMenu.Controls.Add(btnMenu1);
            pnlMenu.Controls.Add(btnMenu2);
            pnlMenu.Controls.Add(btnMenu3);
            pnlMenu.Controls.Add(btnMenu4);
            pnlMenu.Controls.Add(btnMenu5);
            pnlMenu.Controls.Add(btnMenu6);
            pnlMenu.Controls.Add(btnMenu7);
            pnlMenu.Controls.Add(btnMenu8);
            pnlMenu.Controls.Add(btnMenu9);
            pnlMenu.Controls.Add(btnMenu10);
            pnlMenu.Controls.Add(btnMenu11);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(230, 620);
            pnlMenu.TabIndex = 0;
            // 
            // btnMenu1
            // 
            btnMenu1.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu1.FlatStyle = FlatStyle.Flat;
            btnMenu1.ForeColor = Color.White;
            btnMenu1.Location = new Point(10, 10);
            btnMenu1.Name = "btnMenu1";
            btnMenu1.Size = new Size(210, 38);
            btnMenu1.TabIndex = 0;
            btnMenu1.Text = "1. Add Pet Record";
            btnMenu1.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu1.UseVisualStyleBackColor = false;
            btnMenu1.Click += btnMenu1_Click;
            // 
            // btnMenu2
            // 
            btnMenu2.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu2.FlatStyle = FlatStyle.Flat;
            btnMenu2.ForeColor = Color.White;
            btnMenu2.Location = new Point(10, 55);
            btnMenu2.Name = "btnMenu2";
            btnMenu2.Size = new Size(210, 38);
            btnMenu2.TabIndex = 1;
            btnMenu2.Text = "2. View All Pets";
            btnMenu2.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu2.UseVisualStyleBackColor = false;
            btnMenu2.Click += btnMenu2_Click;
            // 
            // btnMenu3
            // 
            btnMenu3.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu3.FlatStyle = FlatStyle.Flat;
            btnMenu3.ForeColor = Color.White;
            btnMenu3.Location = new Point(10, 100);
            btnMenu3.Name = "btnMenu3";
            btnMenu3.Size = new Size(210, 38);
            btnMenu3.TabIndex = 2;
            btnMenu3.Text = "3. Search Pet";
            btnMenu3.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu3.UseVisualStyleBackColor = false;
            btnMenu3.Click += btnMenu3_Click;
            // 
            // btnMenu4
            // 
            btnMenu4.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu4.FlatStyle = FlatStyle.Flat;
            btnMenu4.ForeColor = Color.White;
            btnMenu4.Location = new Point(10, 145);
            btnMenu4.Name = "btnMenu4";
            btnMenu4.Size = new Size(210, 38);
            btnMenu4.TabIndex = 3;
            btnMenu4.Text = "4. Update Pet Record";
            btnMenu4.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu4.UseVisualStyleBackColor = false;
            btnMenu4.Click += btnMenu4_Click;
            // 
            // btnMenu5
            // 
            btnMenu5.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu5.FlatStyle = FlatStyle.Flat;
            btnMenu5.ForeColor = Color.White;
            btnMenu5.Location = new Point(10, 190);
            btnMenu5.Name = "btnMenu5";
            btnMenu5.Size = new Size(210, 38);
            btnMenu5.TabIndex = 4;
            btnMenu5.Text = "5. Book Appointment";
            btnMenu5.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu5.UseVisualStyleBackColor = false;
            btnMenu5.Click += btnMenu5_Click;
            // 
            // btnMenu6
            // 
            btnMenu6.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu6.FlatStyle = FlatStyle.Flat;
            btnMenu6.ForeColor = Color.White;
            btnMenu6.Location = new Point(10, 235);
            btnMenu6.Name = "btnMenu6";
            btnMenu6.Size = new Size(210, 38);
            btnMenu6.TabIndex = 5;
            btnMenu6.Text = "6. Add Treatment Record";
            btnMenu6.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu6.UseVisualStyleBackColor = false;
            btnMenu6.Click += btnMenu6_Click;
            // 
            // btnMenu7
            // 
            btnMenu7.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu7.FlatStyle = FlatStyle.Flat;
            btnMenu7.ForeColor = Color.White;
            btnMenu7.Location = new Point(10, 280);
            btnMenu7.Name = "btnMenu7";
            btnMenu7.Size = new Size(210, 38);
            btnMenu7.TabIndex = 6;
            btnMenu7.Text = "7. Generate Bill";
            btnMenu7.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu7.UseVisualStyleBackColor = false;
            btnMenu7.Click += btnMenu7_Click;
            // 
            // btnMenu8
            // 
            btnMenu8.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu8.FlatStyle = FlatStyle.Flat;
            btnMenu8.ForeColor = Color.White;
            btnMenu8.Location = new Point(10, 325);
            btnMenu8.Name = "btnMenu8";
            btnMenu8.Size = new Size(210, 38);
            btnMenu8.TabIndex = 7;
            btnMenu8.Text = "8. Assign Patient To Vet";
            btnMenu8.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu8.UseVisualStyleBackColor = false;
            btnMenu8.Click += btnMenu8_Click;
            // 
            // btnMenu9
            // 
            btnMenu9.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu9.FlatStyle = FlatStyle.Flat;
            btnMenu9.ForeColor = Color.White;
            btnMenu9.Location = new Point(10, 370);
            btnMenu9.Name = "btnMenu9";
            btnMenu9.Size = new Size(210, 38);
            btnMenu9.TabIndex = 8;
            btnMenu9.Text = "9. View Pets By Owner";
            btnMenu9.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu9.UseVisualStyleBackColor = false;
            btnMenu9.Click += btnMenu9_Click;
            // 
            // btnMenu10
            // 
            btnMenu10.BackColor = Color.FromArgb(55, 68, 88);
            btnMenu10.FlatStyle = FlatStyle.Flat;
            btnMenu10.ForeColor = Color.White;
            btnMenu10.Location = new Point(10, 415);
            btnMenu10.Name = "btnMenu10";
            btnMenu10.Size = new Size(210, 38);
            btnMenu10.TabIndex = 9;
            btnMenu10.Text = "10. View Pets By Age";
            btnMenu10.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu10.UseVisualStyleBackColor = false;
            btnMenu10.Click += btnMenu10_Click;
            // 
            // btnMenu11
            // 
            btnMenu11.BackColor = Color.Firebrick;
            btnMenu11.FlatStyle = FlatStyle.Flat;
            btnMenu11.ForeColor = Color.White;
            btnMenu11.Location = new Point(10, 480);
            btnMenu11.Name = "btnMenu11";
            btnMenu11.Size = new Size(210, 38);
            btnMenu11.TabIndex = 10;
            btnMenu11.Text = "11. Logout";
            btnMenu11.TextAlign = ContentAlignment.MiddleLeft;
            btnMenu11.UseVisualStyleBackColor = false;
            btnMenu11.Click += btnMenu11_Click;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.Controls.Add(lblTitle);
            pnlContent.Controls.Add(pnlAddPet);
            pnlContent.Controls.Add(pnlViewAll);
            pnlContent.Controls.Add(pnlSearch);
            pnlContent.Controls.Add(pnlUpdatePet);
            pnlContent.Controls.Add(pnlAppointment);
            pnlContent.Controls.Add(pnlTreatment);
            pnlContent.Controls.Add(pnlBill);
            pnlContent.Controls.Add(pnlAssignVet);
            pnlContent.Controls.Add(pnlByOwner);
            pnlContent.Controls.Add(pnlByAge);
            pnlContent.Controls.Add(dgvPets);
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
            lblTitle.Size = new Size(251, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "1. Add Pet Record";
            // 
            // pnlAddPet
            // 
            pnlAddPet.BorderStyle = BorderStyle.FixedSingle;
            pnlAddPet.Controls.Add(lblAddName);
            pnlAddPet.Controls.Add(txtAddName);
            pnlAddPet.Controls.Add(lblAddAge);
            pnlAddPet.Controls.Add(txtAddAge);
            pnlAddPet.Controls.Add(lblAddBreed);
            pnlAddPet.Controls.Add(txtAddBreed);
            pnlAddPet.Controls.Add(lblAddOwner);
            pnlAddPet.Controls.Add(txtAddOwner);
            pnlAddPet.Controls.Add(lblAddDisease);
            pnlAddPet.Controls.Add(txtAddDisease);
            pnlAddPet.Controls.Add(btnAddPet);
            pnlAddPet.Location = new Point(15, 50);
            pnlAddPet.Name = "pnlAddPet";
            pnlAddPet.Size = new Size(760, 165);
            pnlAddPet.TabIndex = 1;
            // 
            // lblAddName
            // 
            lblAddName.AutoSize = true;
            lblAddName.Location = new Point(15, 18);
            lblAddName.Name = "lblAddName";
            lblAddName.Size = new Size(92, 25);
            lblAddName.TabIndex = 0;
            lblAddName.Text = "Pet Name:";
            // 
            // txtAddName
            // 
            txtAddName.Location = new Point(140, 15);
            txtAddName.Name = "txtAddName";
            txtAddName.Size = new Size(180, 31);
            txtAddName.TabIndex = 1;
            // 
            // lblAddAge
            // 
            lblAddAge.AutoSize = true;
            lblAddAge.Location = new Point(15, 53);
            lblAddAge.Name = "lblAddAge";
            lblAddAge.Size = new Size(77, 25);
            lblAddAge.TabIndex = 2;
            lblAddAge.Text = "Pet Age:";
            // 
            // txtAddAge
            // 
            txtAddAge.Location = new Point(140, 50);
            txtAddAge.Name = "txtAddAge";
            txtAddAge.Size = new Size(180, 31);
            txtAddAge.TabIndex = 3;
            // 
            // lblAddBreed
            // 
            lblAddBreed.AutoSize = true;
            lblAddBreed.Location = new Point(15, 88);
            lblAddBreed.Name = "lblAddBreed";
            lblAddBreed.Size = new Size(61, 25);
            lblAddBreed.TabIndex = 4;
            lblAddBreed.Text = "Breed:";
            // 
            // txtAddBreed
            // 
            txtAddBreed.Location = new Point(140, 85);
            txtAddBreed.Name = "txtAddBreed";
            txtAddBreed.Size = new Size(180, 31);
            txtAddBreed.TabIndex = 5;
            // 
            // lblAddOwner
            // 
            lblAddOwner.AutoSize = true;
            lblAddOwner.Location = new Point(350, 18);
            lblAddOwner.Name = "lblAddOwner";
            lblAddOwner.Size = new Size(120, 25);
            lblAddOwner.TabIndex = 6;
            lblAddOwner.Text = "Owner Name:";
            // 
            // txtAddOwner
            // 
            txtAddOwner.Location = new Point(470, 15);
            txtAddOwner.Name = "txtAddOwner";
            txtAddOwner.Size = new Size(180, 31);
            txtAddOwner.TabIndex = 7;
            // 
            // lblAddDisease
            // 
            lblAddDisease.AutoSize = true;
            lblAddDisease.Location = new Point(15, 123);
            lblAddDisease.Name = "lblAddDisease";
            lblAddDisease.Size = new Size(76, 25);
            lblAddDisease.TabIndex = 8;
            lblAddDisease.Text = "Disease:";
            // 
            // txtAddDisease
            // 
            txtAddDisease.Location = new Point(140, 120);
            txtAddDisease.Name = "txtAddDisease";
            txtAddDisease.Size = new Size(180, 31);
            txtAddDisease.TabIndex = 9;
            // 
            // btnAddPet
            // 
            btnAddPet.BackColor = Color.SeaGreen;
            btnAddPet.FlatStyle = FlatStyle.Flat;
            btnAddPet.ForeColor = Color.White;
            btnAddPet.Location = new Point(470, 75);
            btnAddPet.Name = "btnAddPet";
            btnAddPet.Size = new Size(180, 42);
            btnAddPet.TabIndex = 10;
            btnAddPet.Text = "Add Pet";
            btnAddPet.UseVisualStyleBackColor = false;
            btnAddPet.Click += btnAddPet_Click;
            // 
            // pnlViewAll
            // 
            pnlViewAll.BorderStyle = BorderStyle.FixedSingle;
            pnlViewAll.Controls.Add(lblViewAllInfo);
            pnlViewAll.Location = new Point(15, 225);
            pnlViewAll.Name = "pnlViewAll";
            pnlViewAll.Size = new Size(760, 82);
            pnlViewAll.TabIndex = 2;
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
            // pnlSearch
            // 
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblSearchPet);
            pnlSearch.Controls.Add(txtSearchPet);
            pnlSearch.Controls.Add(btnSearchPet);
            pnlSearch.Location = new Point(15, 295);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(760, 65);
            pnlSearch.TabIndex = 3;
            // 
            // lblSearchPet
            // 
            lblSearchPet.AutoSize = true;
            lblSearchPet.Location = new Point(15, 22);
            lblSearchPet.Name = "lblSearchPet";
            lblSearchPet.Size = new Size(149, 25);
            lblSearchPet.TabIndex = 0;
            lblSearchPet.Text = "Search Pet Name:";
            // 
            // txtSearchPet
            // 
            txtSearchPet.Location = new Point(165, 19);
            txtSearchPet.Name = "txtSearchPet";
            txtSearchPet.Size = new Size(220, 31);
            txtSearchPet.TabIndex = 1;
            // 
            // btnSearchPet
            // 
            btnSearchPet.BackColor = Color.SteelBlue;
            btnSearchPet.FlatStyle = FlatStyle.Flat;
            btnSearchPet.ForeColor = Color.White;
            btnSearchPet.Location = new Point(410, 17);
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
            pnlUpdatePet.Location = new Point(15, 370);
            pnlUpdatePet.Name = "pnlUpdatePet";
            pnlUpdatePet.Size = new Size(760, 165);
            pnlUpdatePet.TabIndex = 4;
            // 
            // lblUpdOldName
            // 
            lblUpdOldName.AutoSize = true;
            lblUpdOldName.Location = new Point(15, 18);
            lblUpdOldName.Name = "lblUpdOldName";
            lblUpdOldName.Size = new Size(155, 25);
            lblUpdOldName.TabIndex = 0;
            lblUpdOldName.Text = "Current Pet Name:";
            lblUpdOldName.Click += lblUpdOldName_Click;
            // 
            // txtUpdOldName
            // 
            txtUpdOldName.Location = new Point(174, 18);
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
            txtUpdNewName.Location = new Point(174, 53);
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
            txtUpdAge.Location = new Point(174, 90);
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
            txtUpdBreed.Location = new Point(175, 127);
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
            // pnlAppointment
            // 
            pnlAppointment.BorderStyle = BorderStyle.FixedSingle;
            pnlAppointment.Controls.Add(lblAppPet);
            pnlAppointment.Controls.Add(txtAppPet);
            pnlAppointment.Controls.Add(lblAppDate);
            pnlAppointment.Controls.Add(txtAppDate);
            pnlAppointment.Controls.Add(btnBookApp);
            pnlAppointment.Location = new Point(15, 545);
            pnlAppointment.Name = "pnlAppointment";
            pnlAppointment.Size = new Size(760, 100);
            pnlAppointment.TabIndex = 5;
            // 
            // lblAppPet
            // 
            lblAppPet.AutoSize = true;
            lblAppPet.Location = new Point(15, 18);
            lblAppPet.Name = "lblAppPet";
            lblAppPet.Size = new Size(92, 25);
            lblAppPet.TabIndex = 0;
            lblAppPet.Text = "Pet Name:";
            // 
            // txtAppPet
            // 
            txtAppPet.Location = new Point(175, 15);
            txtAppPet.Name = "txtAppPet";
            txtAppPet.Size = new Size(200, 31);
            txtAppPet.TabIndex = 1;
            // 
            // lblAppDate
            // 
            lblAppDate.AutoSize = true;
            lblAppDate.Location = new Point(15, 55);
            lblAppDate.Name = "lblAppDate";
            lblAppDate.Size = new Size(164, 25);
            lblAppDate.TabIndex = 2;
            lblAppDate.Text = "Appointment Date:";
            // 
            // txtAppDate
            // 
            txtAppDate.Location = new Point(175, 52);
            txtAppDate.Name = "txtAppDate";
            txtAppDate.Size = new Size(200, 31);
            txtAppDate.TabIndex = 3;
            // 
            // btnBookApp
            // 
            btnBookApp.BackColor = Color.SeaGreen;
            btnBookApp.FlatStyle = FlatStyle.Flat;
            btnBookApp.ForeColor = Color.White;
            btnBookApp.Location = new Point(410, 30);
            btnBookApp.Name = "btnBookApp";
            btnBookApp.Size = new Size(160, 36);
            btnBookApp.TabIndex = 4;
            btnBookApp.Text = "Book Appointment";
            btnBookApp.UseVisualStyleBackColor = false;
            btnBookApp.Click += btnBookApp_Click;
            // 
            // pnlTreatment
            // 
            pnlTreatment.BorderStyle = BorderStyle.FixedSingle;
            pnlTreatment.Controls.Add(lblTreatPet);
            pnlTreatment.Controls.Add(txtTreatPet);
            pnlTreatment.Controls.Add(lblTreatVal);
            pnlTreatment.Controls.Add(txtTreatVal);
            pnlTreatment.Controls.Add(btnSaveTreat);
            pnlTreatment.Location = new Point(15, 655);
            pnlTreatment.Name = "pnlTreatment";
            pnlTreatment.Size = new Size(760, 100);
            pnlTreatment.TabIndex = 6;
            // 
            // lblTreatPet
            // 
            lblTreatPet.AutoSize = true;
            lblTreatPet.Location = new Point(15, 18);
            lblTreatPet.Name = "lblTreatPet";
            lblTreatPet.Size = new Size(92, 25);
            lblTreatPet.TabIndex = 0;
            lblTreatPet.Text = "Pet Name:";
            // 
            // txtTreatPet
            // 
            txtTreatPet.Location = new Point(175, 15);
            txtTreatPet.Name = "txtTreatPet";
            txtTreatPet.Size = new Size(200, 31);
            txtTreatPet.TabIndex = 1;
            // 
            // lblTreatVal
            // 
            lblTreatVal.AutoSize = true;
            lblTreatVal.Location = new Point(15, 55);
            lblTreatVal.Name = "lblTreatVal";
            lblTreatVal.Size = new Size(94, 25);
            lblTreatVal.TabIndex = 2;
            lblTreatVal.Text = "Treatment:";
            // 
            // txtTreatVal
            // 
            txtTreatVal.Location = new Point(175, 52);
            txtTreatVal.Name = "txtTreatVal";
            txtTreatVal.Size = new Size(200, 31);
            txtTreatVal.TabIndex = 3;
            // 
            // btnSaveTreat
            // 
            btnSaveTreat.BackColor = Color.SeaGreen;
            btnSaveTreat.FlatStyle = FlatStyle.Flat;
            btnSaveTreat.ForeColor = Color.White;
            btnSaveTreat.Location = new Point(410, 30);
            btnSaveTreat.Name = "btnSaveTreat";
            btnSaveTreat.Size = new Size(160, 36);
            btnSaveTreat.TabIndex = 4;
            btnSaveTreat.Text = "Save Treatment";
            btnSaveTreat.UseVisualStyleBackColor = false;
            btnSaveTreat.Click += btnSaveTreat_Click;
            // 
            // pnlBill
            // 
            pnlBill.BorderStyle = BorderStyle.FixedSingle;
            pnlBill.Controls.Add(lblBPet);
            pnlBill.Controls.Add(txtBillPetName);
            pnlBill.Controls.Add(lblCF);
            pnlBill.Controls.Add(txtCFee);
            pnlBill.Controls.Add(lblMF);
            pnlBill.Controls.Add(txtMedFee);
            pnlBill.Controls.Add(lblTF);
            pnlBill.Controls.Add(txtTreatFee);
            pnlBill.Controls.Add(btnCalcBill);
            pnlBill.Location = new Point(15, 765);
            pnlBill.Name = "pnlBill";
            pnlBill.Size = new Size(760, 130);
            pnlBill.TabIndex = 7;
            // 
            // lblBPet
            // 
            lblBPet.AutoSize = true;
            lblBPet.Location = new Point(15, 18);
            lblBPet.Name = "lblBPet";
            lblBPet.Size = new Size(92, 25);
            lblBPet.TabIndex = 0;
            lblBPet.Text = "Pet Name:";
            // 
            // txtBillPetName
            // 
            txtBillPetName.Location = new Point(140, 15);
            txtBillPetName.Name = "txtBillPetName";
            txtBillPetName.Size = new Size(180, 31);
            txtBillPetName.TabIndex = 1;
            // 
            // lblCF
            // 
            lblCF.AutoSize = true;
            lblCF.Location = new Point(350, 18);
            lblCF.Name = "lblCF";
            lblCF.Size = new Size(148, 25);
            lblCF.TabIndex = 2;
            lblCF.Text = "Consultation Fee:";
            // 
            // txtCFee
            // 
            txtCFee.Location = new Point(490, 15);
            txtCFee.Name = "txtCFee";
            txtCFee.Size = new Size(150, 31);
            txtCFee.TabIndex = 3;
            // 
            // lblMF
            // 
            lblMF.AutoSize = true;
            lblMF.Location = new Point(15, 55);
            lblMF.Name = "lblMF";
            lblMF.Size = new Size(119, 25);
            lblMF.TabIndex = 4;
            lblMF.Text = "Medicine Fee:";
            // 
            // txtMedFee
            // 
            txtMedFee.Location = new Point(140, 52);
            txtMedFee.Name = "txtMedFee";
            txtMedFee.Size = new Size(180, 31);
            txtMedFee.TabIndex = 5;
            // 
            // lblTF
            // 
            lblTF.AutoSize = true;
            lblTF.Location = new Point(350, 55);
            lblTF.Name = "lblTF";
            lblTF.Size = new Size(126, 25);
            lblTF.TabIndex = 6;
            lblTF.Text = "Treatment Fee:";
            // 
            // txtTreatFee
            // 
            txtTreatFee.Location = new Point(490, 52);
            txtTreatFee.Name = "txtTreatFee";
            txtTreatFee.Size = new Size(150, 31);
            txtTreatFee.TabIndex = 7;
            // 
            // btnCalcBill
            // 
            btnCalcBill.BackColor = Color.SeaGreen;
            btnCalcBill.FlatStyle = FlatStyle.Flat;
            btnCalcBill.ForeColor = Color.White;
            btnCalcBill.Location = new Point(490, 88);
            btnCalcBill.Name = "btnCalcBill";
            btnCalcBill.Size = new Size(150, 37);
            btnCalcBill.TabIndex = 8;
            btnCalcBill.Text = "Generate Bill";
            btnCalcBill.UseVisualStyleBackColor = false;
            btnCalcBill.Click += btnCalcBill_Click;
            // 
            // pnlAssignVet
            // 
            pnlAssignVet.BorderStyle = BorderStyle.FixedSingle;
            pnlAssignVet.Controls.Add(lblVetPet);
            pnlAssignVet.Controls.Add(txtVetPet);
            pnlAssignVet.Controls.Add(lblVetName);
            pnlAssignVet.Controls.Add(txtVetName);
            pnlAssignVet.Controls.Add(btnAssignVet);
            pnlAssignVet.Location = new Point(15, 905);
            pnlAssignVet.Name = "pnlAssignVet";
            pnlAssignVet.Size = new Size(760, 100);
            pnlAssignVet.TabIndex = 8;
            // 
            // lblVetPet
            // 
            lblVetPet.AutoSize = true;
            lblVetPet.Location = new Point(15, 18);
            lblVetPet.Name = "lblVetPet";
            lblVetPet.Size = new Size(92, 25);
            lblVetPet.TabIndex = 0;
            lblVetPet.Text = "Pet Name:";
            // 
            // txtVetPet
            // 
            txtVetPet.Location = new Point(175, 15);
            txtVetPet.Name = "txtVetPet";
            txtVetPet.Size = new Size(200, 31);
            txtVetPet.TabIndex = 1;
            // 
            // lblVetName
            // 
            lblVetName.AutoSize = true;
            lblVetName.Location = new Point(15, 55);
            lblVetName.Name = "lblVetName";
            lblVetName.Size = new Size(93, 25);
            lblVetName.TabIndex = 2;
            lblVetName.Text = "Vet Name:";
            // 
            // txtVetName
            // 
            txtVetName.Location = new Point(175, 52);
            txtVetName.Name = "txtVetName";
            txtVetName.Size = new Size(200, 31);
            txtVetName.TabIndex = 3;
            // 
            // btnAssignVet
            // 
            btnAssignVet.BackColor = Color.SeaGreen;
            btnAssignVet.FlatStyle = FlatStyle.Flat;
            btnAssignVet.ForeColor = Color.White;
            btnAssignVet.Location = new Point(410, 30);
            btnAssignVet.Name = "btnAssignVet";
            btnAssignVet.Size = new Size(160, 36);
            btnAssignVet.TabIndex = 4;
            btnAssignVet.Text = "Assign Vet";
            btnAssignVet.UseVisualStyleBackColor = false;
            btnAssignVet.Click += btnAssignVet_Click;
            // 
            // pnlByOwner
            // 
            pnlByOwner.BorderStyle = BorderStyle.FixedSingle;
            pnlByOwner.Controls.Add(lblOwnerSearch);
            pnlByOwner.Controls.Add(txtOwnerSearch);
            pnlByOwner.Controls.Add(btnSearchOwner);
            pnlByOwner.Location = new Point(15, 1015);
            pnlByOwner.Name = "pnlByOwner";
            pnlByOwner.Size = new Size(760, 65);
            pnlByOwner.TabIndex = 9;
            // 
            // lblOwnerSearch
            // 
            lblOwnerSearch.AutoSize = true;
            lblOwnerSearch.Location = new Point(15, 22);
            lblOwnerSearch.Name = "lblOwnerSearch";
            lblOwnerSearch.Size = new Size(120, 25);
            lblOwnerSearch.TabIndex = 0;
            lblOwnerSearch.Text = "Owner Name:";
            // 
            // txtOwnerSearch
            // 
            txtOwnerSearch.Location = new Point(175, 19);
            txtOwnerSearch.Name = "txtOwnerSearch";
            txtOwnerSearch.Size = new Size(220, 31);
            txtOwnerSearch.TabIndex = 1;
            // 
            // btnSearchOwner
            // 
            btnSearchOwner.BackColor = Color.SteelBlue;
            btnSearchOwner.FlatStyle = FlatStyle.Flat;
            btnSearchOwner.ForeColor = Color.White;
            btnSearchOwner.Location = new Point(415, 17);
            btnSearchOwner.Name = "btnSearchOwner";
            btnSearchOwner.Size = new Size(130, 34);
            btnSearchOwner.TabIndex = 2;
            btnSearchOwner.Text = "Find Pets";
            btnSearchOwner.UseVisualStyleBackColor = false;
            btnSearchOwner.Click += btnSearchOwner_Click;
            // 
            // pnlByAge
            // 
            pnlByAge.BorderStyle = BorderStyle.FixedSingle;
            pnlByAge.Controls.Add(lblByAgeInfo);
            pnlByAge.Location = new Point(15, 1090);
            pnlByAge.Name = "pnlByAge";
            pnlByAge.Size = new Size(760, 60);
            pnlByAge.TabIndex = 10;
            // 
            // lblByAgeInfo
            // 
            lblByAgeInfo.AutoSize = true;
            lblByAgeInfo.Location = new Point(15, 20);
            lblByAgeInfo.Name = "lblByAgeInfo";
            lblByAgeInfo.Size = new Size(303, 25);
            lblByAgeInfo.TabIndex = 0;
            lblByAgeInfo.Text = "Pets sorted from youngest to oldest:";
            // 
            // dgvPets
            // 
            dgvPets.AllowUserToAddRows = false;
            dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvPets.ColumnHeadersHeight = 34;
            dgvPets.Location = new Point(19, 1152);
            dgvPets.Name = "dgvPets";
            dgvPets.ReadOnly = true;
            dgvPets.RowHeadersVisible = false;
            dgvPets.RowHeadersWidth = 62;
            dgvPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPets.Size = new Size(757, 247);
            dgvPets.TabIndex = 11;
            // 
            // StaffForm
            // 
            ClientSize = new Size(1034, 620);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Name = "StaffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Staff Dashboard - Vet Clinic";
            pnlMenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlAddPet.ResumeLayout(false);
            pnlAddPet.PerformLayout();
            pnlViewAll.ResumeLayout(false);
            pnlViewAll.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlUpdatePet.ResumeLayout(false);
            pnlUpdatePet.PerformLayout();
            pnlAppointment.ResumeLayout(false);
            pnlAppointment.PerformLayout();
            pnlTreatment.ResumeLayout(false);
            pnlTreatment.PerformLayout();
            pnlBill.ResumeLayout(false);
            pnlBill.PerformLayout();
            pnlAssignVet.ResumeLayout(false);
            pnlAssignVet.PerformLayout();
            pnlByOwner.ResumeLayout(false);
            pnlByOwner.PerformLayout();
            pnlByAge.ResumeLayout(false);
            pnlByAge.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
            ResumeLayout(false);
        }
    }
}