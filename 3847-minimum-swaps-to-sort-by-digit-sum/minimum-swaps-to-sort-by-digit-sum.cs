public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var indices = new int[nums.Length];

        for (var i = 0; i < nums.Length; i++)
            indices[i] = i;
        
        var comparer = Comparer<int>.Create((a, b) =>
            SumOfDigits(a) == SumOfDigits(b) ? a - b :
            SumOfDigits(a) - SumOfDigits(b));
        
        Array.Sort(nums, indices, comparer);

        var result = 0;

        for (var i = 0; i < indices.Length;)
        {
            var j = indices[i];

            if (indices[i] == indices[j])
            {
                i++;
                continue;
            }
            
            (indices[i], indices[j]) = (indices[j], indices[i]);
            result += 1;
        }

        return result;

        int SumOfDigits(int num)
        {
            var sum = 0;

            for (; num > 0; num /= 10)
                sum += num % 10;

            return sum;
        }
    }
}