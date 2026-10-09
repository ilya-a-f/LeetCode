public class Solution
{
    public int MinInsertions(string s)
    {
        var result = 0;
        var balance = 0;

        foreach (var c in Map(s))
        {
            switch (c)
            {
                case '(':
                    balance += 1;
                    break;

                case ')':
                    balance -= 1;

                    if (balance < 0)
                    {
                        balance = 0;
                        result += 1;
                    }

                    break;

                case ']':
                    if (balance > 0)
                    {
                        result += 1;
                        balance -= 1;
                    }
                    else
                        result += 2;

                    break;
            }
        }

        return result + balance * 2;

        IEnumerable<char> Map(string s)
        {
            for (var i = 0; i < s.Length; i++)
            {
                if (s[i] == '(')
                    yield return '(';
                
                if (s[i] == ')')
                {
                    if (i + 1 < s.Length && s[i + 1] == ')')
                    {
                        i += 1;
                        yield return ')';
                    }
                    else
                        yield return ']';
                }
            }
        }
    }
}