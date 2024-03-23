public class Solution
{
    public void ReorderList(ListNode head)
    {
        var list = new LinkedList<ListNode>();

        while (head != null)
        {
            list.AddLast(head);
            head = head.next;
        }

        var fromHead = true;
        ref var tail = ref head;

        while (list.Any())
        {
            if (fromHead)
            {
                tail = list.First.Value;
                tail = ref list.First.Value.next;
                list.RemoveFirst();
                fromHead = false;
            }
            else
            {
                tail = list.Last.Value;
                tail = ref list.Last.Value.next;
                list.RemoveLast();
                fromHead = true;
            }
        }

        tail = null;
    }
}