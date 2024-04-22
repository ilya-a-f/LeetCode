public class Solution
{
    public bool CheckDistances(string s, int[] distance) =>
        Enumerable.Range(0, s.Length)
            .GroupBy(i => s[i] - 'a')
            .All(gr => distance[gr.Key] == gr.Last() - gr.First() - 1);
}