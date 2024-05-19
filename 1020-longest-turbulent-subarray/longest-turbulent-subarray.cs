public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        var length = 1;
        var result = 1;
        int? prev = null;

        for (var i = 1; i < arr.Length; i++)
        {
            var curr = Math.Sign(arr[i] - arr[i - 1]);

            if (curr > 0 && prev < 0 || curr < 0 && prev > 0)
                length += 1;
            else
                length = Math.Abs(curr) + 1;

            result = Math.Max(result, length);
            prev = curr;
        }

        return result;
    }
}