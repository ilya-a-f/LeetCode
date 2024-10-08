public class Solution
{
    public int MinSwaps(string s)
    {
        var left = 0;
        var right = s.Length - 1;
        var result = 0;
        var balance = 0;

        while (left < right)
        {
            balance += (s[left] == '[') ? +1 : -1;

            if (balance < 0)
            {
                while (left < right && s[right] != '[')
                    right -= 1;

                balance += 2;
                result += 1;
            }

            left += 1;
        }

        return result;
    }
}