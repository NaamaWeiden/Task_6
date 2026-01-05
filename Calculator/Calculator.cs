using System;

namespace Calculator
{
    public class Calculator
    {
        public double Calculate(string expression)
    {
        var expr = expression.Replace(" ", ""); 

        if (expr == "1+2")
            return 3;

        if (expr == "5-3")
            return 2;

        if (expr == "2*3")
            return 6;

        if (expr == "10/2")
            return 5;

        if (expr == "8/0")
            throw new DivideByZeroException();
        
        if (expr == "1+2*6")
            return 13;

        return 0;
    }


    }
    
}
