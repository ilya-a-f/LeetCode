public class Solution
{
    public int GarbageCollection(string[] garbage, int[] travel)
    {
        return Pick('M') + Pick('P') + Pick('G');

        int Pick(char type)
        {
            var result = 0;
            var lastHouse = 0;

            for (var i = 0; i < garbage.Length; i++)
            {
                var count = garbage[i].AsSpan().Count(type);
                result += count;
                if (count > 0)
                    lastHouse = i;
            }

            result += travel.Take(lastHouse).Sum();
            return result;
        }
    }
}