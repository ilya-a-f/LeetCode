public class Solution
{
    Stack<int> current = new();
    List<IList<int>> result = new();

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
        {
            result.Add([..current]);
            return result;
        }
        
        while (n > 0)
        {
            current.Push(n);
            Combine(--n, k);
            current.Pop();
        }

        return result;
    }
}