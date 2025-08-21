using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Questions
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (rbtChennai.Checked == true)
            {
                lblMesg.Text = "Wrong Answer";
                lblMesg.ForeColor = Color.Red;
            }
            else if (rbtHyderabad.Checked == true)
            {
                lblMesg.Text = "Wrong Answer";
                lblMesg.ForeColor = Color.Red;
            }
            else if(rbtDelhi.Checked == true)
            {
                lblMesg.Text = "Correct Answer";
                lblMesg.ForeColor = Color.Green;
            }
            else if(rbtBanglore.Checked == true)
            {
                lblMesg.Text = "Wrong Answer";
                lblMesg.ForeColor = Color.Red;
            }
        }
    }
}
