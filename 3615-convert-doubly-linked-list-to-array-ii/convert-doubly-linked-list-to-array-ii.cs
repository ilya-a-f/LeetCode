public class Solution
{
    public int[] ToArray(Node node)
    {
        var result = new List<int>();

        while (node.prev != null)
            node = node.prev;

        while (node != null)
        {
            result.Add(node.val);
            node = node.next;
        }

        return result.ToArray();
    }
}