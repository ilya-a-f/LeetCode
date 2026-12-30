using System.Threading;

public class ZeroEvenOdd
{
    int n;
    volatile int current = 1;
    volatile bool printZero = true;

    public ZeroEvenOdd(int n)
    {
        this.n = n;
    }

    public void Zero(Action<int> printNumber)
    {
        for (var i = 0; i <= n; i++)
        {
            SpinWait.SpinUntil(() => printZero);
            if (current > n)
            {
                printZero = false;
                return;
            }

            // Console.WriteLine(0);
            printNumber(0);
            printZero = false;
        }
    }

    public void Even(Action<int> printNumber)
    {
        while (current <= n)
        {
            SpinWait.SpinUntil(() => int.IsEvenInteger(current) && !printZero);

            if (current > n)
                return;

            //Console.WriteLine(current);
            printNumber(current);
            printZero = true;
            Interlocked.Increment(ref current);
        }
    }

    public void Odd(Action<int> printNumber)
    {
        while (current <= n)
        {
            SpinWait.SpinUntil(() => int.IsOddInteger(current) && !printZero);

            if (current > n)
                return;

            //Console.WriteLine(current);
            printNumber(current);
            printZero = true;
            Interlocked.Increment(ref current);
        }
    }
}