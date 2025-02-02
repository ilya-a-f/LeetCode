public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = new OrderedDictionary<int, int>();
        Array.ForEach(nums, num => dict.Add(num, num));

        foreach (var op in operations)
        {
            var index = dict.IndexOf(op[0]);
            dict.SetAt(index, op[1], op[1]);
        }
        
        return dict.Keys.ToArray();
    }
}