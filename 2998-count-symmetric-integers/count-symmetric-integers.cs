public class Solution
{
    public int CountSymmetricIntegers(int low, int high)
    {
        var result = 0;

        for (var x = low; x <= high; x++)
        {
            if (((int)Math.Log10(x) + 1) % 2 == 0)
            {
                var sum = 0;
                var s = x.ToString();

                for (var i = 0; i < s.Length; i++)
                    sum += (i < s.Length / 2) ? s[i] : -s[i];

                result += sum == 0 ? 1 : 0;
            }
        }

        return result;
    }
}