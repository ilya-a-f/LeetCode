public class Solution
{
    public ListNode ModifiedList(int[] nums, ListNode head)
    {
        var toDelete = nums.ToHashSet();
        ref var node = ref head;

        while (node != null)
        {
            ref var next = ref node.next;

            if (toDelete.Contains(node.val))
                node = node.next;
            else
                node = ref next;
        }

        return head;
    }
}