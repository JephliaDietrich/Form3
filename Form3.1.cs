using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pract1._2
{
    public partial class Form1 : Form
    {

       
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = button1;
            this.CancelButton = button2;

            string[] course = {"1", "2", "3", "4"};
            comboBox1.Items.AddRange(course);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string lastname = textBox2.Text;
            string group = textBox4.Text;
            

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введіть ім'я.");
                return;
            }

            if (string.IsNullOrWhiteSpace(lastname))
            {
                MessageBox.Show("Введіть призвіще.");
                return;
            }

            string sex;

            if (radioButton1.Checked)
            {
                sex = radioButton1.Text;
            }
            else if (radioButton2.Checked)
            {
                 sex = radioButton2.Text;
            } else
            {
                MessageBox.Show("Будь ласка, виберіть стать.");
                return;
            }

            if (string.IsNullOrWhiteSpace(group))
            {
                MessageBox.Show("Введіть групу.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Виберіть курс.");
                return;
            }
            string course = comboBox1.SelectedItem.ToString();
            string year = dateTimePicker1.Value.ToShortDateString();

            string text = $"Ім'я: {name}{Environment.NewLine}" +
               $"Прізвище: {lastname}{Environment.NewLine}" +
               $"Стать: {sex}{Environment.NewLine}" +
               $"Рік: {year}{Environment.NewLine}" +
               $"Група: {group}{Environment.NewLine}" +
               $"Курс: {course}{Environment.NewLine}";

            textBox6.Text = text;


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'')
            {
                e.Handled = true;
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '>') {
                e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
