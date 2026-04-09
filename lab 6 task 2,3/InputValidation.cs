using System;
using System.Collections.Generic;
using System.Text;

internal class InputValidation
{
    public static double GetLengthInputWithValidation(string request)
    {
        double result = 0;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write(request);
            string input = Console.ReadLine()!;
            
            isValid = double.TryParse(input, out result);
            if (isValid && result > 0)
            {
                return result;
            }
            else
            {
                Console.WriteLine("Неверный ввод. Повторите попытку");
                isValid = false;
            }
        }
        return result;
    }
}

