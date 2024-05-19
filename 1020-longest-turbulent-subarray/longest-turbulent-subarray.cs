public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        if (arr.Length == 1)
            return 1;

        var length = 0;
        var result = 0;
        int? prev = null;

        for (var i = 1; i < arr.Length; i++)
        {
            var curr = Math.Sign(arr[i] - arr[i - 1]);

            if (curr * prev == -1)
                length += 1;
            else
                length = Math.Abs(curr);

            result = Math.Max(result, length);
            prev = curr;
        }

        return result + 1;
    }
}