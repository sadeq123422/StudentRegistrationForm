using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;

namespace StudentRegistrationForm
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }



        private void btnReset_Click(object sender, EventArgs e)
        {
            // Clear text fields
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            // Uncheck radio buttons
            rdoMale.Checked = false;

            rdoFemale.Checked = false;
            rdoOther.Checked = false;
            // Reset dropdown list selection
            cmbCountry.SelectedIndex = -1;
            // Reset Date Picker to current date
            dtpBirthdate.Value = DateTime.Now;
            // Reset favorite color label
            lblSelectedColor.Text = "No Color Selected";
            // Clear result label
            lblResult.Text = "";

            // Clear student picture
            picStudent.Image = null;

            // Set focus back to the first input field
            txtName.Focus();
        }



        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }
        }


        private void btnUpload_Click(object sender, EventArgs e)
        {
            // Create an OpenFileDialog
            OpenFileDialog openFileDialog = new OpenFileDialog();
            // Set file filters (allow only image files)
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Display selected image in PictureBox
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate fields before saving
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email beforesaving!", "Validation Error", MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                return;
            }
            // Prepare data in a structured text format
            string data = $"{txtName.Text}\n" +
            $"{txtEmail.Text}\n" +
            $"{txtPassword.Text}\n" +
            $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" +
$"{dtpBirthdate.Value.ToShortDateString()}\n" + $"{cmbCountry.SelectedItem?.ToString()}\n" + $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" + $"{(picStudent.Image != null ? "student_picture.jpg" : "NoImage")}\n";


            // Save to text file
            File.WriteAllText("student_data.txt", data);
            // Save the image if available

            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
                MessageBox.Show("Data saved successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }





        }

        private void btnLoad_Click(object sender, EventArgs e)
        {

            // Check if file exists
            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No saved data found!", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Read all lines from the text file
            string[] lines = File.ReadAllLines("student_data.txt");
            // Ensure file has the expected number of lines
            if (lines.Length < 8)
            {
                MessageBox.Show("Saved data is incomplete or corrupted!", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            // Populate form fields
            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];
            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;
            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color: " + lines[6];
            // Load image if available
            if (File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg")
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }
            else
            {
                picStudent.Image = null;
            }
            MessageBox.Show("Data loaded successfully!", "Success",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    
}
}

