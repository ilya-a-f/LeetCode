public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var buffer = s.ToCharArray();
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
                buffer[i] = '\0';
                balance = 0;
            }
        }

        // backward
        for (var i = 1; i <= buffer.Length && balance > 0; i++)
        {
            if (buffer[^i] == '(')
            {
                buffer[^i] = '\0';
                balance -= 1;
            }
        }

        var result = new StringBuilder();

        foreach (var c in buffer)
        {
            if (c != '\0')
                result.Append(c);
        }

        return result.ToString();
    }
}