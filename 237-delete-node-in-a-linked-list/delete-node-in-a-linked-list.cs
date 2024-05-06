public class Solution
{
    public void DeleteNode(ListNode node)
    {
        if (node?.next is null)
            throw new InvalidOperationException();

        node.val = node.next.val;
        node.next = node.next.next;
    }
}