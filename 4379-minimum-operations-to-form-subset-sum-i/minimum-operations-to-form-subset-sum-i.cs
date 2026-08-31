public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var cache = new int[nums.Length][];
        var mult = new List<int>[nums.Length];
        var divs = new List<int>[nums.Length];
        
        for (var i = 0; i < nums.Length; i++)
        {
            cache[i] = new int[sum + 1];
            Array.Fill(cache[i], int.MaxValue);

            mult[i] = new List<int>();
            divs[i] = new List<int>();

            for (var x = nums[i]; x <= sum; x *= 2)
                mult[i].Add(x);

            for (var x = nums[i]; x > 0; x /= 2)
                divs[i].Add(x);
        }

        var result = MinOperations(index: 0, sum);
        return result != int.MaxValue ? result : -1;

        int MinOperations(int index, int remaining)
        {
            if (index == nums.Length || remaining <= 0)
                return remaining == 0 ? 0 : -1;
            
            if (cache[index][remaining] != int.MaxValue)
                return cache[index][remaining];

            var result = int.MaxValue;
            {
                var nextOps = MinOperations(index + 1, remaining);
                if (nextOps != -1)
                    result = nextOps;
            }

            // try multiplication
            for (var ops = 0; ops < mult[index].Count; ops++)
            {
                var x = mult[index][ops];
                var nextOps = MinOperations(index + 1, remaining - x);
                if (nextOps != -1)
                    result = Math.Min(result, ops + nextOps);
            }

            // try division
            for (var ops = 0; ops < divs[index].Count; ops++)
            {
                var x = divs[index][ops];
                var nextOps = MinOperations(index + 1, remaining - x);
                if (nextOps != -1)
                    result = Math.Min(result, ops + nextOps);
            }

            return cache[index][remaining] = result == int.MaxValue ? -1 : result;
        }
    }
}