public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        var toDelete = new Dictionary<int, bool>();
        for (var node = head; node != null; node = node.next)
            toDelete[node.val] = toDelete.ContainsKey(node.val);

        ref var curr = ref head;
        while (curr != null)
        {
            if (toDelete[curr.val])
                curr = curr.next;
            else
                curr = ref curr.next;
        }

        return head;
    }
}