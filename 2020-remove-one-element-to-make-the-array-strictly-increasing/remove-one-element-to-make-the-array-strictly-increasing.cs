public class Solution
{
    public bool CanBeIncreasing(int[] nums)
    {
        var list = nums.ToList();

        for (var i = 0; i < list.Count; i++)
        {
            var num = list[i];
            list.RemoveAt(i);

            if (list.Skip(1).Zip(list).All(p => p.First > p.Second))
                return true;

            list.Insert(i, num);
        }

        return false;
    }
}