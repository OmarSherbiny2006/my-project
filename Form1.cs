using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_GYM
{
    public partial class Form1 : Form
    {
        List<Member> membersList = new List<Member>();// List to hold our members
        public Form1()
        {
            InitializeComponent();
        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            // 1. Create a new Member object and fill it with data from UI
            Member newMember = new Member();
            newMember.MemberID = txtMemberID.Text;
            newMember.FullName = txtFullName.Text;
            newMember.PhoneNumber = txtPhone.Text;
            newMember.MembershipPlan = cmbPlan.SelectedItem.ToString();
            newMember.ExpiryDate = DateTime.Now.AddMonths(1); // Default 1 month

            // 2. Add to our List
            membersList.Add(newMember);

            // 3. Refresh the DataGridView to show the new member
            dgvMembers.DataSource = null; // Reset
            dgvMembers.DataSource = membersList; // Bind new data

            // 4. Clear the textboxes for the next entry
            txtMemberID.Clear();
            txtFullName.Clear();
            txtPhone.Clear();

            MessageBox.Show("Member Added Successfully!");
        }
    }
}
