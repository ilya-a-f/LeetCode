public class Solution
{
    public int[] ResultArray(int[] nums)
    {
        var arr1 = new List<int>() { nums[0] };
        var arr2 = new List<int>() { nums[1] };

        foreach (var num in nums.Skip(2))
        {
            if (arr1[^1] > arr2[^1])
                arr1.Add(num);
            else
                arr2.Add(num);
        }

        return arr1.Concat(arr2).ToArray();
    }
}