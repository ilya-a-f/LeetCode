public class Solution
{
    public IList<long> MaximumEvenSplit(long finalSum)
    {
        if (long.IsOddInteger(finalSum))
            return [];

        var result = new Stack<long>();
        Search(prev: 0, sum: 0);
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

            for (var next = prev + 2; sum + next <= finalSum; next += 2)
            {
                result.Push(next);

                if (Search(next, sum + next))
                    return true;

                result.Pop();
            }

            return false;
        }
    }
}