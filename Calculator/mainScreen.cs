namespace Calculator
{
    public partial class mainScreen : Form
    {
        private TextBox selectedBox = null;
        public mainScreen()
        {
            InitializeComponent();

            a.Enter += textBox_Selector;
            b.Enter += textBox_Selector;
            a.ReadOnly = true;
            b.ReadOnly = true;
            result.ReadOnly = true;
        }

        private void textBox_Selector(object sender, EventArgs e)
        {
            selectedBox = sender as TextBox;
        }

        private void oneClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "1";
            }
            else
            {
                a.Text += "1";
            }
        }

        private void twoClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "2";
            }
            else
            {
                a.Text += "2";
            }
        }

        private void threeClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "3";
            }
            else
            {
                a.Text += "3";
            }
        }

        private void fourClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "4";
            }
            else
            {
                a.Text += "4";
            }
        }

        private void fiveClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "5";
            }
            else
            {
                a.Text += "5";
            }
        }

        private void sixClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "6";
            }
            else
            {
                a.Text += "6";
            }
        }

        private void sevenClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "1";
            }
            else
            {
                a.Text += "7";
            }
        }

        private void eightClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "8";
            }
            else
            {
                a.Text += "8";
            }
        }

        private void nineClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "9";
            }
            else
            {
                a.Text += "9";
            }
        }

        private void zeroClicked(object sender, EventArgs e)
        {
            if (selectedBox != null)
            {
                selectedBox.Text += "0";
            }
            else
            {
                a.Text += "0";
            }
        }

        private void themeSwitch(object sender, EventArgs e)
        {
            if (this.BackColor == Color.White)
            {
                this.BackColor = Color.Black;
                label1.ForeColor = Color.White;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                button1.BackColor = Color.Black;
                button2.BackColor = Color.Black;
                button3.BackColor = Color.Black;
                button4.BackColor = Color.Black;
                button5.BackColor = Color.Black;
                button6.BackColor = Color.Black;
                button7.BackColor = Color.Black;
                button8.BackColor = Color.Black;
                button9.BackColor = Color.Black;
                button10.BackColor = Color.Black;
                button1.ForeColor = Color.White;
                button2.ForeColor = Color.White;
                button3.ForeColor = Color.White;
                button4.ForeColor = Color.White;
                button5.ForeColor = Color.White;
                button6.ForeColor = Color.White;
                button7.ForeColor = Color.White;
                button8.ForeColor = Color.White;
                button9.ForeColor = Color.White;
                button10.ForeColor = Color.White;
                button11.BackColor = Color.Black;
                button12.BackColor = Color.Black;
                button13.BackColor = Color.Black;
                button14.BackColor = Color.Black;
                button15.BackColor = Color.Black;
                button16.BackColor = Color.Black;
                button17.BackColor = Color.Black;
                button19.BackColor = Color.Black;
                button20.BackColor = Color.Black;
                button11.ForeColor = Color.White;
                button12.ForeColor = Color.White;
                button13.ForeColor = Color.White;
                button14.ForeColor = Color.White;
                button15.ForeColor = Color.White;
                button16.ForeColor = Color.White;
                button17.ForeColor = Color.White;
                button19.ForeColor = Color.White;
                button20.ForeColor = Color.White;
                a.BackColor = Color.Black;
                a.ForeColor = Color.White;
                b.BackColor = Color.Black;
                b.ForeColor = Color.White;
                result.BackColor = Color.Black;
                result.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.White;
                label1.ForeColor = Color.Black;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                button1.BackColor = Color.White;
                button2.BackColor = Color.White;
                button3.BackColor = Color.White;
                button4.BackColor = Color.White;
                button5.BackColor = Color.White;
                button6.BackColor = Color.White;
                button7.BackColor = Color.White;
                button8.BackColor = Color.White;
                button9.BackColor = Color.White;
                button10.BackColor = Color.White;
                button1.ForeColor = Color.Black;
                button2.ForeColor = Color.Black;
                button3.ForeColor = Color.Black;
                button4.ForeColor = Color.Black;
                button5.ForeColor = Color.Black;
                button6.ForeColor = Color.Black;
                button7.ForeColor = Color.Black;
                button8.ForeColor = Color.Black;
                button9.ForeColor = Color.Black;
                button10.ForeColor = Color.Black;
                button11.BackColor = Color.White;
                button12.BackColor = Color.White;
                button13.BackColor = Color.White;
                button14.BackColor = Color.White;
                button15.BackColor = Color.White;
                button16.BackColor = Color.White;
                button17.BackColor = Color.White;
                button19.BackColor = Color.White;
                button20.BackColor = Color.White;
                button11.ForeColor = Color.Black;
                button12.ForeColor = Color.Black;
                button13.ForeColor = Color.Black;
                button14.ForeColor = Color.Black;
                button15.ForeColor = Color.Black;
                button16.ForeColor = Color.Black;
                button17.ForeColor = Color.Black;
                button19.ForeColor = Color.Black;
                button20.ForeColor = Color.Black;
                a.BackColor = Color.White;
                a.ForeColor = Color.Black;
                b.BackColor = Color.White;
                b.ForeColor = Color.Black;
                result.BackColor = Color.White;
                result.ForeColor = Color.Black;

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            int.TryParse(a.Text, out int numA);
            int.TryParse(b.Text, out int numB);

            result.Text = (numA + numB).ToString();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            int.TryParse(a.Text, out int numA);
            int.TryParse(b.Text, out int numB);

            result.Text = (numA - numB).ToString();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            int.TryParse(a.Text, out int numA);
            int.TryParse(b.Text, out int numB);

            result.Text = (numA / numB).ToString();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            int.TryParse(a.Text, out int numA);
            int.TryParse(b.Text, out int numB);

            result.Text = (numA * numB).ToString();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            int.TryParse(a.Text, out int numA);
            int.TryParse(b.Text, out int numB);

            result.Text = (numA % numB).ToString();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            TextBox target = selectedBox ?? a;

            if (target.Text.Length > 0)
            {
                target.Text = target.Text.Substring(0, target.Text.Length - 1);
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            a.Text = "";
            b.Text = "";
            result.Text = "";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
