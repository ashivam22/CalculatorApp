using System;
using System.Collections.Generic;

public class Calculator
{
    private string left;
    private string right;
    private string operatorSymbol;
    private string currentResult;
    private List<string> history;

    public Calculator(string left, string right, string operatorSymbol)
    {
        history = new List<string>();
        setLeft(left);
        setRight(right);
        setOperator(operatorSymbol);
    }

    public void setLeft(string value)
    {
        left = value;
    }

    public void setRight(string value)
    {
        right = value;
    }

    public void setOperator(string value)
    {
        operatorSymbol = value;
    }

    public void calculate()
    {
        double lVal, rVal;

        // Validate left and right numbers
        if (!double.TryParse(left, out lVal))
        {
            currentResult = "Error: Invalid left operand.";
            return;
        }

        if (!double.TryParse(right, out rVal))
        {
            currentResult = "Error: Invalid right operand.";
            return;
        }

        // Validate operator
        if (string.IsNullOrEmpty(operatorSymbol) ||
        (operatorSymbol != "+" && operatorSymbol != "-" && operatorSymbol != "*" && operatorSymbol != "/"))
        {
            currentResult = "Error: Invalid operator.";
            return;
        }

        try
        {
            double result;
            switch (operatorSymbol)
            {
                case "+":
                    result = checked(lVal + rVal);
                    break;
                case "-":
                    result = checked(lVal - rVal);
                    break;
                case "*":
                    result = checked(lVal * rVal);
                    break;
                case "/":
                    if (rVal == 0)
                    {
                        currentResult = "Error: Division by zero.";
                        return;
                    }
                    result = checked(lVal / rVal);
                    break;
                default:
                    currentResult = "Error: Unknown operator.";
                    return;
            }

            currentResult = result.ToString();
            history.Insert(0, currentResult); // insert at the beginning
            if (history.Count > 10)
                history.RemoveAt(10); // keep only last 10
        }
        catch (OverflowException)
        {
            currentResult = "Error: Arithmetic overflow.";
        }
    }

    public string getResult()
    {
        return currentResult;
    }

    public string getPreviousResult(int index)
    {
        if (index < 1 || index > 10 || index > history.Count - 1)
        {
            return "Error: Invalid history index.";
        }
        return history[index];
    }
}
