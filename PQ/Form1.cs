using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PQ
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Form2 form2 = new Form2();
                string n = textBox1.Text;
                int a = int.Parse(textBox2.Text);
                double w = double.Parse(textBox3.Text);
                double h = double.Parse(textBox4.Text);
                double amr = 0, bmr = 0;
                if (radioButton2.Checked)
                {
                    bmr = 655.1 + (9.563*w)+(1.850*h)-(4.676*a);
                }
                else if (radioButton1.Checked)
                {
                    bmr = 66.47+(13.75*w)+(5.003*h)-(6.755*a);
                }
                if (radioButton3.Checked)
                    {
                        amr = bmr*1.2;
                    }
                else if (radioButton4.Checked)
                    {
                        amr = bmr*1.375;
                    }
                else if (radioButton5.Checked)
                    {
                        amr = bmr*1.55;
                    }
                else if (radioButton6.Checked)
                    {
                        amr = bmr*1.725;
                    }
                    form2.textBox5.Text = bmr.ToString();
                form2.textBox6.Text = amr.ToString();
                form2.textBox1.Text = n.ToString();
                form2.textBox2.Text = a.ToString();
                form2.textBox3.Text = w.ToString();
                form2.textBox4.Text = h.ToString();
                form2.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fontDialog1 = new FontDialog();
            fontDialog1.ShowDialog();
            textBox1.Font = fontDialog1.Font;
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            colorDialog1 = new ColorDialog();
            colorDialog1.ShowDialog();
            textBox1.ForeColor = colorDialog1.Color;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
