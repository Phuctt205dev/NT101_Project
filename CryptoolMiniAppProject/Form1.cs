using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptoolMiniAppProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnRSA_Click(object sender, EventArgs e)
        {
            this.Hide();
            RSAForm rSAForm = new RSAForm();
            rSAForm.FormClosed+= (s, args) => this.Show();
            rSAForm.ShowDialog();
        }

        private void btnPlayFair_Click(object sender, EventArgs e)
        {
            this.Hide();
            PlayFairForm playFairForm = new PlayFairForm();
            playFairForm.FormClosed += (s, args) => this.Show();
            playFairForm.ShowDialog();
        }

        private void btnManual_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManualForm manualForm = new ManualForm();
            manualForm.FormClosed += (s, args) => this.Show();
            manualForm.ShowDialog();
        }
    }
}
