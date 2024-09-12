public class Solution
{
    public int[] ToArray(Node head)
    {
        var result = new List<int>();
        for (var node = head; node != null; node = node.next)
            result.Add(node.val);

        return [..result];
    }
}