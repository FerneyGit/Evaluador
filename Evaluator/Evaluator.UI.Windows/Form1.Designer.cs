namespace Evaluator.UI.Windows
{
    partial class Form1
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
            txtDisplay = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnDot = new Button();
            btn0 = new Button();
            btnDivide = new Button();
            btnC = new Button();
            btnAC = new Button();
            btnMultiply = new Button();
            btnOpenParenthesis = new Button();
            btnMinus = new Button();
            btnPlus = new Button();
            btnPow = new Button();
            btnCloseParenthesis = new Button();
            btnResult = new Button();
            SuspendLayout();
            // 
            // txtDisplay
            // 
            txtDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDisplay.BackColor = Color.DarkSlateBlue;
            txtDisplay.BorderStyle = BorderStyle.None;
            txtDisplay.Font = new Font("Century Gothic", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDisplay.ForeColor = Color.White;
            txtDisplay.Location = new Point(12, 23);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(953, 74);
            txtDisplay.TabIndex = 0;
            // 
            // btn7
            // 
            btn7.BackColor = Color.SlateBlue;
            btn7.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn7.ForeColor = SystemColors.ButtonHighlight;
            btn7.Location = new Point(12, 174);
            btn7.Name = "btn7";
            btn7.Size = new Size(86, 58);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += btn7_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.SlateBlue;
            btn8.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn8.ForeColor = SystemColors.ButtonHighlight;
            btn8.Location = new Point(104, 174);
            btn8.Name = "btn8";
            btn8.Size = new Size(86, 58);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += btn8_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.SlateBlue;
            btn9.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn9.ForeColor = SystemColors.ButtonHighlight;
            btn9.Location = new Point(196, 174);
            btn9.Name = "btn9";
            btn9.Size = new Size(86, 58);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += btn9_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.SlateBlue;
            btn6.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn6.ForeColor = SystemColors.ButtonHighlight;
            btn6.Location = new Point(196, 238);
            btn6.Name = "btn6";
            btn6.Size = new Size(86, 58);
            btn6.TabIndex = 6;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btn6_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.SlateBlue;
            btn5.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn5.ForeColor = SystemColors.ButtonHighlight;
            btn5.Location = new Point(104, 238);
            btn5.Name = "btn5";
            btn5.Size = new Size(86, 58);
            btn5.TabIndex = 5;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += btn5_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.SlateBlue;
            btn4.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn4.ForeColor = SystemColors.ButtonHighlight;
            btn4.Location = new Point(12, 238);
            btn4.Name = "btn4";
            btn4.Size = new Size(86, 58);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += btn4_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.SlateBlue;
            btn3.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn3.ForeColor = SystemColors.ButtonHighlight;
            btn3.Location = new Point(196, 302);
            btn3.Name = "btn3";
            btn3.Size = new Size(86, 58);
            btn3.TabIndex = 9;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += btn3_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.SlateBlue;
            btn2.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn2.ForeColor = SystemColors.ButtonHighlight;
            btn2.Location = new Point(104, 302);
            btn2.Name = "btn2";
            btn2.Size = new Size(86, 58);
            btn2.TabIndex = 8;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += btn2_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.SlateBlue;
            btn1.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.ForeColor = SystemColors.ButtonHighlight;
            btn1.Location = new Point(12, 302);
            btn1.Name = "btn1";
            btn1.Size = new Size(86, 58);
            btn1.TabIndex = 7;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btn1_Click;
            // 
            // btnDot
            // 
            btnDot.BackColor = Color.DarkSlateBlue;
            btnDot.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDot.ForeColor = SystemColors.ButtonHighlight;
            btnDot.Location = new Point(104, 366);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(86, 58);
            btnDot.TabIndex = 11;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += btnDot_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.SlateBlue;
            btn0.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn0.ForeColor = SystemColors.ButtonHighlight;
            btn0.Location = new Point(12, 366);
            btn0.Name = "btn0";
            btn0.Size = new Size(86, 58);
            btn0.TabIndex = 10;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += btn0_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = Color.DarkSlateBlue;
            btnDivide.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDivide.ForeColor = SystemColors.ButtonHighlight;
            btnDivide.Location = new Point(196, 110);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(86, 58);
            btnDivide.TabIndex = 14;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += btnDivide_Click;
            // 
            // btnC
            // 
            btnC.BackColor = Color.DarkSlateBlue;
            btnC.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnC.ForeColor = SystemColors.ButtonHighlight;
            btnC.Location = new Point(104, 110);
            btnC.Name = "btnC";
            btnC.Size = new Size(86, 58);
            btnC.TabIndex = 13;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += btnC_Click;
            // 
            // btnAC
            // 
            btnAC.BackColor = Color.DarkSlateBlue;
            btnAC.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAC.ForeColor = SystemColors.ButtonHighlight;
            btnAC.Location = new Point(12, 110);
            btnAC.Name = "btnAC";
            btnAC.Size = new Size(86, 58);
            btnAC.TabIndex = 12;
            btnAC.Text = "AC";
            btnAC.UseVisualStyleBackColor = false;
            btnAC.Click += btnAC_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = Color.DarkSlateBlue;
            btnMultiply.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMultiply.ForeColor = SystemColors.ButtonHighlight;
            btnMultiply.Location = new Point(288, 110);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(86, 58);
            btnMultiply.TabIndex = 18;
            btnMultiply.Text = "x";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += btnMultiply_Click;
            // 
            // btnOpenParenthesis
            // 
            btnOpenParenthesis.BackColor = Color.DarkSlateBlue;
            btnOpenParenthesis.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpenParenthesis.ForeColor = SystemColors.ButtonHighlight;
            btnOpenParenthesis.Location = new Point(288, 302);
            btnOpenParenthesis.Name = "btnOpenParenthesis";
            btnOpenParenthesis.Size = new Size(86, 58);
            btnOpenParenthesis.TabIndex = 17;
            btnOpenParenthesis.Text = "(";
            btnOpenParenthesis.UseVisualStyleBackColor = false;
            btnOpenParenthesis.Click += btnOpenParenthesis_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = Color.DarkSlateBlue;
            btnMinus.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMinus.ForeColor = SystemColors.ButtonHighlight;
            btnMinus.Location = new Point(288, 238);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(86, 58);
            btnMinus.TabIndex = 16;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += btnMinus_Click;
            // 
            // btnPlus
            // 
            btnPlus.BackColor = Color.DarkSlateBlue;
            btnPlus.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlus.ForeColor = SystemColors.ButtonHighlight;
            btnPlus.Location = new Point(288, 174);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(86, 58);
            btnPlus.TabIndex = 15;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = false;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnPow
            // 
            btnPow.BackColor = Color.DarkSlateBlue;
            btnPow.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPow.ForeColor = SystemColors.ButtonHighlight;
            btnPow.Location = new Point(196, 366);
            btnPow.Name = "btnPow";
            btnPow.Size = new Size(86, 58);
            btnPow.TabIndex = 19;
            btnPow.Text = "^";
            btnPow.UseVisualStyleBackColor = false;
            btnPow.Click += btnPow_Click;
            // 
            // btnCloseParenthesis
            // 
            btnCloseParenthesis.BackColor = Color.DarkSlateBlue;
            btnCloseParenthesis.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCloseParenthesis.ForeColor = SystemColors.ButtonHighlight;
            btnCloseParenthesis.Location = new Point(288, 366);
            btnCloseParenthesis.Name = "btnCloseParenthesis";
            btnCloseParenthesis.Size = new Size(86, 58);
            btnCloseParenthesis.TabIndex = 20;
            btnCloseParenthesis.Text = ")";
            btnCloseParenthesis.UseVisualStyleBackColor = false;
            btnCloseParenthesis.Click += btnCloseParenthesis_Click;
            // 
            // btnResult
            // 
            btnResult.BackColor = Color.DarkSlateBlue;
            btnResult.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResult.ForeColor = SystemColors.ButtonHighlight;
            btnResult.Location = new Point(12, 430);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(362, 58);
            btnResult.TabIndex = 21;
            btnResult.Text = "=";
            btnResult.UseVisualStyleBackColor = false;
            btnResult.Click += btnResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(977, 501);
            Controls.Add(btnResult);
            Controls.Add(btnCloseParenthesis);
            Controls.Add(btnPow);
            Controls.Add(btnMultiply);
            Controls.Add(btnOpenParenthesis);
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(btnDivide);
            Controls.Add(btnC);
            Controls.Add(btnAC);
            Controls.Add(btnDot);
            Controls.Add(btn0);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtDisplay);
            Name = "Form1";
            Text = "Functions Evaluator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDisplay;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnDot;
        private Button btn0;
        private Button btnDivide;
        private Button btnC;
        private Button btnAC;
        private Button btnMultiply;
        private Button btnOpenParenthesis;
        private Button btnMinus;
        private Button btnPlus;
        private Button btnPow;
        private Button btnCloseParenthesis;
        private Button btnResult;
    }
}
