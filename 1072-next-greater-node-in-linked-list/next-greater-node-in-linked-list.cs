public class Solution
{
    public int[] NextLargerNodes(ListNode head)
    {
        var stack = new Stack<(int val, int index)>();
        var answer = new List<int>();

        foreach (var (val, index) in Enumerate(head))
        {
            while (stack.TryPeek(out var peek) && peek.val < val)
            {
                (_, var prev) = stack.Pop();
                answer[prev] = val;
            }

            answer.Insert(index, 0);
            stack.Push((val, index));
        }

        return answer.ToArray();
    }

    public IEnumerable<(int val, int index)> Enumerate(ListNode head)
    {
        var index = 0;
        for (var node = head; node != null; node = node.next)
            yield return (node.val, index++);
    }
}