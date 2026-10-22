public class Solution
{
    public int MinOperations(int[] nums)
    {
        // FIX: a single-element array is trivially sorted and needs 0 operations
        if (nums.Length <= 1)
            return 0;

        var op1 = MinOperationsInc(nums);
        Array.Reverse(nums);
        var op2 = MinOperationsInc(nums);
        var n = nums.Length;
        // pure-rotation target r^op1 can also be reached via "reverse, (n - op1) rotations, reverse"
        // (two reflections sandwiching n - op1 rotations), costing (n - op1) + 2, which can beat op1 alone
        var op1Adj = op1 >= 1_000_000_000 ? op1 : Math.Min(op1, n - op1 + 2);
        // the reverse-branch can be completed either by `op2` rotations after
        // the reverse, or by `n - op2` rotations before an equivalent reverse;
        // take whichever is cheaper (guard against the invalid-sentinel case)
        var op2Adj = op2 >= 1_000_000_000 ? op2 : Math.Min(op2, n - op2) + 1;
        var res = Math.Min(op1Adj, op2Adj);
        return res < 1_000_000_000 ? res : -1;

        int MinOperationsInc(int[] nums)
        {
            var dec = 0;
            var index = -1;
            var n = nums.Length;

            for (var i = 0; i < nums.Length; i++)
            {
                var j = (i + n - 1) % n;
                if (nums[j] > nums[i])
                {
                    dec += 1;
                    index = i;
                }
            }

            if (dec == 1)
                return index;
            else
                return +1_000_000_000;
        }
    }
}