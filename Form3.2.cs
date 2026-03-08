using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PracticeWork3._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = calculate;
            this.CancelButton = Clear;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void calculate_Click(object sender, EventArgs e)
        {
            int cost;
            decimal amount = nudAmount.Value;
            decimal total;
            string selectedType;
            if (radioButton1.Checked)
            {
                cost = 70;
                total = amount > 20 ? (cost * amount) * 0.85m : (cost * amount);
                selectedType = radioButton1.Text;

            } else if (radioButton2.Checked)
            {
                cost = 90;
                total = amount > 20 ? (cost * amount) * 0.85m : (cost * amount);
                selectedType = radioButton2.Text;
            } else
            {
                MessageBox.Show($"Ви не вибрали тип пива.");
                return;
            }

            string text = $"Ви обрали тип пива: {selectedType}. {Environment.NewLine}" +
                $"Загальна кількість товару: {amount}. {Environment.NewLine}" +
                 $"Загальна ціна за товар {total} грн. {Environment.NewLine}";
            txtResults.Text = text;
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtResults.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            nudAmount.Value = 0;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
        }
    }
}
