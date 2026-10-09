public class Solution
{
    public int MinInsertions(string s)
    {
        var result = 0;
        var balance = 0;

        for (var i = 0; i < s.Length; i++)
        {
            var next = i + 1 < s.Length ? s[i + 1] : '\0';

            switch (s[i])
            {
                case '(':
                    balance += 2;
                    break;

                case ')' when next == ')':
                    balance -= 2;
                    i += 1;

                    if (balance < 0)
                    {
                        balance = 0;
                        result += 1;
                    }

                    break;

                case ')' when next != ')':
                    if (balance > 0)
                    {
                        result += 1;
                        balance -= 2;
                    }
                    else
                        result += 2;

                    break;
            }
        }

        return result + balance;
    }
}