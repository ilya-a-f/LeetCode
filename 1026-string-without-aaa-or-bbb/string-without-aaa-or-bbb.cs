public class Solution
{
    public string StrWithout3a3b(int a, int b)
    {
        var result = string.Empty;

        while (a != 0 || b != 0)
        {
            if (a > b && !result.EndsWith("aa") || result.EndsWith("bb"))
            {
                a -= 1;
                result = result + "a";
            }
            else
            {
                b -= 1;
                result = result + "b";
            }
        }

        return result;
    }
}