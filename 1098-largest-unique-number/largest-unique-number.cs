public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var arr = new int[nums.Max() + 1];

        foreach (var num in nums)
            arr[num]++;

        var result = -1;
        for (var i = 0; i < arr.Length; i++)
        {
            if (arr[i] == 1)
                result = i;
        }

        return result;
    }
}