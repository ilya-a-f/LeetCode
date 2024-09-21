public class Solution
{
    public IList<int> LexicalOrder(int n) =>
        Enumerable.Range(1, n)
            .Select(i => i.ToString())
            .Order()
            .Select(int.Parse)
            .ToList();
}