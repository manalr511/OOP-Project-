using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VetClinic.Models;
using VetClinic.Services;

namespace VetClinicDesktop
{
    public partial class AdminForm : Form
    {
        private PetServices petService = new PetServices();
        private StaffServices staffService = new StaffServices();
        private string currentMode = "VIEW_ALL";

        public AdminForm()
        {
            InitializeComponent();
            dgvAdmin.CellClick += dgvAdmin_CellClick;
            OpenMode("VIEW_ALL");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenMode("VIEW_ALL");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenMode("SEARCH");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenMode("UPDATE");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenMode("DELETE");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenMode("APPOINTMENTS");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenMode("TREATMENTS");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            OpenMode("BILLING");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            OpenMode("VETS");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            OpenMode("HISTORY");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            OpenMode("STAFF");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenMode(string mode)
        {
            currentMode = mode;

            pnlViewAll.Visible = false;
            pnlSearchPet.Visible = false;
            pnlUpdatePet.Visible = false;
            pnlDeletePet.Visible = false;
            pnlAppointments.Visible = false;
            pnlTreatments.Visible = false;
            pnlBilling.Visible = false;
            pnlAssignedVets.Visible = false;
            pnlHistoryLogs.Visible = false;
            pnlManageStaff.Visible = false;

            Panel activePanel = pnlViewAll;

            switch (mode)
            {
                case "VIEW_ALL":
                    lblTitle.Text = "1. View All Pets";
                    activePanel = pnlViewAll;
                    LoadPetGrid(petService.ViewAllPets());
                    break;

                case "SEARCH":
                    lblTitle.Text = "2. Search Pet";
                    activePanel = pnlSearchPet;
                    LoadPetGrid(petService.ViewAllPets());
                    break;

                case "UPDATE":
                    lblTitle.Text = "3. Update Pet Record";
                    activePanel = pnlUpdatePet;
                    LoadPetGrid(petService.ViewAllPets());
                    break;

                case "DELETE":
                    lblTitle.Text = "4. Delete Pet Record";
                    activePanel = pnlDeletePet;
                    LoadPetGrid(petService.ViewAllPets());
                    break;

                case "APPOINTMENTS":
                    lblTitle.Text = "5. View Appointments";
                    activePanel = pnlAppointments;
                    LoadPetGrid(petService.ViewAppointment());
                    break;

                case "TREATMENTS":
                    lblTitle.Text = "6. View Treatment Records";
                    activePanel = pnlTreatments;
                    LoadPetGrid(petService.ViewTreatments());
                    break;

                case "BILLING":
                    lblTitle.Text = "7. View Billing Records";
                    activePanel = pnlBilling;
                    LoadPetGrid(petService.ViewBillingRecords());
                    break;

                case "VETS":
                    lblTitle.Text = "8. View Assigned Vets";
                    activePanel = pnlAssignedVets;
                    LoadPetGrid(petService.ViewAssignedVets());
                    break;

                case "HISTORY":
                    lblTitle.Text = "9. View History Logs";
                    activePanel = pnlHistoryLogs;
                    LoadHistoryGrid(petService.ViewAllPets());
                    break;

                case "STAFF":
                    lblTitle.Text = "10. Manage Staff";
                    activePanel = pnlManageStaff;
                    LoadStaffGrid(staffService.ViewAllStaff());
                    break;
            }

            activePanel.Location = new Point(15, 55);
            activePanel.Visible = true;

            int gridTop = activePanel.Bottom + 15;
            dgvAdmin.Location = new Point(15, gridTop);
            dgvAdmin.Height = Math.Max(220, pnlContent.ClientSize.Height - gridTop - 15);
        }

        private void dgvAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvAdmin.Rows[e.RowIndex];

            if (currentMode == "STAFF")
            {
                txtStaffName.Text = row.Cells["StaffName"].Value?.ToString() ?? "";
                txtStaffRole.Text = row.Cells["StaffRole"].Value?.ToString() ?? "";
                txtStaffUser.Text = row.Cells["Username"].Value?.ToString() ?? "";
                txtStaffPass.Text = row.Cells["Password"].Value?.ToString() ?? "";
            }
            else if (dgvAdmin.Columns.Contains("Name"))
            {
                string petName = row.Cells["Name"].Value?.ToString() ?? "";
                txtDelPet.Text = petName;
                txtUpdOldName.Text = petName;
                txtUpdNewName.Text = petName;

                if (dgvAdmin.Columns.Contains("Age"))
                {
                    txtUpdAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
                }
                if (dgvAdmin.Columns.Contains("Breed"))
                {
                    txtUpdBreed.Text = row.Cells["Breed"].Value?.ToString() ?? "";
                }
                if (dgvAdmin.Columns.Contains("Owner"))
                {
                    txtUpdOwner.Text = row.Cells["Owner"].Value?.ToString() ?? "";
                }
                if (dgvAdmin.Columns.Contains("Disease"))
                {
                    txtUpdDisease.Text = row.Cells["Disease"].Value?.ToString() ?? "";
                }
            }
        }

