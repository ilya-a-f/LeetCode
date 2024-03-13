public class Solution
{
    public int TotalMoney(int n)
    {
        var result = new int[n];
        result[0] = 1;

        for (var i = 1; i < n; i++)
        {
            if (i % 7 == 0)
                result[i] = result[i - 7] + 1;
            else
                result[i] = result[i - 1] + 1;
        }

        return result.Sum();
    }
}