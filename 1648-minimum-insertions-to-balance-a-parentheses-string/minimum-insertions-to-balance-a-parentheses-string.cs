public class Solution
{
    public int MinInsertions(string s)
    {
        int result = 0, balance = 0;

        for (var i = 0; i < s.Length; i++)
        {
            var next = i + 1 < s.Length ? s[i + 1] : '\0';

            switch (s[i])
            {
                case '(':
                    balance += 1;
                    break;

                case ')' when next == ')':
                    result += balance > 0 ? 0 : 1;
                    balance -= balance > 0 ? 1 : 0;
                    i += 1;
                    break;

                case ')' when next != ')':
                    result += balance > 0 ? 1 : 2;
                    balance -= balance > 0 ? 1 : 0;
                    break;
            }
        }

        return result + balance * 2;
    }
}