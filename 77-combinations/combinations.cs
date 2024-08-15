public class Solution
{
    Stack<int> current = new();
    List<IList<int>> result = new();

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
        {
            result.Add([..current]);
        }
        else if (n > 0)
        {
            current.Push(n);
            Combine(n - 1, k);
            current.Pop();
            Combine(n - 1, k);
        }

        return result;
    }
}