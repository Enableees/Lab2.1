using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
            textBox1.Text = Properties.Settings.Default.input.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text;
            Properties.Settings.Default.input = input;
            Properties.Settings.Default.Save();

            if (!int.TryParse(input, out int number))
            {
                MessageBox.Show("Ошибка: введите целое число");
                return;
            }

            string result = Logic.CheckDigitOrder(number);
            MessageBox.Show(result);
        }
    }
    public class Logic
    {
        public static string CheckDigitOrder(int number)
        {
            if (number < 0)
                number = -number;

            if (number < 10)
                return "Последовательность упорядочена по возрастанию";

            int previousDigit = number % 10;
            number = number / 10;

            while (number > 0)
            {
                int currentDigit = number % 10;

                if (currentDigit >= previousDigit)
                {
                    return "Последовательность не упорядочена по возрастанию";
                }

                previousDigit = currentDigit;
                number = number / 10;
            }

            return "Последовательность упорядочена по возрастанию";
        }
    }
}
