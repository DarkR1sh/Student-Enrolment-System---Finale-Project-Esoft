using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudentEnrollmentSystem
{
    public partial class Student_Registration : Form
    {
        public Student_Registration()
        {
            InitializeComponent();
        }

        private void Student_Registration_Load(object sender, EventArgs e)
        {
            LoadRegNumbers();
        }

        // Fills the Reg No combo box with every student currently in the database.
        private void LoadRegNumbers()
        {
            regnocombobox.Items.Clear();
            string query = "SELECT regNo FROM Student ORDER BY regNo";

            using (SqlConnection conn = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    regnocombobox.Items.Add(reader["regNo"].ToString());
                }
            }
        }

        // Rebuilt to match your "Register" flow: fills the given boxes, clicks Register,
        // adds the data to the database, and shows a success message box.
        private void btnregister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtfirstname.Text) || string.IsNullOrWhiteSpace(txtlastname.Text))
            {
                MessageBox.Show("First Name and Last Name are required.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gender = rbmale.Checked ? "Male" : (rbfemale.Checked ? "Female" : "");

            string query = @"INSERT INTO Student
                              (firstname, lastname, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentname, nic, contactnumber)
                              VALUES
                              (@firstname, @lastname, @dob, @gender, @address, @email, @mobile, @home, @parentname, @nic, @contactnumber)";

            using (SqlConnection conn = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@firstname", txtfirstname.Text);
                cmd.Parameters.AddWithValue("@lastname", txtlastname.Text);
                cmd.Parameters.AddWithValue("@dob", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobilenumber.Text);
                cmd.Parameters.AddWithValue("@home", txthomephone.Text);
                cmd.Parameters.AddWithValue("@parentname", txtparentname.Text);
                cmd.Parameters.AddWithValue("@nic", txtnic.Text);
                cmd.Parameters.AddWithValue("@contactnumber", txtcontactnumber.Text);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Record was added Successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnclera_Click(sender, e);
                    LoadRegNumbers();
                }
                else
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Saves changes to the currently selected Reg No.
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (regnocombobox.SelectedIndex == -1 && string.IsNullOrWhiteSpace(regnocombobox.Text))
            {
                MessageBox.Show("Please select a Reg No to update.", "No Record Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gender = rbmale.Checked ? "Male" : (rbfemale.Checked ? "Female" : "");

            string query = @"UPDATE Student SET
                              firstname = @firstname, lastname = @lastname, dateOfBirth = @dob, gender = @gender,
                              address = @address, email = @email, mobilePhone = @mobile, homePhone = @home,
                              parentname = @parentname, nic = @nic, contactnumber = @contactnumber
                              WHERE regNo = @regno";

            using (SqlConnection conn = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@firstname", txtfirstname.Text);
                cmd.Parameters.AddWithValue("@lastname", txtlastname.Text);
                cmd.Parameters.AddWithValue("@dob", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                cmd.Parameters.AddWithValue("@email", txtemail.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobilenumber.Text);
                cmd.Parameters.AddWithValue("@home", txthomephone.Text);
                cmd.Parameters.AddWithValue("@parentname", txtparentname.Text);
                cmd.Parameters.AddWithValue("@nic", txtnic.Text);
                cmd.Parameters.AddWithValue("@contactnumber", txtcontactnumber.Text);
                cmd.Parameters.AddWithValue("@regno", regnocombobox.Text);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Record Updated Sucessfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Your original "btndelete_Click" code, adapted to the Student table/columns.
        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure, Do you really want to Delete this record", "Exit Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                string regno = regnocombobox.Text;

                string query = "DELETE FROM Student WHERE regNo = @regno";

                using (SqlConnection conn = DBHelper.GetConnection())
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@regno", regno);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record Deleted Sucessfully");
                            btnclera_Click(sender, e);
                            LoadRegNumbers();
                        }
                        else
                        {
                            MessageBox.Show("Error");
                        }
                    }
                }
            }
            else if (dialog == DialogResult.No)
            {
                MessageBox.Show("Record Not Deleted");
            }
        }

        // Your original "btnclera_Click" code, unchanged.
        private void btnclera_Click(object sender, EventArgs e)
        {
            regnocombobox.Text = "";
            txtfirstname.Clear();
            txtlastname.Clear();
            dateTimePicker1.Value = DateTime.Now;
            rbmale.Checked = false;
            rbfemale.Checked = false;
            txtaddress.Clear();
            txtemail.Clear();
            txtmobilenumber.Clear();
            txthomephone.Clear();
            txtparentname.Clear();
            txtnic.Clear();
            txtcontactnumber.Clear();
        }

        // Loads the selected student's details into the form for viewing/editing.
        private void regnocombobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (regnocombobox.SelectedIndex == -1) return;

            string query = "SELECT * FROM Student WHERE regNo = @regno";

            using (SqlConnection conn = DBHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@regno", regnocombobox.Text);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtfirstname.Text = reader["firstname"].ToString();
                    txtlastname.Text = reader["lastname"].ToString();
                    if (reader["dateOfBirth"] != DBNull.Value)
                        dateTimePicker1.Value = Convert.ToDateTime(reader["dateOfBirth"]);
                    string gender = reader["gender"].ToString();
                    rbmale.Checked = gender == "Male";
                    rbfemale.Checked = gender == "Female";
                    txtaddress.Text = reader["address"].ToString();
                    txtemail.Text = reader["email"].ToString();
                    txtmobilenumber.Text = reader["mobilePhone"].ToString();
                    txthomephone.Text = reader["homePhone"].ToString();
                    txtparentname.Text = reader["parentname"].ToString();
                    txtnic.Text = reader["nic"].ToString();
                    txtcontactnumber.Text = reader["contactnumber"].ToString();
                }
            }
        }

        // Your original "btnexit_Click" code, adapted to a LinkLabel.
        private void btnexit_Click(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to exit?", "Exit Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (dialog == DialogResult.No)
            {
                // stay on this form
            }
        }

        private void lnkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
