public class Solution
{
    public int CountSymmetricIntegers(int low, int high)
    {
        var result = 0;

        for (var x = low; x <= high; x++)
        {
            var s = x.ToString();

            if (int.IsEvenInteger(s.Length))
            {
                var sum = 0;

                for (var i = 0; i < s.Length; i++)
                    sum += (i < s.Length / 2) ? s[i] : -s[i];

                result += sum == 0 ? 1 : 0;
            }
        }

        return result;
    }
}