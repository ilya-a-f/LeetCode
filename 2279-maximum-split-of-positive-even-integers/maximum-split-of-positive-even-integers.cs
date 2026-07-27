public class Solution
{
    public IList<long> MaximumEvenSplit(long finalSum)
    {
        if (long.IsOddInteger(finalSum))
            return [];

        var result = new Stack<long>();
        Search(prev: 2, sum: 0);
        return [..result];

        bool Search(long prev, long sum)
        {
            //Console.WriteLine($"prev={prev} sum={sum} cur=[{string.Join(',', current)}]");

            if (sum >= finalSum)
            {
                //Console.WriteLine($"END sum={sum}");

                if (sum == finalSum)
                    return true;
            }

            for (var next = prev; sum + next <= finalSum; next += 2)
            {
                result.Push(next);

                if (Search(next + 2, sum + next))
                    return true;

                result.Pop();
            }

            return false;
        }
    }
}