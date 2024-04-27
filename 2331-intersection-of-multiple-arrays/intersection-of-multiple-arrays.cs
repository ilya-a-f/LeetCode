public class Solution
{
    public IList<int> Intersection(int[][] nums) =>
    [..
        from arr in nums
        from num in arr
        group num by num into gr
        where gr.Count() == nums.Length
        orderby gr.Key
        select gr.Key
    ];
}