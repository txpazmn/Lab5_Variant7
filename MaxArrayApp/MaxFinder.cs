namespace MaxArrayApp;

public static class MaxFinder
{
    // Возвращает максимальный элемент массива.
    // Для null или пустого массива возвращает null.
    public static int? FindMax(int[]? numbers)
    {
        if (numbers is null || numbers.Length == 0)
            return null;

        int max = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
                max = numbers[i];
        }

        return max;
    }
}
