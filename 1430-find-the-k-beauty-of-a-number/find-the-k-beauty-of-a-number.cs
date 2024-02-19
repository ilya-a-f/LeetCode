public class Solution
{
    public int DivisorSubstrings(int num, int k)
    {
        var str = num.ToString();

        var result =
            from i in Enumerable.Range(0, str.Length - k + 1)
            let sub = int.Parse(str.AsSpan(i, k))
            where sub != 0 && num % sub == 0
            select sub;

        return result.Count();
    }
}