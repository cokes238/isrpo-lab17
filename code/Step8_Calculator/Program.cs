using System;

namespace Step8_Calculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("КАЛЬКУЛЯТОР\n");
            
            bool continueCalc = true;
            
            while (continueCalc)
            {
                // Ввод чисел
                Console.Write("Введите первое число: ");
                double num1 = Convert.ToDouble(Console.ReadLine());
                
                Console.Write("Введите второе число: ");
                double num2 = Convert.ToDouble(Console.ReadLine());
                
                // Выбор операции
                Console.WriteLine("\nВыберите операцию:");
                Console.WriteLine("1. Сложение (+)");
                Console.WriteLine("2. Вычитание (-)");
                Console.WriteLine("3. Умножение (*)");
                Console.WriteLine("4. Деление (/)");
                Console.Write("Ваш выбор: ");
                
                int choice = Convert.ToInt32(Console.ReadLine());
                
                double result = 0;
                bool validOperation = true;
                
                // Вызов соответствующих функций
                switch (choice)
                {
                    case 1:
                        result = Add(num1, num2);
                        Console.WriteLine($"\n{num1} + {num2} = {result}");
                        break;
                    case 2:
                        result = Subtract(num1, num2);
                        Console.WriteLine($"\n{num1} - {num2} = {result}");
                        break;
                    case 3:
                        result = Multiply(num1, num2);
                        Console.WriteLine($"\n{num1} * {num2} = {result}");
                        break;
                    case 4:
                        result = Divide(num1, num2);
                        if (!double.IsNaN(result))
                        {
                            Console.WriteLine($"\n{num1} / {num2} = {result}");
                        }
                        break;
                    default:
                        Console.WriteLine("\nОшибка: Неверный выбор операции!");
                        validOperation = false;
                        break;
                }
                
                // Продолжить или завершить
                Console.Write("\nХотите выполнить другое вычисление? (да/нет): ");
                string answer = Console.ReadLine().ToLower();
                continueCalc = (answer == "да" || answer == "yes" || answer == "y");
                Console.WriteLine();
            }
            
            Console.WriteLine("Программа завершена. Спасибо за использование калькулятора!");
        }
        
        static double Add(double a, double b)
        {
            return a + b;
        }
        
        static double Subtract(double a, double b)
        {
            return a - b;
        }
        
        static double Multiply(double a, double b)
        {
            return a * b;
        }
        
        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("\nОшибка: Деление на ноль невозможно!");
                return double.NaN; 
            }
            return a / b;
        }
    }
}