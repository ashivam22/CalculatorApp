using System.Net.Http.Headers;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            Calculator calc = new Calculator("0", "0", "+");
            calc.setLeft(txtLeft.Text);
            calc.setRight(txtRight.Text);
            calc.setOperator(cmbOperator.Text);
            calc.calculate();

            lblResult.Text = "Result: " + calc.getResult();
        }

        private void btnEvalExpr_Click(object sender, EventArgs e)
        {
            ExpressionCalculator exprCalc = new ExpressionCalculator();
            string input = txtExpression.Text;
            string result = exprCalc.calculate(input);
            lblExprResult.Text = "Expression Result: " + result;
        }
    }
}
