using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

internal class InputValidation
{
    public static byte GetByteInputWithValidation(string request)
    {
        byte result = 0;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write(request);
            string input = Console.ReadLine()!;

            isValid = byte.TryParse(input, out result);
            if (isValid)
            {
                return result;
            }
            else
            {
                Console.WriteLine("Неверный ввод. Повторите попытку");
            }
        }
        return result;
    }
    public static float GetPercentInputWithValidation(string request)
    {
        float result = 0;
        bool isValid = false;
        while (!isValid)
        {
            Console.Write(request);
            string input = Console.ReadLine()!;

            isValid = float.TryParse(input, out result);
            if (isValid && result >= 0)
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

