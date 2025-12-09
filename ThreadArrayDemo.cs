using System;
using System.Threading;

class ThreadArrayDemo
{
    static void Main()
    {
        int size = 10_000_000;
        int[] arr = new int[size];

        // חלק א: כל Thread עובד על חלק אחר
        Thread t1 = new Thread(() => FillArray(arr, 0, size / 2, 1));
        Thread t2 = new Thread(() => FillArray(arr, size / 2, size, 2));
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("חלק א: כל Thread עבד על חלק אחר של המערך. אין התנגשויות.");

        // חלק ב: שני Threads ניגשים לאותם תאים
        Array.Clear(arr, 0, arr.Length);
        Thread t3 = new Thread(() => FillArray(arr, 0, size, 3));
        Thread t4 = new Thread(() => FillArray(arr, 0, size, 4));
        t3.Start();
        t4.Start();
        t3.Join();
        t4.Join();
        int count3 = 0, count4 = 0;
        foreach (var v in arr)
        {
            if (v == 3) count3++;
            else if (v == 4) count4++;
        }
        Console.WriteLine($"חלק ב: שני Threads עבדו על אותם תאים. תוצאה: {count3} תאים עם 3, {count4} תאים עם 4.");
        Console.WriteLine("ההבדל: כאשר שני Threads ניגשים לאותם תאים, הערכים הסופיים אינם מוגדרים מראש (תחרות בין Threads).");
    }

    static void FillArray(int[] arr, int start, int end, int value)
    {
        for (int i = start; i < end; i++)
            arr[i] = value;
    }
}
