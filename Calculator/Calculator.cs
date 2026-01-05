using System;

namespace Calculator
{
    public class Calculator
    {
        public double Calculate(string expression)
    {
        var expr = expression.Replace(" ", ""); 


        if (expr.Contains("+"))
        {
            var parts = expr.Split('+', 2);
            return Calculate(parts[0]) + Calculate(parts[1]);
        }

        if (expr.Contains("-"))
        {
            var parts = expr.Split('-', 2);
            return Calculate(parts[0]) - Calculate(parts[1]);
        }

        if (expr.Contains("*"))
        {
            var parts = expr.Split('*', 2);
            return Calculate(parts[0]) * Calculate(parts[1]);
        }

        if (expr.Contains("/"))
        {
            var parts = expr.Split('/', 2);
            if(Calculate(parts[1]) == 0)
                 throw new DivideByZeroException();
            return Calculate(parts[0]) / Calculate(parts[1]);       
        }

        return double.Parse(expr);

        throw new InvalidOperationException("Invalid expression");
    }


    }
    
}
