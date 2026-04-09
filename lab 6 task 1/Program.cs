internal class Program
{
    private static void Main()
    {
        Console.WriteLine("Создание класса ColorRGB");
        Console.WriteLine("------------------------------");
        byte red = InputValidation.GetByteInputWithValidation("Введите значение поля red: ");
        byte green = InputValidation.GetByteInputWithValidation("Введите значение поля green: ");
        byte blue = InputValidation.GetByteInputWithValidation("Введите значение поля blue: ");
        ColorRGB color1 = new ColorRGB(red, green, blue);
        ColorRGB color2 = new ColorRGB(color1); // конструктор копирования
        Console.WriteLine("Объект ColorRGB:\n" + color2.ToString());
        Console.WriteLine("Минимальное значение поля: " + color2.GetMinChannel());
        Console.WriteLine("------------------------------");

        Console.WriteLine("\n\nСоздание класса ColorRGBA(дочерний класс ColorRGB): ");
        Console.WriteLine("------------------------------");
        red = InputValidation.GetByteInputWithValidation("Введите значение поля red: ");
        green = InputValidation.GetByteInputWithValidation("Введите значение поля green: ");
        blue = InputValidation.GetByteInputWithValidation("Введите значение поля blue: ");
        byte alpha = InputValidation.GetByteInputWithValidation("Введите значение поля alpha: ");
        ColorRGBA color3 = new ColorRGBA(red, green, blue, alpha);
        Console.WriteLine("Объект ColorRGBA:\n" + color3.ToString());
        Console.WriteLine("\nПоле до увеличения канала alpha = " + color3.Alpha);
        float percent = InputValidation.GetPercentInputWithValidation("Введите процент: ");
        color3.ScaleBrightness(percent);
        Console.WriteLine("Поле после увеличения канала alpha = " + color3.Alpha);
        Console.WriteLine("\nПоле до уменьшения канала alpha = " + color3.Alpha);
        color3.ShrinkBrightness(percent);
        Console.WriteLine("Поле после уменьшения канала alpha = " + color3.Alpha);
        Console.WriteLine("------------------------------");
    }
}