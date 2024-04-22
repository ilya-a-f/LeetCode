public class Solution
{
    public bool CheckDistances(string s, int[] distance) =>
        Enumerable.Range(0, s.Length)
            .GroupBy(i => s[i] - 'a')
            .All(gr =>
            {
                // Console.WriteLine($"{gr.Key} first={gr.First()} last={gr.Last()}");
                return  distance[gr.Key] == gr.Last() - gr.First() - 1;
            });
}