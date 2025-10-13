using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegisterationForm
{
    public partial class frmRegisteration : Form
    {
        public frmRegisteration()
        {
            InitializeComponent();
            cmbCountry.Items.Add("Yemen");
        }

        private void frmRegisteration_Load(object sender, EventArgs e)
        {

        }

        private void submitData(object sender, EventArgs e)
        {
            lblResoult.Text = "Name: " + txtName.Text + "\nEmail: " + txtEmail.Text + "\nPassword: " + txtPassword.Text;
            lblResoult.Text += "\nColor: " + lblSelectedcolor.Text + "\nGender: " + (rdoFamale.Checked ? "Female" : "Male") + "\nBirthDate: " + dtpBirthdate.Value.ToShortDateString();
            lblResoult.Text += "\nCountry: " + cmbCountry.SelectedValue;
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                lblSelectedcolor.Text = ("rgba(" + cd.Color.R + "," + cd.Color.G + "," + cd.Color.B + "," + cd.Color.A + ")");
            }
            else
            {
                MessageBox.Show("You should choose color.");
            }
        }
    }
}
