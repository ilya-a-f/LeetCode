public class Solution
{
    public int FindLeastNumOfUniqueInts(int[] arr, int k) => arr
        .GroupBy(num => num, (_, gr) => gr.Count())
        .Order()
        .SkipWhile(c => (k -= c) >= 0)
        .Count();
}