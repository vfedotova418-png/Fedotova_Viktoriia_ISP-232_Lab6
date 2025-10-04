//Шаг 1
//try {
//    int x = Convert.ToInt32(Console.ReadLine());
//    int y = x / 0;
//    Console.WriteLine($"Результат: {y}");
//} catch (DivideByZeroException ex) {
//    Console.WriteLine($"Ошибка: {ex.Message}");
//} catch (FormatException ex) {
//    Console.WriteLine($"Ошибка: {ex.Message}");
//} catch (Exception ex) {
//    Console.WriteLine($"Произошла ошибка: {ex.Message}");
//}
//Console.WriteLine("Конец программы");

//Шаг 2
//while (true) {
//    Console.Write("Введите первое число: ");
//    double number1 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Введите второе число: ");
//    double number2 = Convert.ToDouble(Console.ReadLine());
//    Console.Write("Введите операцию (+, -, *, /): ");
//    string? op = Console.ReadLine();
//    double result = 0;
//    try {
//        switch (op) {
//            case "+": result = number1 + number2; break;
//            case "-": result = number1 - number2; break;
//            case "*": result = number1 * number2; break;
//            case "/":
//                if (number2 == 0)
//                    throw new DivideByZeroException("Нельзя делить на ноль!");
//                result = number1 / number2; break;
//            default: Console.WriteLine("Неизвестная операция!"); return;
//        }
//        Console.WriteLine($"Результат: {result}");
//    } catch (FormatException) {
//        Console.WriteLine("Ошибка ввода! Введите кореектные числа.");
//    } catch (DivideByZeroException ex) {
//        Console.WriteLine($"Ошибка: {ex.Message}");
//    } catch (Exception ex) {
//        Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
//    } finally {
//        Console.WriteLine("Работа калькулятора завершена.");
//    }
//}

//Шаг 3
//int number = 12;
//Console.WriteLine(number.ToString());
//bool boolean = true;
//Console.WriteLine(boolean.ToString());
//DateTime now = DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());

//int age = int.Parse("27");
//DateTime birthday = DateTime.Parse("4 July 1980");
//Console.WriteLine($"I was born {age} years ago.");
//Console.WriteLine($"My birthday is {birthday}.");
//Console.WriteLine($"My birthday is {birthday:D}.");

//int count = int.Parse("abc");

//Шаг 4
//Console.Write("Какой максимальный балл по дисциплинам? ");
//string? input = Console.ReadLine();
//if (int.TryParse(input, out int count)) {
//    Console.WriteLine($"Это {count} баллов.");
//} else {
//    Console.WriteLine("Некорректный ввод.");
//}

//Шаг 5
//Console.WriteLine("Введите сумму: ");
//string? amount = Console.ReadLine();
//try {
//    decimal amountValue = decimal.Parse(amount);
//} catch (FormatException) when (amount.Contains("$")) {
//    Console.WriteLine("В суммах нельзя использовать знак доллара!");
//} catch (FormatException) {
//    Console.WriteLine("Суммы должны содержать только цифры!");
//}

//Шаг 6
//try {
//    checked {
//        int x = int.MaxValue - 1;
//        Console.WriteLine($"Initial value: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//        x++;
//        Console.WriteLine($"After incrementing: {x}");
//    }
//} catch (OverflowException) {
//    Console.WriteLine("The code overflowed but I caught the exception.");
//}

//Шаг 7
//static double Add(double a, double b) {
//    return a + b;
//}

//double a = 4.5;
//double b = 2.5;
//double answer = Add(a, b);
//Console.WriteLine($"{a} + {b} = {answer}");
//Console.WriteLine("Нажмите ENTER чтобы продолжить.");
//Console.ReadLine();


namespace Fedotova_Viktoriia_ISP_232_Lab6
{
    internal class Program
    {
        //Задание 1
        static double Add(double a, double b) { return a + b; }
        static double Subtract(double a, double b) { return a - b; }
        static double Multiply(double a, double b) { return a * b; }
        static double Divide(double a, double b) { return a / b; }
        static double Power(double a, double b) { return Math.Pow(a, b); }

        static void Main(string[] args)
        {
            //Задание 1
            Console.WriteLine("Задание 1");
            Console.WriteLine();
            while (true)
            {
                Console.Write("Введите 'exit' для выхода из программы: ");
                string? exit = Console.ReadLine();
                if (exit == "exit")
                {
                    break;
                }
                Console.Write("Введите первое число: ");
                double number1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double number2 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите операцию (+, -, *, /): ");
                string? op = Console.ReadLine();
                double result = 0;
                try
                {
                    switch (op)
                    {
                        case "+": result = Add(number1, number2); break;
                        case "-": result = Subtract(number1, number2); break;
                        case "*": result = Multiply(number1, number2); break;
                        case "/": result = Divide(number1, number2); break;
                        case "^": result = Power(number1, number2); break;
                        default: Console.WriteLine("Неизвестная операция!"); return;
                    }
                    Console.WriteLine($"Результат: {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Введите корекктные числа.");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Работа калькулятора завершена.");
                }
            }
            Console.WriteLine();

            //Задание 3
            Console.WriteLine("Задание 3");
            Console.WriteLine();
            while (true)
            {
                Console.Write("Введите делимое: ");
                int num1 = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите делитель: ");
                int num2 = Convert.ToInt32(Console.ReadLine());
                try
                {
                    Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
                    break;
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("На ноль делить нельзя. Попробуйте снова.");
                    continue;
                }
            }
            Console.WriteLine();

            //Задание 4
            Console.WriteLine("Задание 3");
            Console.WriteLine();
            while (true)
            {

                try
                {
                    Console.Write("Введите целое число: ");
                    int number = Convert.ToInt32(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine("Некорекктный ввод. Попробуйте снова.");
                    continue;
                }
                break;
            }
            Console.WriteLine();

            //Задание 5
            Console.WriteLine("Задание 5");
            Console.WriteLine();
            while (true)
            {
                Console.Write("Введите первое число: ");
                double number1 = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введите второе число: ");
                double number2 = Convert.ToDouble(Console.ReadLine()); //Пропущенная обработка формата; обработка формата была добавлена
                Console.Write("Введите операцию (+, -, *, /): ");
                string? op = Console.ReadLine();
                double result = 0;
                try
                {
                    switch (op)
                    {
                        case "+": result = number1 + number2; break; //Вместо присваивания number1 + number2 переменной result, выражение было присвоино переменной number1; значение было присвоено к переменной result
                        case "-": result = number1 - number2; break;
                        case "*": result = number1 * number2; break;
                        case "/": //Убрана проверка деления на ноль; добавлена проверка деления на ноль
                            if (number2 == 0)
                                throw new DivideByZeroException("Нельзя делить на ноль!");
                            result = number1 / number2; break;
                        default: Console.WriteLine("Неизвестная операция!"); return;
                    }
                    Console.WriteLine($"Результат: {result}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Введите кореектные числа.");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Работа калькулятора завершена.");
                }
            }
        }
    }
}