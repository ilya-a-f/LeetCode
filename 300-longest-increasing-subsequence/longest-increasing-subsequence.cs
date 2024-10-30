public class Solution
{
    public int LengthOfLIS(int[] nums)
    {
        var list = new List<int>();

        foreach (var num in nums)
        {
            var index = list.BinarySearch(num);
            index = index < 0 ? ~index : index;

            if (index < list.Count)
                list[index] = num;
            else
                list.Add(num);
        }

        return list.Count;
    }
}