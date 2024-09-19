public class Solution
{
    public int[] ToArray(Node node)
    {
        Node head = null;
        for (head = node; head.prev != null; head = head.prev);

        var count = 0;
        for (var curr = head; curr != null; curr = curr.next)
            count += 1;

        var index = 0;
        var result = new int[count];
        for (var curr = head; curr != null; curr = curr.next)
            result[index++] = curr.val;

        return result;
    }
}