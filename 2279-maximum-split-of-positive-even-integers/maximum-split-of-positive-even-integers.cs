public class Solution
{
    public IList<long> MaximumEvenSplit(long finalSum)
    {
        if (long.IsOddInteger(finalSum))
            return [];

        var result = new Stack<long>();
        Search(currSum: 0);
        return [..result];

        bool Search(long currSum)
        {
            if (currSum >= finalSum)
                return currSum == finalSum;

            result.TryPeek(out var peek);

            for (var num = peek + 2; currSum + num <= finalSum; num += 2)
            {
                result.Push(num);

                if (Search(currSum + num))
                    return true;

                result.Pop();
            }

            return false;
        }
    }
}