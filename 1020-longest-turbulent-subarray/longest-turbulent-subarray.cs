public class Solution
{
    public int MaxTurbulenceSize(int[] arr)
    {
        if (arr.Length == 1)
            return 1;

        var result = 1;
        var length = 1;
        var nums = arr.Prepend(arr[1]);

        foreach (var (curr, pre1, pre2) in nums.Skip(2).Zip(nums.Skip(1), nums))
        {
            var curSign = Math.Sign(curr - pre1);
            var preSign = Math.Sign(pre1 - pre2);

            if (curSign * preSign == -1)
                length += 1;
            else
                length = curSign == 0 ? 1 : 2;

            result = Math.Max(result, length);
        }

        return result;
    }
}