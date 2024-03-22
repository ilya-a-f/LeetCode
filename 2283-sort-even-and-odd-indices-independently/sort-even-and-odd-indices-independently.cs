public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        Span<int> evens = stackalloc int[(nums.Length + 1) / 2];
        Span<int> odds = stackalloc int[nums.Length / 2];

        for (var i = 0; i < nums.Length; i++)
            ((i % 2 == 0) ? evens : odds)[i / 2] = nums[i];

        evens.Sort((a, b) => a - b);
        odds.Sort((a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            nums[i] = ((i % 2 == 0) ? evens : odds)[i / 2];

        return nums;
    }
}