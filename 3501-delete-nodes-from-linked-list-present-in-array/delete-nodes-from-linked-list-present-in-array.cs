public class Solution
{
    public ListNode ModifiedList(int[] nums, ListNode head)
    {
        var toDelete = nums.ToHashSet();
        ref var node = ref head;

        while (node != null)
        {
            if (toDelete.Contains(node.val))
                node = node.next;
            else
                node = ref node.next;
        }

        return head;
    }
}