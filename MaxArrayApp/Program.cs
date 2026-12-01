using MaxArrayApp;

int[] numbers = { 12, -4, 27, 8, 3 };

Console.WriteLine("Лабораторная работа №5. Вариант 7");
Console.WriteLine("Поиск максимального элемента массива");
Console.WriteLine($"Массив: [{string.Join(", ", numbers)}]");

int? result = MaxFinder.FindMax(numbers);

if (result.HasValue)
    Console.WriteLine($"Максимальный элемент: {result.Value}");
else
    Console.WriteLine("Массив пустой: максимальный элемент отсутствует.");
