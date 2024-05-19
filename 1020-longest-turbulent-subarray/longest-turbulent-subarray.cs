public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        if (arr.Length == 1)
            return 1;

        var length = Math.Abs(Math.Sign(arr[0] - arr[1]));
        var result = length;

        for (var i = 2; i < arr.Length; i++)
        {
            var curr = Math.Sign(arr[i - 0] - arr[i - 1]);
            var prev = Math.Sign(arr[i - 1] - arr[i - 2]);

            if (curr * prev == -1)
                length += 1;
            else
                length = Math.Abs(curr);

            result = Math.Max(result, length);
        }

        return result + 1;
    }
}