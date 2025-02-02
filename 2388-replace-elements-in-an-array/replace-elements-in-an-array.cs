public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        var dict = new OrderedDictionary<int, int>();
        Array.ForEach(nums, num => dict.Add(num, num));
        Array.ForEach(operations, op =>
            dict.SetAt(dict.IndexOf(op[0]), op[1], op[1]));

        return [..dict.Keys];
    }
}