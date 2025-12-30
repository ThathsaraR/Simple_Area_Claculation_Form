using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lbl_reset_Click(object sender, EventArgs e)
        {
            txt_area.Text = "";
            txt_heig.Text = "";
            txt_wid.Text = "";
        }

        private void btn_cal_Click(object sender, EventArgs e)
        {
            double height;
            double width;

            height = Convert.ToDouble(txt_heig.Text);
            width = Convert.ToDouble(txt_wid.Text);

            double area;
            area = width * height;

            txt_area.Text = Convert.ToString(area);

        }
    }
}
