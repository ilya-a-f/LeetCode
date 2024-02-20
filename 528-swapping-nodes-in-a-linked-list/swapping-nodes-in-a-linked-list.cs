/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
public class Solution
{
    public ListNode SwapNodes(ListNode head, int k)
    {
        var length = GetLength(head);
        ref var node1 = ref GetNodeAtIndex(ref head, k);
        ref var node2 = ref GetNodeAtIndex(ref head, length - k + 1);

        var tmp = node1.val;
        node1.val = node2.val;
        node2.val = tmp;

        return head;
    }

    public int GetLength(ListNode head)
    {
        var length = 0;

        while (head is not null)
        {
            length += 1;
            head = head.next;
        }

        return length;
    }

    public ref ListNode GetNodeAtIndex(ref ListNode head, int index)
    {
        ref var node = ref head;

        while ((index -= 1) > 0)
        {
            node = ref node.next;
        }

        return ref node;

    }
}