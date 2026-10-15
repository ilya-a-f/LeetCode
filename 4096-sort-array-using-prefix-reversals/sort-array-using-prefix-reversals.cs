using System.Runtime.InteropServices;

public class Solution
{
    public int SortArray(int[] nums, int[] pre)
    {
        var visited = new HashSet<State>();
        var queue = new Queue<State>();
        var start = new State(nums);
        queue.Enqueue(start);
        visited.Add(start);

        for (var number = 0; queue.Count > 0; number++)
        for (var count = queue.Count; count > 0; count--)
        {
            var curr = queue.Dequeue();

            if (curr.IsSorted())
                return number;

            foreach (var len in pre)
            {
                var next = curr.ReversePrefix(len);
                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return -1;
    }

    private sealed class State : IEquatable<State>
    {
        private readonly int[] nums;

        public State(int[] nums) => this.nums = nums;

        public State(State other) => this.nums = [..other.nums];

        public bool IsSorted()
        {
            for (var i = 1; i < nums.Length; i++)
            {
                if (nums[i - 1] >= nums[i])
                    return false;
            }

            return true;
        }

        public State ReversePrefix(int len)
        {
            int[] reversed = [..nums];
            Array.Reverse(reversed, 0, len);
            return new State(reversed);
        }

        public bool Equals(State other) =>
            other is not null && nums.AsSpan().SequenceEqual(other.nums);

        public override bool Equals(object obj) => Equals(obj as State);

        public override int GetHashCode()
        {
            var hashCode = new HashCode();
            var bytes = MemoryMarshal.Cast<int, byte>(nums);
            hashCode.AddBytes(bytes);
            return hashCode.ToHashCode();
        }
    }
}
