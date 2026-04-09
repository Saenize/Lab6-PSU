internal class Program
{
    private static void Main()
    {
        double katet1 = InputValidation.GetLengthInputWithValidation("Введите длину первого катета: ");
        double katet2 = InputValidation.GetLengthInputWithValidation("Введите длину второго катета: ");

        RightTriangle triangle1 = new RightTriangle(katet1, katet2);
        Console.WriteLine("\nОбьект(конструтор с параметрами): " + triangle1);

        RightTriangle triangle2 = new RightTriangle();
        Console.WriteLine("Обьект(конструтор без параметров): " + triangle2);

        RightTriangle triangle3 = new RightTriangle(triangle2);
        Console.WriteLine("Обьект(конструтор копирования): " + triangle2);

        Console.WriteLine("\nПлощадь первого треугольника: " + triangle1.GetArea());

        Console.WriteLine("\nКатеты второго треугольника до увеличения: " + triangle2.A + " и " + triangle2.B);
        triangle2++;
        Console.WriteLine("Катеты второго треугольника после увеличения: " + triangle2.A + " и " + triangle2.B);

        Console.WriteLine("\nКатеты третьего треугольника до уменьшения: " + triangle3.A + " и " + triangle3.B);
        triangle3--;
        Console.WriteLine("Катеты третьего треугольника после уменьшения: " + triangle3.A + " и " + triangle3.B);

        Console.WriteLine();
        if(triangle2 >= triangle3)
        {
            Console.WriteLine("Второй треугольник больше или равен третьему");
        }
        else
        {
            Console.WriteLine("Третий треугольник больше или равен второму");
        }

        if (triangle1 <= triangle3)
        {
            Console.WriteLine("Первый треугольник больше или равен третьему");
        }
        else
        {
            Console.WriteLine("Третий треугольник больше или равен первому");
        }

        Console.WriteLine();
        if (triangle1)
        {
            Console.WriteLine("Первый тругольник существует");
        }
        else
        {
            Console.WriteLine("Первого треугольника не существует");
        }

        double fromTriangleToDouble = (double)triangle1;
        Console.WriteLine("\nЯвное приведение в double первого треугольника: " + fromTriangleToDouble);
    }
}