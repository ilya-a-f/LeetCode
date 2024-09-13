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
    public ListNode DeleteNodes(ListNode head, int m, int n)
    {
        ref var current = ref head;

        while (current != null)
        {
            for (var i = 0; i < m && current != null; i++)
                current = ref current.next;
            
            for (var j = 0; j < n && current != null; j++)
                current = current.next;
        }

        return head;        
    }
}