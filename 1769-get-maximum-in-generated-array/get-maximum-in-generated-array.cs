public class Solution
{
    public int GetMaximumGenerated(int n) => Generate().Take(n + 1).Max();

    public IEnumerable<int> Generate()
    {
        yield return 0;
        yield return 1;

        var list = new LinkedList<int>([1]);

        while (true)
        {
            var num = list.First.Value;
            list.RemoveFirst();

            yield return num;
            list.AddLast(num);

            yield return num + list.First.Value;
            list.AddLast(num + list.First.Value);
        }
    }
}