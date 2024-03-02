public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var prev = head;
        var next = head.next;

        while (next != null)
        {
            var gcd = GCD(prev.val, next.val);
            prev.next = new(gcd, next);
            prev = next;
            next = next.next;
        }        
    
        return head;
    }

    public int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}