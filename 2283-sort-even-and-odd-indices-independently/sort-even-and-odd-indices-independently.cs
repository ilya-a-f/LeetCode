public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        Span<int> evens = stackalloc int[(nums.Length + 1) / 2];
        Span<int> odds = stackalloc int[nums.Length / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(i, evens, odds) = nums[i];

        evens.Sort((a, b) => a - b);
        odds.Sort((a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            nums[i] = EvenOrOdd(i, evens, odds);

        return nums;
    }

    ref int EvenOrOdd(int i, Span<int> evens, Span<int> odds) =>
            ref ((i % 2 == 0) ? evens : odds)[i / 2];
}