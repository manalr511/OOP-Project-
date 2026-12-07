using VetClinic.Models;
using VetClinic.Services;

namespace VetClinicDesktop
{
    public partial class StaffForm : Form
    {
        private readonly PetServices petService = new PetServices();

        public StaffForm()
        {
            InitializeComponent();
            dgvPets.CellClick += dgvPets_CellClick;
            OpenMode("ADD");
        }

        private void btnMenu1_Click(object? sender, EventArgs e) => OpenMode("ADD");
        private void btnMenu2_Click(object? sender, EventArgs e) => OpenMode("VIEW_ALL");
        private void btnMenu3_Click(object? sender, EventArgs e) => OpenMode("SEARCH");
        private void btnMenu4_Click(object? sender, EventArgs e) => OpenMode("UPDATE");
        private void btnMenu5_Click(object? sender, EventArgs e) => OpenMode("APPOINTMENT");
        private void btnMenu6_Click(object? sender, EventArgs e) => OpenMode("TREATMENT");
        private void btnMenu7_Click(object? sender, EventArgs e) => OpenMode("BILL");
        private void btnMenu8_Click(object? sender, EventArgs e) => OpenMode("VET");
        private void btnMenu9_Click(object? sender, EventArgs e) => OpenMode("BY_OWNER");
        private void btnMenu10_Click(object? sender, EventArgs e) => OpenMode("BY_AGE");
        private void btnMenu11_Click(object? sender, EventArgs e) => this.Close();

        private void OpenMode(string mode)
        {
            pnlAddPet.Visible = false;
            pnlViewAll.Visible = false;
            pnlSearch.Visible = false;
            pnlUpdatePet.Visible = false;
            pnlAppointment.Visible = false;
            pnlTreatment.Visible = false;
            pnlBill.Visible = false;
            pnlAssignVet.Visible = false;
            pnlByOwner.Visible = false;
            pnlByAge.Visible = false;

            Panel activePanel = pnlAddPet;

            switch (mode)
            {
                case "ADD":
                    lblTitle.Text = "1. Add Pet Record";
                    activePanel = pnlAddPet;
                    break;
                case "VIEW_ALL":
                    lblTitle.Text = "2. View All Pets";
                    activePanel = pnlViewAll;
                    break;
                case "SEARCH":
                    lblTitle.Text = "3. Search Pet";
                    activePanel = pnlSearch;
                    break;
                case "UPDATE":
                    lblTitle.Text = "4. Update Pet Record";
                    activePanel = pnlUpdatePet;
                    break;
                case "APPOINTMENT":
                    lblTitle.Text = "5. Book Appointment";
                    activePanel = pnlAppointment;
                    break;
                case "TREATMENT":
                    lblTitle.Text = "6. Add Treatment Record";
                    activePanel = pnlTreatment;
                    break;
                case "BILL":
                    lblTitle.Text = "7. Generate Bill";
                    activePanel = pnlBill;
                    break;
                case "VET":
                    lblTitle.Text = "8. Assign Patient To Vet";
                    activePanel = pnlAssignVet;
                    break;
                case "BY_OWNER":
                    lblTitle.Text = "9. View Pets By Owner Name";
                    activePanel = pnlByOwner;
                    break;
                case "BY_AGE":
                    lblTitle.Text = "10. View Pets According To Age";
                    activePanel = pnlByAge;
                    break;
            }

            activePanel.Location = new Point(15, 55);
            activePanel.Visible = true;

            int gridTop = activePanel.Bottom + 15;
            dgvPets.Location = new Point(15, gridTop);
            dgvPets.Height = Math.Max(220, pnlContent.ClientSize.Height - gridTop - 15);

            if (mode == "BY_AGE")
                LoadGrid(petService.SortByAge());
            else
                LoadGrid(petService.ViewAllPets());
        }

        private void dgvPets_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPets.Rows[e.RowIndex];
            string petName = row.Cells["Name"].Value?.ToString() ?? "";

            // Auto-fill Update panel boxes when clicking a row
            txtUpdOldName.Text = petName;
            txtUpdNewName.Text = petName;
            txtUpdAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
            txtUpdBreed.Text = row.Cells["Breed"].Value?.ToString() ?? "";
            txtUpdOwner.Text = row.Cells["Owner"].Value?.ToString() ?? "";
            txtUpdDisease.Text = row.Cells["Disease"].Value?.ToString() ?? "";

            // Auto-fill Pet Name in other panels
            txtAppPet.Text = petName;
            txtTreatPet.Text = petName;
            txtBillPetName.Text = petName;
            txtVetPet.Text = petName;
        }

