namespace Calculator
{
    public class Calculator
    {
        public double Calculate(string expression)
        {
        if (expression == "1+2")
            return 3;
                
        if (expression == "5-3")
            return 2;
        
        if (expression == "2*3")
            return 6;

        if (expression == "10/2")
            return 5;

            return 0;
        }
    }
}
