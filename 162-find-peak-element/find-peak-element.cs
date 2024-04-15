public class Solution
{
    public int FindPeakElement(int[] nums)
    {
        var left = 0;
        var right = nums.Length - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            //Console.WriteLine($"({left} {right}) mid = {mid} nextisless={NextIsLess(mid)} previsless={PrevIsLess(mid)} ");
            if (NextIsLess(mid) && PrevIsLess(mid))
                return mid;
            else if (NextIsLess(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool NextIsLess(int i) => i == nums.Length - 1 || nums[i + 1] < nums[i];

        bool PrevIsLess(int i) => i == 0 || nums[i - 1] < nums[i];
    }
}