        private void LoadGrid(List<Pet> pets)
        {
            dgvPets.DataSource = null;
            dgvPets.Columns.Clear();
            dgvPets.DataSource = pets.Select(p => new
            {
                Name = p.GetName(),
                Age = p.GetAge(),
                Breed = p.GetBreed(),
                Owner = p.GetOwnerName(),
                Disease = p.GetDisease(),
                Appointment = p.GetAppointmentDate(),
                Treatment = p.GetTreatment(),
                TotalBill = p.GetTotalBill(),
                Visits = p.GetVisitCount(),
                AssignedVet = p.GetAssignedVet()
            }).ToList();
        }

        // 1. Add Pet
        private void btnAddPet_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtAddAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid number for Pet Age.");
                return;
            }

            Pet p = new Pet(txtAddName.Text.Trim(), age, txtAddBreed.Text.Trim(), txtAddOwner.Text.Trim(), txtAddDisease.Text.Trim(), "", "", 0, 0, "");
            petService.AddPet(p);
            MessageBox.Show("Pet added successfully!");

            txtAddName.Clear(); txtAddAge.Clear(); txtAddBreed.Clear(); txtAddOwner.Clear(); txtAddDisease.Clear();
            LoadGrid(petService.ViewAllPets());
        }

        // 2. View All
        private void btnRefreshAll_Click(object? sender, EventArgs e)
        {
            LoadGrid(petService.ViewAllPets());
        }

        // 3. Search Pet
        private void btnSearchPet_Click(object? sender, EventArgs e)
        {
            Pet found = petService.SearchByName(txtSearchPet.Text.Trim());
            if (found != null)
                LoadGrid(new List<Pet> { found });
            else
                MessageBox.Show("Pet not found.");
        }

        // 4. Update Pet
        private void btnUpdatePet_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtUpdAge.Text.Trim(), out int age))
            {
                MessageBox.Show("Please enter a valid number for New Age.");
                return;
            }

            bool ok = petService.UpdatePet(
                txtUpdOldName.Text.Trim(),
                txtUpdNewName.Text.Trim(),
                age,
                txtUpdBreed.Text.Trim(),
                txtUpdOwner.Text.Trim(),
                txtUpdDisease.Text.Trim()
            );

            MessageBox.Show(ok ? "Pet updated successfully!" : "Pet not found.");
            LoadGrid(petService.ViewAllPets());
        }

        // 5. Book Appointment
        private void btnBookApp_Click(object? sender, EventArgs e)
        {
            bool ok = petService.BookAppointment(txtAppPet.Text.Trim(), txtAppDate.Text.Trim());
            MessageBox.Show(ok ? "Appointment booked!" : "Pet not found.");
            LoadGrid(petService.ViewAllPets());
        }

        // 6. Add Treatment
        private void btnSaveTreat_Click(object? sender, EventArgs e)
        {
            bool ok = petService.AddTreatment(txtTreatPet.Text.Trim(), txtTreatVal.Text.Trim());
            MessageBox.Show(ok ? "Treatment saved!" : "Pet not found.");
            LoadGrid(petService.ViewAllPets());
        }

        // 7. Generate Bill
        private void btnCalcBill_Click(object? sender, EventArgs e)
        {
            if (!float.TryParse(txtCFee.Text, out float cf) ||
                !float.TryParse(txtMedFee.Text, out float mf) ||
                !float.TryParse(txtTreatFee.Text, out float tf))
            {
                MessageBox.Show("Enter valid fee numbers.");
                return;
            }

            bool ok = petService.CalculateBill(txtBillPetName.Text.Trim(), cf, mf, tf);
            MessageBox.Show(ok ? "Bill generated!" : "Pet not found.");
            LoadGrid(petService.ViewAllPets());
        }

        // 8. Assign Vet
        private void btnAssignVet_Click(object? sender, EventArgs e)
        {
            bool ok = petService.AssignVet(txtVetPet.Text.Trim(), txtVetName.Text.Trim());
            MessageBox.Show(ok ? "Vet assigned!" : "Pet not found.");
            LoadGrid(petService.ViewAllPets());
        }

        // 9. View Pets By Owner
        private void btnSearchOwner_Click(object? sender, EventArgs e)
        {
            LoadGrid(petService.ViewPetByOwner(txtOwnerSearch.Text.Trim()));
        }

        // 10. Sort By Age
        private void btnSortAge_Click(object? sender, EventArgs e)
        {
            LoadGrid(petService.SortByAge());
        }

        private void lblUpdOldName_Click(object sender, EventArgs e)
        {

        }
    }
}