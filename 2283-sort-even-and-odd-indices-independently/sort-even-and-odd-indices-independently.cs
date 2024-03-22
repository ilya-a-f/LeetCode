public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        Span<int> even = stackalloc int[(nums.Length + 1) / 2];
        Span<int> odd = stackalloc int[nums.Length / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(even, odd, i) = nums[i];

        even.Sort((a, b) => a - b);
        odd.Sort((a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            nums[i] = EvenOrOdd(even, odd, i);

        return nums;
    }

    ref int EvenOrOdd(Span<int> even, Span<int> odd, int i) =>
        ref ((i % 2 == 0) ? even : odd)[i / 2];
}