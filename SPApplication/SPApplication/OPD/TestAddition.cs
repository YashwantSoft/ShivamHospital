using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SPApplication.OPD
{
    public partial class TestAddition : Form
    {
        public TestAddition()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           // int a, b, c;
            //c = a + b;
            // Messagebox.show("Addition"c);
        }

        private void button1_Click(object sender, EventArgs e)
        {
          //  int a, b, c;
            // MessageBoxButtons.show(Enter ValueTask,a) ;
        }



        private void button2_Click(object sender, EventArgs e)
        {
            int a, b, c;
            a = Convert.ToInt32(text1.Text);

            b = Convert.ToInt32(text2.Text);
            c = a + b;
            text3.Text = c.ToString();

           // MessageBoxButtons.show(Enter ValueTask ,b);
              
        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            int a, b, c;
            
        }

        private void text1_TextChanged(object sender, EventArgs e)
        {

        }
    }
        
}
