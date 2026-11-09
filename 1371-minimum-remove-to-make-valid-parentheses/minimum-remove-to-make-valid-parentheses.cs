public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var balance = 0;
        var result = new StringBuilder();
        var skip = new BitArray(s.Length);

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
                balance = 0;
                skip[i] = true;
            }
        }

        // backward
        for (var i = s.Length - 1; i >= 0 && balance > 0; i--)
        {
            if (s[i] == '(')
            {
                balance -= 1;
                skip[i] = true;
            }
        }

        // result
        for (var i = 0; i < s.Length; i++)
        {
            if (!skip[i])
            {
                result.Append(s[i]);
            }
        }

        return result.ToString();
    }
}