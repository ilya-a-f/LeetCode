public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        int? prev = null;
        var len = 0;
        var lens = nums.Select(num => len = prev < (prev = num) ? len + 1 : 1).ToArray();
        //Console.WriteLine(string.Join(",", lens));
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
            {
                if (lens[a] >= k && lens[b] >= k)
                    return true;
            }

            return false;
        }
    }
}