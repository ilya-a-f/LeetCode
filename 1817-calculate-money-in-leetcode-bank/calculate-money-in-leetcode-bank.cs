public class Solution
{
    public int TotalMoney(int n)
    {
        var result = 0;

        for (var i = 0; i < n; i++)
        {
            result += 1 + (i / 7) + i % 7;
        }

        return result;
    }
}