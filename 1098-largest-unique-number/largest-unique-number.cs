public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var dict = new int[nums.Max() + 1];

        foreach (var num in nums)
            dict[num]++;

        var result = -1;
        for (var i = 0; i < dict.Length; i++)
        {
            if (dict[i] == 1)
                result = i;
        }

        return result;
    }
}