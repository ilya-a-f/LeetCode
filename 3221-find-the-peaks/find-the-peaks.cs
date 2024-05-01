public class Solution
{
    public IList<int> FindPeaks(int[] mountain) =>
    [..
        from i in Enumerable.Range(0, mountain.Length)
        where i != 0 && i != mountain.Length - 1
        let l = mountain[i - 1]
        let m = mountain[i + 0]
        let r = mountain[i + 1]
        where m > l && m > r
        select i
    ];
}