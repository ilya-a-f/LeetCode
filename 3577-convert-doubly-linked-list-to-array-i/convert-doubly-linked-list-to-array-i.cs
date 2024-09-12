public class Solution
{
    public int[] ToArray(Node head)
    {
        var index = 0;
        var count = Values(head).Count();
        var result = new int[count];

        foreach (var val in Values(head))
            result[index++] = val;

        return result;

        IEnumerable<int> Values(Node head)
        {
            for (var node = head; node != null; node = node.next)
                yield return node.val;
        }
    }
}