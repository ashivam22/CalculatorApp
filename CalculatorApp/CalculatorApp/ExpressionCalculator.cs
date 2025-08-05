using System;
using System.Collections.Generic;
using System.Globalization;

public class ExpressionCalculator
{
    private List<string> history = new List<string>();

    public string calculate(string expression)
    {
        try
        {
            List<string> tokens = Tokenize(expression);
            List<string> rpn = ConvertToRPN(tokens);
            double result = EvaluateRPN(rpn);

            string resultStr = result.ToString(CultureInfo.InvariantCulture);
            history.Insert(0, resultStr);
            if (history.Count > 10)
                history.RemoveAt(10);

            return resultStr;
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public string getPreviousResult(int index)
    {
        if (index < 1 || index > 10 || index > history.Count)
            return "Error: Invalid index";
        return history[index - 1];
    }

    private List<string> Tokenize(string expr)
    {
        var tokens = new List<string>();
        int i = 0;
        while (i < expr.Length)
        {
            if (char.IsWhiteSpace(expr[i]))
            {
                i++;
                continue;
            }

            if ("+-*/".Contains(expr[i]))
            {
                tokens.Add(expr[i].ToString());
                i++;
            }
            else
            {
                string number = "";
                while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.'))
                {
                    number += expr[i];
                    i++;
                }
                if (string.IsNullOrEmpty(number))
                    throw new Exception("Invalid number");
                tokens.Add(number);
            }
        }
        return tokens;
    }

    private int GetPrecedence(string op)
    {
        return (op == "+" || op == "-") ? 1 : 2;
    }

    private List<string> ConvertToRPN(List<string> tokens)
    {
        var output = new List<string>();
        var ops = new Stack<string>();

        foreach (var token in tokens)
        {
            if (double.TryParse(token, out _))
            {
                output.Add(token);
            }
            else if ("+-*/".Contains(token))
            {
                while (ops.Count > 0 && GetPrecedence(ops.Peek()) >= GetPrecedence(token))
                {
                    output.Add(ops.Pop());
                }
                ops.Push(token);
            }
            else
            {
                throw new Exception("Invalid token: " + token);
            }
        }

        while (ops.Count > 0)
        {
            output.Add(ops.Pop());
        }

        return output;
    }

    private double EvaluateRPN(List<string> rpn)
    {
        var stack = new Stack<double>();
        foreach (var token in rpn)
        {
            if (double.TryParse(token, out double num))
            {
                stack.Push(num);
            }
            else
            {
                double b = stack.Pop();
                double a = stack.Pop();

                double result = token switch
                {
                    "+" => a + b,
                    "-" => a - b,
                    "*" => a * b,
                    "/" => b == 0 ? throw new DivideByZeroException() : a / b,
                    _ => throw new Exception("Unsupported operator: " + token)
                };

                stack.Push(result);
            }
        }
        return stack.Pop();
    }
}
