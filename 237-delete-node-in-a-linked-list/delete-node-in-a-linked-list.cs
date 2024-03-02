public class Solution
{
    public void DeleteNode(ListNode node)
    {
        ref var curr = ref node;

        while (curr.next != null)
        {
            curr.val = curr.next.val;
            curr = ref curr.next;
        }

        curr = null;
    }
}