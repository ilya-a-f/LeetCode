public class Solution
{
    public int MaximumGroups(int[] grades)
    {
        var left = 0;
        var right = grades.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var sum = 1L * (mid + 1) * mid / 2;

            if (sum > grades.Length)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return right;
    }
}