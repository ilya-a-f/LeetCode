public class Solution
{
    public int MinInsertions(string s)
    {
        var result = 0;
        var balance = 0;
        var replace = s.Replace('(', '[').Replace("))", "]");
        Console.WriteLine(replace);

        foreach (var c in replace)
        {
            switch (c)
            {
                case '[':
                    balance += 1;
                    break;

                case ']':
                    balance -= 1;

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

                default:
                    Console.WriteLine($"c={c} balance={balance}");
                    throw new Exception("Invalid state");
            }
        }

        //Console.WriteLine($"final balance={balance}");
        return result + balance * 2;
    }
}