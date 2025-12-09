using System;

class MaxIntArrayAllocation
{
    static void Main()
    {
        int maxSize = 0;
        int step = 10_000_000; // גודל קפיצה בין ניסיונות
        int currentSize = step;

        while (true)
        {
            try
            {
                int[] arr = new int[currentSize];
                maxSize = currentSize;
                currentSize += step;
            }
            catch (OutOfMemoryException)
            {
                Console.WriteLine($"הגודל המקסימלי שהוקצה בהצלחה הוא: {maxSize} איברים");
                break;
            }
        }
    }
}
