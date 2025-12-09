using System;

class SwapFunctionsDemo
{
    // החלפת שני איברים במערך
    static void swap(int[] arr, int i, int j)
    {
        int temp = arr[i];
        arr[i] = arr[j];
        arr[j] = temp;
    }

    // החלפת שני משתנים רגילים
    static void swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        // דוגמה 1: החלפה במערך
        int[] arr = { 1, 2, 3 };
        Console.WriteLine($"לפני swap במערך: {arr[0]}, {arr[1]}");
        swap(arr, 0, 1);
        Console.WriteLine($"אחרי swap במערך: {arr[0]}, {arr[1]}");

        // דוגמה 2: החלפה במשתנים רגילים
        int x = 10, y = 20;
        Console.WriteLine($"לפני swap במשתנים: x={x}, y={y}");
        swap(ref x, ref y);
        Console.WriteLine($"אחרי swap במשתנים: x={x}, y={y}");
    }
}
