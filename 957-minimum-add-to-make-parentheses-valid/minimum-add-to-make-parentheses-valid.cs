public class Solution
{
    public int MinAddToMakeValid(string s)
    {
        var result = 0;
        var balance = 0;

        foreach (var c in s)
        {
            balance += (c == '(') ? +1 : -1;

            if (balance < 0)
            {
                result += 1;
                balance = 0;
            }
        }

        result += balance;
        return result;
    }
}