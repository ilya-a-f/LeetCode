public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var items = nums.Select(num => new KeyValuePair<int, int>(num, num));
        var dict = new OrderedDictionary<int, int>(items);

        foreach (var op in operations)
        {
            var index = dict.IndexOf(op[0]);
            dict.SetAt(index, op[1], op[1]);
        }
        
        return dict.Keys.ToArray();
    }
}