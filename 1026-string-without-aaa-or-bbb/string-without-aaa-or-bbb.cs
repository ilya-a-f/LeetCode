public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var ans = new StringBuilder();

        while (a != 0 || b != 0)
        {
            if (a >= b && ans is not [.., 'a', 'a'] || ans is [.., 'b', 'b'])
            {
                ans.Append('a');
                a -= 1;
            }
            else
            {
                ans.Append('b');
                b -= 1;
            }
        }

        return ans.ToString();
    }
}