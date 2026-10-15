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

        if (start.IsSorted())
            return 0;

        for (var number = 0; queue.Count > 0; number++)
        for (var count = queue.Count; count > 0; count--)
        {
            var curr = queue.Dequeue();

            foreach (var len in pre)
            {
                var next = curr.ReversePrefix(len);

                if (next.IsSorted())
                    return number + 1;

                if (visited.Add(next))
                    queue.Enqueue(next);
            }
        }

        return -1;
    }
}

public sealed class State : IEquatable<State>
{
    private readonly int[] nums;

    public State(int[] nums) => this.nums = nums;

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

    public override bool Equals(object obj) => Equals(obj as State);

    public bool Equals(State other) => other is not null &&
        nums.AsSpan().SequenceEqual(other.nums);

    public override int GetHashCode()
    {
        var hashCode = new HashCode();
        var bytes = MemoryMarshal.Cast<int, byte>(nums);
        hashCode.AddBytes(bytes);
        return hashCode.ToHashCode();
    }
}
