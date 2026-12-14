namespace Calculator
{
    partial class mainScreen
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button20 = new Button();
            button19 = new Button();
            label1 = new Label();
            label2 = new Label();
            b = new TextBox();
            result = new TextBox();
            label3 = new Label();
            a = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(42, 138);
            button1.Name = "button1";
            button1.Size = new Size(94, 62);
            button1.TabIndex = 1;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += oneClicked;
            // 
            // button2
            // 
            button2.Location = new Point(163, 138);
            button2.Name = "button2";
            button2.Size = new Size(94, 62);
            button2.TabIndex = 2;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += twoClicked;
            // 
            // button3
            // 
            button3.Location = new Point(281, 138);
            button3.Name = "button3";
            button3.Size = new Size(94, 62);
            button3.TabIndex = 3;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += threeClicked;
            // 
            // button4
            // 
            button4.Location = new Point(42, 219);
            button4.Name = "button4";
            button4.Size = new Size(94, 62);
            button4.TabIndex = 4;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += fourClicked;
            // 
            // button5
            // 
            button5.Location = new Point(163, 219);
            button5.Name = "button5";
            button5.Size = new Size(94, 62);
            button5.TabIndex = 5;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += fiveClicked;
            // 
            // button6
            // 
            button6.Location = new Point(281, 219);
            button6.Name = "button6";
            button6.Size = new Size(94, 62);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += sixClicked;
            // 
            // button7
            // 
            button7.Location = new Point(42, 300);
            button7.Name = "button7";
            button7.Size = new Size(94, 62);
            button7.TabIndex = 7;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += sevenClicked;
            // 
            // button8
            // 
            button8.Location = new Point(163, 300);
            button8.Name = "button8";
            button8.Size = new Size(94, 62);
            button8.TabIndex = 8;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += eightClicked;
            // 
            // button9
            // 
            button9.Location = new Point(281, 300);
            button9.Name = "button9";
            button9.Size = new Size(94, 62);
            button9.TabIndex = 9;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += nineClicked;
            // 
            // button10
            // 
            button10.Location = new Point(163, 376);
            button10.Name = "button10";
            button10.Size = new Size(94, 62);
            button10.TabIndex = 10;
            button10.Text = "0";
            button10.UseVisualStyleBackColor = true;
            button10.Click += zeroClicked;
            // 
            // button11
            // 
            button11.Location = new Point(452, 219);
            button11.Name = "button11";
            button11.Size = new Size(94, 62);
            button11.TabIndex = 11;
            button11.Text = "Add";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.Location = new Point(572, 219);
            button12.Name = "button12";
            button12.Size = new Size(94, 62);
            button12.TabIndex = 12;
            button12.Text = "Subtract";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Location = new Point(694, 219);
            button13.Name = "button13";
            button13.Size = new Size(94, 62);
            button13.TabIndex = 13;
            button13.Text = "Divide";
            button13.UseVisualStyleBackColor = true;
            button13.Click += button13_Click;
            // 
            // button14
            // 
            button14.Location = new Point(452, 300);
            button14.Name = "button14";
            button14.Size = new Size(94, 62);
            button14.TabIndex = 14;
            button14.Text = "Multiply";
            button14.UseVisualStyleBackColor = true;
            button14.Click += button14_Click;
            // 
            // button15
            // 
            button15.Location = new Point(572, 300);
            button15.Name = "button15";
            button15.Size = new Size(94, 62);
            button15.TabIndex = 15;
            button15.Text = "Remainder";
            button15.UseVisualStyleBackColor = true;
            button15.Click += button15_Click;
            // 
            // button16
            // 
            button16.Location = new Point(694, 300);
            button16.Name = "button16";
            button16.Size = new Size(94, 62);
            button16.TabIndex = 16;
            button16.Text = "<x";
            button16.UseVisualStyleBackColor = true;
            button16.Click += button16_Click;
            // 
            // button17
            // 
            button17.Location = new Point(506, 376);
            button17.Name = "button17";
            button17.Size = new Size(94, 62);
            button17.TabIndex = 17;
            button17.Text = "AC";
            button17.UseVisualStyleBackColor = true;
            button17.Click += button17_Click;
            // 
            // button20
            // 
            button20.Location = new Point(632, 376);
            button20.Name = "button20";
            button20.Size = new Size(94, 62);
            button20.TabIndex = 20;
            button20.Text = "Exit";
            button20.UseVisualStyleBackColor = true;
            button20.Click += button20_Click;
            // 
            // button19
            // 
            button19.Location = new Point(12, 12);
            button19.Name = "button19";
            button19.Size = new Size(124, 33);
            button19.TabIndex = 21;
            button19.Text = "Light Mode";
            button19.UseVisualStyleBackColor = true;
            button19.Click += themeSwitch;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            label1.Location = new Point(426, 37);
            label1.Name = "label1";
            label1.Size = new Size(41, 21);
            label1.TabIndex = 23;
            label1.Text = "a: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            label2.Location = new Point(426, 98);
            label2.Name = "label2";
            label2.Size = new Size(41, 21);
            label2.TabIndex = 24;
            label2.Text = "b: ";
            // 
            // b
            // 
            b.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            b.Location = new Point(559, 98);
            b.Name = "b";
            b.Size = new Size(107, 28);
            b.TabIndex = 25;
            // 
            // result
            // 
            result.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            result.Location = new Point(559, 156);
            result.Name = "result";
            result.Size = new Size(107, 28);
            result.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            label3.Location = new Point(426, 156);
            label3.Name = "label3";
            label3.Size = new Size(108, 21);
            label3.TabIndex = 27;
            label3.Text = "result: ";
            // 
            // a
            // 
            a.Font = new Font("BankGothic Md BT", 12F, FontStyle.Bold);
            a.Location = new Point(559, 37);
            a.Name = "a";
            a.Size = new Size(107, 28);
            a.TabIndex = 28;
            // 
            // mainScreen
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(800, 450);
            Controls.Add(a);
            Controls.Add(label3);
            Controls.Add(result);
            Controls.Add(b);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button19);
            Controls.Add(button20);
            Controls.Add(button17);
            Controls.Add(button16);
            Controls.Add(button15);
            Controls.Add(button14);
            Controls.Add(button13);
            Controls.Add(button12);
            Controls.Add(button11);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "mainScreen";
            Text = "BASIC CALCULATOR";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button20;
        private Button button19;
        private Label label1;
        private Label label2;
        private TextBox b;
        private TextBox result;
        private Label label3;
        private TextBox a;
    }
}
