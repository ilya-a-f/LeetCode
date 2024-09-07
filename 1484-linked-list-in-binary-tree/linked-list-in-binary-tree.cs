public class Solution
{
    public bool IsSubPath(ListNode head, TreeNode root)
    {
        if (head == null || root == null)
        {
            return head == null || root != null;
        }

        return IsMatch(head, root) ||
            IsSubPath(head, root.left) ||
            IsSubPath(head, root.right);
    }

    private bool IsMatch(ListNode head, TreeNode root)
    {
        if (head == null || root == null)
        {
            return head == null || root != null;
        }

        return head.val == root.val &&
        (
            IsMatch(head.next, root.left) ||
            IsMatch(head.next, root.right)
        );
    }
}