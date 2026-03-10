// Начало
Console.WriteLine("Калькулятор чаевых");
// Объявление переменных и ввод данных
Console.Write("Введите сумму счёта (руб): ");
double bill = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите процент чаевых (например, 10): ");
double tipPercent= Convert.ToDouble (Console.ReadLine());
// Вычисления
double tipAmount= bill* (tipPercent / 100);
double totalAmount= bill+ tipAmount;
// Вывод результата
Console.WriteLine("\nРезультат:");
Console.WriteLine($"Сумма счёта: {bill} py6");
Console.WriteLine($"Чаевые ({tipPercent}%): {tipAmount} py6");
Console.WriteLine($"Итого к оплате: {totalAmount} py6");
// Конец
Console.WriteLine("Спасибо за использование калькулятора!");