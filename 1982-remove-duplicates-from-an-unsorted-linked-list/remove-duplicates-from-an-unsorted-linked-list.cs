public class Solution
{
    public ListNode DeleteDuplicatesUnsorted(ListNode head)
    {
        var toDelete = new Dictionary<int, bool>();

        foreach (var node in Enumerate(head))
            toDelete[node.val] = toDelete.ContainsKey(node.val);
        
        ref var current = ref head;
        while (current != null)
        {
            if (toDelete[current.val])
                current = current.next;
            else
                current = ref current.next;
        }
        
        return head;

        IEnumerable<ListNode> Enumerate(ListNode node)
        {
            while (node != null)
            {
                var next = node.next;
                yield return node;
                node = next;
            }
        }
    }
}