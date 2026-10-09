public class Solution
{
    public int MinInsertions(string s)
    {
        var result = 0;
        var balance = 0;

        for (var i = 0; i < s.Length; i++)
        {
            switch (s[i])
            {
                case '(':
                    balance += 1;
                    break;

                case ')' when i + 1 < s.Length && s[i + 1] == ')':
                    balance -= 1;
                    i += 1;

                    if (balance < 0)
                    {
                        balance = 0;
                        result += 1;
                    }

                    break;

                case ')':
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
    }
}