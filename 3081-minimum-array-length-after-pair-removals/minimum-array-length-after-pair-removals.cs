public class Solution
{
    public int MinLengthAfterRemovals(IList<int> nums)
    {
        var left = 0;
        var right = nums.Count / 2;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CanDeleteKPairs(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return nums.Count - right * 2;

        bool CanDeleteKPairs(int k)
        {
            if (k * 2 > nums.Count)
                return false;
            
            return nums.Take(k).Zip(nums.TakeLast(k)).All(p => p.First < p.Second);
        }
    }
}