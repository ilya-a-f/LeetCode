public class Solution
{
    public int NumSteps(string s)
    {
        var carry = 0;
        var result = 0;

        for (var i = s.Length - 1; i > 0; i--)
        {
            (result, carry) = (s[i] + carry) switch
            {
                '0' => (result + 1, 0),
                '1' => (result + 2, 1),
                '2' => (result + 1, 1),
            };
        }

        return result + carry;
    }
}