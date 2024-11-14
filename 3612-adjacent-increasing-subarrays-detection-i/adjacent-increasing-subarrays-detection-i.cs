public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        int lenA = 0, lenB = 0;
        var prevA = int.MinValue;
        var prevB = int.MinValue;        

        for (int a = 0, b = k; b < nums.Count; a++, b++)
        {
            lenA = prevA < (prevA = nums[a]) ? lenA + 1 : 1;
            lenB = prevB < (prevB = nums[b]) ? lenB + 1 : 1;

            if (lenA >= k && lenB >= k)
                return true;
        }

        return false;
    }
}