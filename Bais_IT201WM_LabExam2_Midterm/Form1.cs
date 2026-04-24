using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bais_IT201WM_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void quantity_price_convert();
        {
            qty= Convert.ToInt32(quantityTxtbox.Text);
            price = Convert.ToInt32(priceTxtbox.Text);  
          

        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void quantityTxtbox_TextChanged(object sender, EventArgs e)
        {
            quantityTxtbox.Clear();
            quantityTxtbox.Focus();
        }
    }

}
