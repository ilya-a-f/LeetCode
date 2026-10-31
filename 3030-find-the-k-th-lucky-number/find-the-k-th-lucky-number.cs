public class Solution
{
    public string KthLuckyNumber(int k)
    {
        var result = new StringBuilder();
        var bin = Convert.ToString(k + 1, 2);

        for (var i = 1; i < bin.Length; i++)
            result.Append(bin[i] == '0' ? '4' : '7');

        return result.ToString();
    }
}