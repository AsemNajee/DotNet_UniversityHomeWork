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

namespace StudentRegisterationForm
{
    public partial class frmRegisteration : Form
    {
        public frmRegisteration()
        {
            InitializeComponent();
            cmbCountry.Items.Add("Yemen");
        }
        bool colorChoosed = false;

        private void showValidationError(string text)
        {
            MessageBox.Show(text, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void reset(object sender, EventArgs e)
        {
            txtEmail.Text = "";
            txtName.Text = "";
            txtPassword.Text = "";
            rdoFamale.Checked = false;
            rdoMale.Checked = false;
            colorChoosed = false;
            lblSelectedcolor.Text = "No Color Selected";
            dtpBirthdate.Value = DateTime.Now;
            cmbCountry.SelectedIndex = -1;
            lblResoult.Text = "";
            picStudent.Image = null;
            txtName.Focus();
        }

        private bool checkValidation()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                showValidationError("Name is required");
                txtName.Focus();
                return false;
            }
            if (!Regex.IsMatch(txtEmail.Text, @"^[A-Za-z][A-Za-z0-9._-]*@[A-Za-z0-9]+\.[A-Za-z]+$") /* validation for email */)
            {
                showValidationError("Email is not valid");
                txtEmail.Focus();
                return false;
            }
            if (txtPassword.TextLength < 6 || txtPassword.TextLength > 100)
            {
                showValidationError("Password must have 6-100 character");
                txtPassword.Focus();
                return false;
            }
            if (!rdoMale.Checked && !rdoFamale.Checked)
            {
                showValidationError("You should choose your gender.");
                grpGender.Focus();
                return false;
            }
            if (!colorChoosed)
            {
                showValidationError("You must choose a color.");
                btnPickColor.Focus();
                return false;
            }
            if (dtpBirthdate.Value.Year < DateTime.Now.Year - 10)
            {
                showValidationError("Your age must be greater than 10 years");
                dtpBirthdate.Focus();
                return false;
            }
            return true;
        }

        private string getResult()
        {
            string result = "Name: " + txtName.Text + "\nEmail: " + txtEmail.Text + "\nPassword: " + txtPassword.Text;
            result += "\nColor: " + lblSelectedcolor.Text + "\nGender: " + (rdoFamale.Checked ? "Female" : "Male") + "\nBirthDate: " + dtpBirthdate.Value.ToShortDateString();
            result += "\nCountry: " + cmbCountry.SelectedItem + ".";
            return result;
        }

        private void submitData(object sender, EventArgs e)
        {
            if (!checkValidation())
            {
                return;
            }
            lblResoult.Text = getResult();
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                colorChoosed = true;
                lblSelectedcolor.Text = ("rgba(" + cd.Color.R + "," + cd.Color.G + "," + cd.Color.B + "," + cd.Color.A + ")");
                lblSelectedcolor.Text = cd.Color.Name;
            }
            else
            {
                MessageBox.Show(String.Format("You should choose color.", 1, 12, 3));
            }
        }

        private void btnPickImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "image Files|*.jpg;*.png";
            if(ofd.ShowDialog() == DialogResult.OK){
                picStudent.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void save(object sender, EventArgs e)
        {
            if (!checkValidation())
            {
                return;
            }
            File.WriteAllText("data.json", getResult());
            MessageBox.Show("Data is saved successfully");
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            if (!File.Exists("data.json"))
            {
                MessageBox.Show("No saved data.", "", MessageBoxButtons.OK);
            }
            lblResoult.Text = File.ReadAllText("data.json");
        }
    }
}
