public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var result = new StringBuilder();
        var buffer = new List<char>();
        var balance = 0;

        foreach (var c in s)
        {
            balance += c switch
            {
                '(' => +1,
                ')' => -1,
                 _  =>  0,
            };

            if (balance >= 0)
                buffer.Add(c);
            else
                balance = 0;
        }

        for (var i = buffer.Count - 1; i >= 0 && balance > 0; i--)
        {
            if (buffer[i] == '(')
            {
                buffer[i] = '\0';
                balance -= 1;
            }
        }

        foreach (var c in buffer)
        {
            if (c != '\0')
                result.Append(c);
        }

        return result.ToString();
    }
}