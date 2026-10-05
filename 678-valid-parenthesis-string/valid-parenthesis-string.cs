public class Solution
{
    public bool CheckValidString(string s)
    {
        var balanceMax = 0;
        var balanceMin = 0;

        foreach (var c in s)
        {
            balanceMax += c switch
            {
                '(' => +1,
                ')' => -1,
                '*' => +1,
            };

            balanceMin += c switch
            {
                '(' => +1,
                ')' => -1,
                '*' => -1,
            };

            if (balanceMax < 0)
                return false;

            if (balanceMin < 0)
                balanceMin = 0;
        }

        return balanceMin == 0;
    }
}