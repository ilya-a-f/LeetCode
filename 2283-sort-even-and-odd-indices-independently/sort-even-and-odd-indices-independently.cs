public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        var evn = new int[(nums.Length + 1) / 2];
        var odd = new int[(nums.Length + 0) / 2];

        ref int EvenOrOdd(int i) =>
            ref ((i % 2 == 0) ? evn : odd)[i / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(i) = nums[i];

        Array.Sort(evn, (a, b) => a - b);
        Array.Sort(odd, (a, b) => b - a);

        var result = new int[nums.Length];
        for (var i = 0; i < result.Length; i++)
            result[i] = EvenOrOdd(i);

        return result;
    }
}