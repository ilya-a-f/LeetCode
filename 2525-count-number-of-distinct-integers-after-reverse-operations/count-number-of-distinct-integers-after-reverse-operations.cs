public class Solution
{
    public int CountDistinctIntegers(int[] nums)
    {
        var distinct = new HashSet<int>();

        foreach (var num in nums)
        {
            distinct.Add(num);
            distinct.Add(Reverse(num));
        }

        return distinct.Count;
    }

    private int Reverse(int num)
    {
        var res = 0;

        for (; num != 0; num /= 10)
            res = res * 10 + num % 10;

        return res;
    }
}