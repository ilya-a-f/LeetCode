public class Solution
{
    public ListNode SortList(ListNode head)
    {
        var blockSize = 1;
        while (TryMergeSort(ref head, blockSize))
            blockSize *= 2;

        return head;

        bool TryMergeSort(ref ListNode head, int size)
        {
            var merged = false;
            ref var curr = ref head;

            while (curr != null)
            {
                var rest = CutList(curr, size);
                var tail = CutList(rest, size);
                merged |= tail != null;
                (curr, var last) = MergeSortedLists(curr, rest);
                curr = ref last.next;
                curr = tail;
            }

            return merged;
        }
    }

    ListNode CutList(ListNode list, int take)
    {
        var tail = new ListNode(next: list);

        while (take --> 0 && tail != null)
            tail = tail.next;

        var head = tail?.next;
        tail?.next = null;
        return head;
    }

    (ListNode Head, ListNode Tail) MergeSortedLists(ListNode list1, ListNode list2)
    {
        var dummy = new ListNode();
        var tail = dummy;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
                AppendNode(ref tail, ref list1);
            else
                AppendNode(ref tail, ref list2);
        }

        while (list1 != null)
            AppendNode(ref tail, ref list1);

        while (list2 != null)
            AppendNode(ref tail, ref list2);

        return (dummy.next, tail);
    }

    void AppendNode(ref ListNode tail, ref ListNode node)
    {
        tail.next = node;
        tail = tail.next;
        node = node.next;
    }
}