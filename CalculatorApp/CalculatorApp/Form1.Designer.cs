namespace CalculatorApp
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
            txtLeft = new TextBox();
            cmbOperator = new ComboBox();
            txtRight = new TextBox();
            btnCalculate = new Button();
            lblResult = new Label();
            txtExpression = new TextBox();
            btnEvalExpr = new Button();
            lblExprResult = new Label();
            SuspendLayout();
            // 
            // txtLeft
            // 
            txtLeft.Location = new Point(144, 127);
            txtLeft.Name = "txtLeft";
            txtLeft.Size = new Size(125, 27);
            txtLeft.TabIndex = 1;
            // 
            // cmbOperator
            // 
            cmbOperator.FormattingEnabled = true;
            cmbOperator.Location = new Point(343, 132);
            cmbOperator.Name = "cmbOperator";
            cmbOperator.Size = new Size(151, 28);
            cmbOperator.TabIndex = 2;
            // 
            // txtRight
            // 
            txtRight.Location = new Point(561, 148);
            txtRight.Name = "txtRight";
            txtRight.Size = new Size(125, 27);
            txtRight.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(820, 166);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(1055, 166);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(50, 20);
            lblResult.TabIndex = 5;
            lblResult.Text = "label1";
            // 
            // txtExpression
            // 
            txtExpression.Location = new Point(189, 248);
            txtExpression.Name = "txtExpression";
            txtExpression.Size = new Size(125, 27);
            txtExpression.TabIndex = 6;
            // 
            // btnEvalExpr
            // 
            btnEvalExpr.Location = new Point(400, 254);
            btnEvalExpr.Name = "btnEvalExpr";
            btnEvalExpr.Size = new Size(94, 29);
            btnEvalExpr.TabIndex = 7;
            btnEvalExpr.Text = "Evaluate Expression";
            btnEvalExpr.UseVisualStyleBackColor = true;
            btnEvalExpr.Click += btnEvalExpr_Click;
            // 
            // lblExprResult
            // 
            lblExprResult.AutoSize = true;
            lblExprResult.Location = new Point(588, 259);
            lblExprResult.Name = "lblExprResult";
            lblExprResult.Size = new Size(123, 20);
            lblExprResult.TabIndex = 8;
            lblExprResult.Text = "Expression Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1346, 704);
            Controls.Add(lblExprResult);
            Controls.Add(btnEvalExpr);
            Controls.Add(txtExpression);
            Controls.Add(lblResult);
            Controls.Add(btnCalculate);
            Controls.Add(txtRight);
            Controls.Add(cmbOperator);
            Controls.Add(txtLeft);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLeft;
        private ComboBox cmbOperator;
        private TextBox txtRight;
        private Button btnCalculate;
        private Label lblResult;
        private TextBox txtExpression;
        private Button btnEvalExpr;
        private Label lblExprResult;
    }
}
