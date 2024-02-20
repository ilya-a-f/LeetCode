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
        ref var node = ref head;
        
        for (var i = 1; i < k; i++)
        {
            node = ref node.next;
        }

        ref var node1 = ref node;
        ref var node2 = ref head;        

        while (node.next is not null)
        {
            node = ref node.next;
            node2 = ref node2.next;
        }

        var tmp = node1.val;
        node1.val = node2.val;
        node2.val = tmp;

/*
        Console.WriteLine($"1 - {node1.val}");
        Console.WriteLine($"2 - {node2.val}");
        */

        return head;
    }
}