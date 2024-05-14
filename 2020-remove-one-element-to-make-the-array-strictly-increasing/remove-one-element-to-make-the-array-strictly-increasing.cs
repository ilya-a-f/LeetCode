public class Solution
{
    public bool CanBeIncreasing(int[] nums)
    {
        var list = nums.ToList();

        for (var i = 0; i < list.Count; i++)
        {
            var num = list[i];
            list.RemoveAt(i);

            var inc = true;
            for (var j = 1; j < list.Count && inc; j++)
                inc &= list[j - 1] < list[j];

            if (inc)
                return true;

            list.Insert(i, num);
        }

        return false;
    }
}