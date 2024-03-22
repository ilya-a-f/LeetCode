public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        Span<int> evens = stackalloc int[(nums.Length + 1) / 2];
        Span<int> odds = stackalloc int[nums.Length / 2];

        for (var i = 0; i < nums.Length; i++)
            if (i % 2 == 0)
                evens[i / 2] = nums[i];
            else
                odds[i / 2] = nums[i];

        evens.Sort((a, b) => a - b);
        odds.Sort((a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            if (i % 2 == 0)
                nums[i] = evens[i / 2];
            else
                nums[i] = odds[i / 2];

        return nums;
    }
}