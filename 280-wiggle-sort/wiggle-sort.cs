public class Solution
{
    public void WiggleSort(int[] nums)
    {
        Array.Sort(nums);

        var n = nums.Length;
        var result = new int[n];
        int left = 0, right = n - 1;

        for (var i = 0; i < n; i++)
        {
            if (int.IsEvenInteger(i))
                result[i] = nums[left++];
            
            if (int.IsOddInteger(i))
                result[i] = nums[right--];
        }

        result.CopyTo(nums);
    }
}