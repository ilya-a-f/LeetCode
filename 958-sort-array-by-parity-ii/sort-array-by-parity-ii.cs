public class Solution
{
    public int[] SortArrayByParityII(int[] nums)
    {
        var evn = 0;
        var odd = 1;

        while (evn < nums.Length && odd < nums.Length)
        {
            if (nums[evn] % 2 == 0)
            {
                evn += 2;
                continue;
            }

            if (nums[odd] % 2 == 1)
            {
                odd += 2;
                continue;
            }

            var t_num = nums[evn];
            nums[evn] = nums[odd];
            nums[odd] = t_num;
        }

        return nums;
    }
}