public class Solution
{
    public ListNode SortList(ListNode head)
    {
        var length = head.GetLength();

        for (var blockSize = 1; blockSize < length; blockSize *= 2)
            BottomUpMergePass(ref head, blockSize);

        return head;
    }

    void BottomUpMergePass(ref ListNode head, int blockSize)
    {
        ref var curr = ref head;

        while (curr != null)
        {
            var next = curr.SplitAfter(blockSize);
            var rest = next.SplitAfter(blockSize);
            curr = ref curr.MergeSorted(next, ref curr);
            curr = rest;
        }
    }
}

public static class ListNodeExtensions
{
    public static int GetLength(this ListNode head)
    {
        var length = 0;

        for (var node = head; node != null; node = node.next)
            length++;

        return length;
    }

    public static ListNode SplitAfter(this ListNode head, int size)
    {
        ref var node = ref head;

        while (node != null && size --> 0)
            node = ref node.next;

        (var remainder, node) = (node, null);
        return remainder;
    }

    public static ref ListNode MergeSorted(
        this ListNode list1, ListNode list2, ref ListNode merged)
    {
        ref var node = ref merged;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
                (node, list1) = (list1, list1.next);
            else
                (node, list2) = (list2, list2.next);

            node = ref node.next;
        }

        node = list1 ?? list2;

        while (node != null)
            node = ref node.next;

        return ref node;
    }
}