        private void LoadPetGrid(List<Pet> pets)
        {
            dgvAdmin.DataSource = null;
            dgvAdmin.Columns.Clear();
            dgvAdmin.DataSource = pets.Select(p => new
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

        private void LoadHistoryGrid(List<Pet> pets)
        {
            dgvAdmin.DataSource = null;
            dgvAdmin.Columns.Clear();
            dgvAdmin.DataSource = pets
                .Where(p => p.GetVisitCount() > 0 || p.GetTreatment() != "" || p.GetAppointmentDate() != "")
                .Select(p => new
                {
                    Name = p.GetName(),
                    Owner = p.GetOwnerName(),
                    Disease = p.GetDisease(),
                    Visits = p.GetVisitCount(),
                    LastAppointment = p.GetAppointmentDate(),
                    Treatment = p.GetTreatment(),
                    AssignedVet = p.GetAssignedVet(),
                    TotalBill = p.GetTotalBill()
                }).ToList();
        }

        private void LoadStaffGrid(List<Staff> staffList)
        {
            dgvAdmin.DataSource = null;
            dgvAdmin.Columns.Clear();
            dgvAdmin.DataSource = staffList.Select(s => new
            {
                StaffName = s.GetStaffName(),
                StaffRole = s.GetStaffRole(),
                Username = s.GetStaffUsername(),
                Password = s.GetStaffPassword()
            }).ToList();
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            LoadPetGrid(petService.ViewAllPets());
        }

        private void btnSearchPet_Click(object sender, EventArgs e)
        {
            Pet found = petService.SearchByName(txtSearchPet.Text.Trim());
            if (found != null)
            {
                LoadPetGrid(new List<Pet> { found });
            }
            else
            {
                MessageBox.Show("Pet not found.");
            }
        }

        private void btnUpdatePet_Click(object sender, EventArgs e)
        {
            try
            {
                int age = int.Parse(txtUpdAge.Text.Trim());
                bool ok = petService.UpdatePet(
                    txtUpdOldName.Text.Trim(),
                    txtUpdNewName.Text.Trim(),
                    age,
                    txtUpdBreed.Text.Trim(),
                    txtUpdOwner.Text.Trim(),
                    txtUpdDisease.Text.Trim()
                );

                MessageBox.Show(ok ? "Pet updated successfully!" : "Pet not found.");
                LoadPetGrid(petService.ViewAllPets());
            }
            catch
            {
                MessageBox.Show("Please enter a valid number for Age.");
            }
        }

        private void btnDeletePet_Click(object sender, EventArgs e)
        {
            string name = txtDelPet.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter or select a Pet Name to delete.");
                return;
            }

            bool ok = petService.DeletePet(name);
            MessageBox.Show(ok ? "Pet deleted successfully!" : "Pet not found.");
            txtDelPet.Clear();
            LoadPetGrid(petService.ViewAllPets());
        }

        private void btnRefreshApp_Click(object sender, EventArgs e)
        {
            LoadPetGrid(petService.ViewAppointment());
        }

        private void btnRefreshTreat_Click(object sender, EventArgs e)
        {
            LoadPetGrid(petService.ViewTreatments());
        }

        private void btnRefreshBill_Click(object sender, EventArgs e)
        {
            LoadPetGrid(petService.ViewBillingRecords());
        }

        private void btnRefreshVet_Click(object sender, EventArgs e)
        {
            LoadPetGrid(petService.ViewAssignedVets());
        }

        private void btnRefreshHistory_Click(object sender, EventArgs e)
        {
            LoadHistoryGrid(petService.ViewAllPets());
        }

        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            string name = txtStaffName.Text.Trim();
            string role = txtStaffRole.Text.Trim();
            string user = txtStaffUser.Text.Trim();
            string pass = txtStaffPass.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please enter Staff Name, Username, and Password.");
                return;
            }

            Staff s = new Staff(name, role, user, pass);
            staffService.AddStaff(s);
            MessageBox.Show("Staff added successfully!");

            txtStaffName.Clear();
            txtStaffRole.Clear();
            txtStaffUser.Clear();
            txtStaffPass.Clear();
            LoadStaffGrid(staffService.ViewAllStaff());
        }

        private void btnDeleteStaff_Click(object sender, EventArgs e)
        {
            string name = txtStaffName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter or select Staff Name to delete.");
                return;
            }

            bool ok = staffService.DeleteStaff(name);
            MessageBox.Show(ok ? "Staff deleted successfully!" : "Staff not found.");

            txtStaffName.Clear();
            txtStaffRole.Clear();
            txtStaffUser.Clear();
            txtStaffPass.Clear();
            LoadStaffGrid(staffService.ViewAllStaff());
        }

        private void btnViewStaff_Click(object sender, EventArgs e)
        {
            LoadStaffGrid(staffService.ViewAllStaff());
        }
    }
}