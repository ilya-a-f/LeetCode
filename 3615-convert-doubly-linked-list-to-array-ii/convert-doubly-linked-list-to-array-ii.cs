public class Solution
{
    public int[] ToArray(Node node)
    {
        while (node.prev != null)
            node = node.prev;
        
        var result = new List<int>();

        for (;node != null; node = node.next)
            result.Add(node.val);

        return result.ToArray();
    }
}