public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        var evens = new int[(nums.Length + 1) / 2];
        var odds = new int[nums.Length / 2];

        ref int EvenOrOdd(int i) =>
            ref ((i % 2 == 0) ? evens : odds)[i / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(i) = nums[i];

        Array.Sort(evens, (a, b) => a - b);
        Array.Sort(odds, (a, b) => b - a);

        for (var i = 0; i < nums.Length; i++)
            nums[i] = EvenOrOdd(i);

        return nums;
    }
}