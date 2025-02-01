public class Solution
{
    public long MinimalKSum(int[] nums, int k)
    {        
        var prev = 1;
        var result = 0L;
        Array.Sort(nums);

        foreach (var num in nums)
        {
            var count = Math.Min(num - prev, k);
            if (count > 0)
            {
                var sum = Sum(prev, count);

                result += sum;
                if ((k -= count) == 0)
                    break;
            }

            prev = num + 1;
        }

        result += Sum(prev, k);
        return result;

        // Sum of Arithmetic Progression
        long Sum(int first, int count, int diff = 1) =>
	        (2L * first + diff * (count - 1)) * count / 2;
    }
}