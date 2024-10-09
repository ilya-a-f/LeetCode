public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var result = 0;
        var set = nums.ToHashSet();
        var connected = false;

        for (var node = head; node != null; node = node.next)
        {
            if (!connected && set.Contains(node.val))
                result += 1;
            
            connected = set.Contains(node.val);
        }

        return result;
    }
}