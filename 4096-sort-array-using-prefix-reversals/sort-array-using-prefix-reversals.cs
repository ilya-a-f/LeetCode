public class Solution
{
    public int SortArray(int[] nums, int[] pre)
    {
        var n = nums.Length;
        var queue = new Queue<int>();
        var visited = new HashSet<int>();
        var initState = ToInt(nums);
        queue.Enqueue(initState);
        visited.Add(initState);

        for (var number = 0; queue.Count > 0; number++)
        for (var count = queue.Count; count > 0; count--)
        {
            var curr = queue.Dequeue();

            if (IsSorted(curr))
                return number;

            foreach (var len in pre)
            {
                var next = Reverse(curr, len);
                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return -1;

        int ToInt(int[] nums)
        {
            var state = 0;

            for (var i = 0; i < n; i++)
                state |= nums[i] << 4 * i;

            return state;
        }

        bool IsSorted(int state)
        {
            for (var i = 1; i < n; i++)
            {
                var a = 0xF & (state >> 4 * i);
                var b = 0xF & (state >> 4 * (i - 1));

                if (a < b)
                    return false;
            }

            return true;
        }

        int Reverse(int state, int len)
        {
            for (var i = 0; i < len / 2; i++)
            {
                var j = len - i - 1;
                var a = 0xF & (state >> 4 * i);
                var b = 0xF & (state >> 4 * j);

                state &= ~(0xF << 4 * i);
                state &= ~(0xF << 4 * j);
                state |= (b << 4 * i) | (a << 4 * j);
            }

            return state;
        }
    }
}