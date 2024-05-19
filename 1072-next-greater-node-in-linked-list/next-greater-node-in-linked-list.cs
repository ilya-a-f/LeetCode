using ValueIndex = (int value, int index);

public class Solution
{
    public int[] NextLargerNodes(ListNode head)
    {
        var stack = new Stack<ValueIndex>();
        var answer = new List<int>();

        foreach (var curr in Enumerate(head))
        {
            while (stack.TryPeek(out var peek) && peek.value < curr.value)
            {
                var prev = stack.Pop();
                answer[prev.index] = curr.value;
            }

            answer.Add(0);
            stack.Push(curr);
        }

        return answer.ToArray();
    }

    public IEnumerable<ValueIndex> Enumerate(ListNode head)
    {
        var index = 0;
        for (var node = head; node != null; node = node.next)
            yield return (node.val, index++);
    }
}