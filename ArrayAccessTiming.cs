using System;
using System.Diagnostics;

class ArrayAccessTiming
{
    static void Main()
    {
        int size = 50_000_000;
        int[] arr = new int[size];

        // מילוי ראשוני
        for (int i = 0; i < size; i++)
            arr[i] = i;

        Stopwatch sw = new Stopwatch();

        // גישה רציפה
        long sum1 = 0;
        sw.Start();
        for (int i = 0; i < size; i++)
            sum1 += arr[i];
        sw.Stop();
        Console.WriteLine($"גישה רציפה: {sw.ElapsedMilliseconds} מילישניות");

        // גישה בקפיצות של 1000
        long sum2 = 0;
        sw.Restart();
        for (int i = 0; i < size; i += 1000)
            sum2 += arr[i];
        sw.Stop();
        Console.WriteLine($"גישה בקפיצות של 1000: {sw.ElapsedMilliseconds} מילישניות");
    }
}
