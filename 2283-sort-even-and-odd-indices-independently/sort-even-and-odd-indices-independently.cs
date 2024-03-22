using System.Runtime.CompilerServices;

public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        Span<int> evn = stackalloc int[(nums.Length + 1) / 2];
        Span<int> odd = stackalloc int[(nums.Length + 0) / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(evn, odd, i) = nums[i];

        evn.Sort((a, b) => a - b);
        odd.Sort((a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            nums[i] = EvenOrOdd(evn, odd, i);

        return nums;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    ref int EvenOrOdd(Span<int> evn, Span<int> odd, int i)
    {
        return ref ((i % 2 == 0) ? evn : odd)[i / 2];
    }
}