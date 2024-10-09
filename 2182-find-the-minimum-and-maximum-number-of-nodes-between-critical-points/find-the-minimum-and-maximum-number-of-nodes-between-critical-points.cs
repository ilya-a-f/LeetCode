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
    public int[] NodesBetweenCriticalPoints(ListNode head)
    {
        var index = 0;
        int? prevVal = null;
        int? indexPrev = null;
        int? indexFirst = null;
        int? minDistance = null;
        int? maxDistance = null;

        for (var node = head; node != null; node = node.next)
        {
            index += 1;
            //Console.WriteLine($"index={index} val={node.val} prevVal={prevVal}");

            if (node.val > prevVal && node.val > node.next?.val ||
                node.val < prevVal && node.val < node.next?.val)
            {
                //Console.WriteLine("critical point at index=" +index);
                if (indexPrev != null)
                {
                    minDistance = Math.Min(minDistance ?? int.MaxValue, index - indexPrev.Value);
                    maxDistance = Math.Max(maxDistance ?? int.MinValue, index - indexFirst.Value);
                }

                indexFirst ??= index;
                indexPrev = index;
            }

            prevVal = node.val;
        }

        return [minDistance ?? -1, maxDistance ?? -1];
    }
}