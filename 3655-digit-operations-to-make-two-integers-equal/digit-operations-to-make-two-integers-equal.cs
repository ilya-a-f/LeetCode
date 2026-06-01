public class Solution
{
    const int Max = 10_000;

    static BitArray isPrime = InitPrimes();

    public int MinOperations(int n, int m)
    {
        if (isPrime[n] || isPrime[m])
            return -1;

        var queue = new PriorityQueue<int, int>();
        var costs = new Dictionary<int, int>();
        TryEnqueue(n, n);

        while (queue.TryDequeue(out var curr, out var currCost))
        {
            //Console.WriteLine($"curr={curr} currCost={currCost}");

            if (curr == m)
                return currCost;

            var str = curr.ToString().ToCharArray();

            for (var i = 0; i < str.Length; i++)
            {
                var digit = str[i];

                if (digit != '9')
                {
                    str[i] = (char)(str[i] + 1);
                    TryEnqueue(int.Parse(str), currCost + int.Parse(str));
                    str[i] = digit;
                }

                if (digit != '0')
                {
                    str[i] = (char)(str[i] - 1);
                    TryEnqueue(int.Parse(str), currCost + int.Parse(str));
                    str[i] = digit;
                }
            }
        }

        return -1;

        void TryEnqueue(int num, int cost)
        {
            if (isPrime[num])
                return;

            if (costs.GetValueOrDefault(num, int.MaxValue) > cost)
            {
                queue.Enqueue(num, cost);
                costs[num] = cost;
            }
        }
    }

    static BitArray InitPrimes()
    {
        var arr = new BitArray(Max);
        arr.SetAll(true);
        arr[0] = false;
        arr[1] = false;

        for (var i = 2; i * i < Max; i++)
        {
            if (!arr[i])
                continue;

            for (var j = i * i; j < Max; j += i)
                arr[j] = false;
        }

        return arr;
    }
}