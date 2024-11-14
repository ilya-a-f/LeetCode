public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var len = 0;
        var pre = int.MinValue;
        var arr = new List<int>(nums.Count);
        
        foreach (var num in nums)
        {
            len = pre < num ? len + 1 : 1;
            arr.Add(len);
            pre = num;
        }

        var left = 1;
        var right = nums.Count / 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckK(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckK(int k)
        {
            for (int a = 0, b = k; b < nums.Count; a++, b++)
                if (arr[a] >= k && arr[b] >= k)
                    return true;

            return false;
        }
    }
}