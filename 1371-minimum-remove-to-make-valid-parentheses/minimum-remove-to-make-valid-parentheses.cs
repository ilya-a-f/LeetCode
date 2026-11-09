public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var skip = new BitArray(s.Length);
        var balance = 0;

        // forward
        for (var i = 0; i < s.Length; i++)
        {
            balance += s[i] switch
            {
                '(' => +1,
                ')' => -1,
                 _  =>  0,
            };

            if (balance < 0)
            {
                skip[i] = true;
                balance = 0;
            }
        }

        // backward
        for (var i = 1; i <= s.Length && balance > 0; i++)
        {
            if (s[^i] == '(')
            {
                skip[^i] = true;
                balance -= 1;
            }
        }

        var result = new StringBuilder();

        for (var i = 0; i < s.Length; i++)
        {
            if (!skip[i])
                result.Append(s[i]);
        }

        return result.ToString();
    }
}