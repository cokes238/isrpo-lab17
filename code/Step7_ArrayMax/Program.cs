// Начало
Console.WriteLine("Поиск максимального элемента в массиве");

// Создание массива чисел
int[] numbers = { 15, 28, 7, 42, 13, 9, 31, 24 };

// Вывод исходного массива
Console.WriteLine("Исходный массив:");
for (int i = 0; i < numbers.Length; i++)
{
    Console.Write(numbers[i] + " ");
}
Console.WriteLine();

// Поиск максимального элемента
int max = numbers[0]; // Предполагаем, что первый элемент - максимальный

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i]; // Нашли новый максимальный элемент
    }
}

// Вывод результата
Console.WriteLine($"\nМаксимальный элемент в массиве: {max}");

// Дополнительно: поиск минимального элемента
int min = numbers[0];
for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}
Console.WriteLine($"Минимальный элемент в массиве: {min}");

// Вычисление суммы всех элементов
int sum = 0;
for (int i = 0; i < numbers.Length; i++)
{
    sum += numbers[i];
}
Console.WriteLine($"Сумма всех элементов: {sum}");
Console.WriteLine($"Среднее арифметическое: {(double)sum / numbers.Length:F2}");

Console.WriteLine("Конец программы");