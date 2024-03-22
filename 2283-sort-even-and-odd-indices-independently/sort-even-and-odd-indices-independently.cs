public class Solution
{
    public int[] SortEvenOdd(int[] nums)
    {
        var evn = new int[(nums.Length + 1) / 2];
        var odd = new int[(nums.Length + 0) / 2];

        for (var i = 0; i < nums.Length; i++)
            EvenOrOdd(evn, odd, i) = nums[i];

        Array.Sort(evn, (a, b) => a - b);
        Array.Sort(odd, (a, b) => b - a);

        var result = new int[nums.Length];
        for (var i = 0; i < result.Length; i++)
            result[i] = EvenOrOdd(evn, odd, i);

        return result;
    }

    ref int EvenOrOdd(int[] evn, int[] odd, int i)
    {
        return ref ((i % 2 == 0) ? evn : odd)[i / 2];
    }
}