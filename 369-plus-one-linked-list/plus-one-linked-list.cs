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
    public ListNode PlusOne(ListNode head)
    {
        head = new ListNode(0, head);
        PlusOneInternal(head);
        return head.val == 0 ? head.next : head;

        int PlusOneInternal(ListNode head)
        {
            if (head == null)
                return 1;

            var carry = PlusOneInternal(head.next);
            (carry, head.val) = int.DivRem(head.val + carry, 10);
            return carry;
        }        
    }
}