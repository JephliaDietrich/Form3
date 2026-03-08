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
            txtPriceLight.Text = "70 грн.";
            txtPriceDark.Text = "90 грн";
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void calculate_Click(object sender, EventArgs e)
        {
            int cost = 0;
            decimal amountforLight = nudAmount1.Value;
            decimal amountforDark = nudAmount2.Value;
            decimal amount = 0m;
            decimal total = 0m;
            decimal totalforLight = 0m;
            decimal totalforDark = 0m;
            string selectedType = "";
            if (chkLight.Checked)
            {
                cost = 70;
                totalforLight = amountforLight * cost;
                selectedType += chkLight.Text + ", ";
                amount += amountforLight;

            } if (chkDark.Checked)
            {
                cost = 90;
                totalforDark = amountforDark * cost;
                selectedType += chkDark.Text;
                amount += amountforDark;
            } 
            
            if(!chkLight.Checked && !chkDark.Checked)
            {
                MessageBox.Show($"Ви не вибрали тип пива.");
                return;
            }

            if(amountforDark +  amountforLight > 20)
            {
                total = (totalforLight + totalforDark) * 0.85m;
            } else
                total = totalforLight + totalforDark;
            selectedType = selectedType.TrimEnd(' ', ',');
            string text = $"Ви обрали тип пива: {selectedType}. {Environment.NewLine}" +
                $"Загальна кількість товару: {amount}. {Environment.NewLine}" +
                 $"Загальна ціна за товар {total} грн. {Environment.NewLine}";
            txtResults.Text = text;
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtResults.Text = "";
            chkDark.Checked = false;
            chkLight.Checked = false;
            nudAmount1.Value = 0;
            nudAmount2.Value = 0;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void txtResults_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void nudAmount_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
