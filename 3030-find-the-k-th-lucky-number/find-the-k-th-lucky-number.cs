public class Solution
{
    public string KthLuckyNumber(int k)
    {
        var result = new Stack<char>();

        while (k > 0)
        {
            k -= 1;
            (k, var rem) = int.DivRem(k, 2);
            result.Push(rem == 0 ? '4' : '7');
        }

        return string.Concat(result);
    }
}