using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculation
{
    public partial class Form1 : Form
    {
        private string _operator;
        private bool _isNewEntry;
        private decimal _firstNumber;
        public Form1()
        {
            InitializeComponent();
        }

        private void EnterDigit(string digit)
        {
            if (_isNewEntry)
            {
                textBox1.Text = digit;
            }
            else
            {
                textBox1.Text += digit;
            }
        }

        private void Operator_click(string op)
        {
            _firstNumber = decimal.Parse(textBox1.Text);
            _operator = op;
            _isNewEntry = true;
        }
        private void button10_Click(object sender, EventArgs e)
                => EnterDigit("0");




        private void button17_Click(object sender, EventArgs e)
                => Operator_click("-");




        private void button1_Click(object sender, EventArgs e)
        => EnterDigit("1");



        private void button2_Click(object sender, EventArgs e) => EnterDigit("2");



        private void button3_Click(object sender, EventArgs e)
                => EnterDigit("3");


        private void button4_Click(object sender, EventArgs e)
                => EnterDigit("4");




        private void button5_Click(object sender, EventArgs e)
                => EnterDigit("5");




        private void button6_Click(object sender, EventArgs e)
                => EnterDigit("6");




        private void button7_Click(object sender, EventArgs e)
                => EnterDigit("7");




        private void button8_Click(object sender, EventArgs e)
                => EnterDigit("8");




        private void button9_Click(object sender, EventArgs e)
                => EnterDigit("9");




        private void button11_Click(object sender, EventArgs e) { 
             if (!textBox1.Text.Contains("."))
               textBox1.Text += ".";
        }



        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            _firstNumber = 0;
            _isNewEntry = true;
            _operator = null;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            _isNewEntry = true;
        }

        private void button18_Click(object sender, EventArgs e)
        => Operator_click("+");

        

        private void button16_Click(object sender, EventArgs e)
                => Operator_click("*");




        private void button14_Click(object sender, EventArgs e)
                => Operator_click("/");




        private void button15_Click(object sender, EventArgs e)
        {
        
            if (string.IsNullOrEmpty(_operator)) return;

            decimal secondNumber = decimal.Parse(textBox1.Text);
            decimal result;

            switch (_operator)
            {
                case "+": result = _firstNumber + secondNumber; break;
                case "-": result = _firstNumber - secondNumber; break;
                case "*": result = _firstNumber * secondNumber; break;
                case "/":
                    if (secondNumber == 0m)
                    {
                        textBox1.Text = "infinity";
                        _isNewEntry = true; _operator = null; return;
                    }
                    result = _firstNumber / secondNumber;
                    break;
                case "%": result = _firstNumber % secondNumber; break;
                default: return;
            }

            textBox1.Text = result.ToString();
            _firstNumber = result;

            _operator = null;
            _isNewEntry = true;
        }
        

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
