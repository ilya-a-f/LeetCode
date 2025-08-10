public class Solution
{
    public int MinSumOfLengths(int[] arr, int target)
    {
        var left = new Window(arr, target);
        var right = new Window(arr, target);
        var result = int.MaxValue;

        while (right.MoveOneStep(limit: arr.Length))
        {
            while (left.MoveOneStep(limit: right.Beg));

            if (right.Sum == target && left.MinLen.HasValue)
                result = Math.Min(result, left.MinLen.Value + right.Len);
        }

        return result == int.MaxValue ? -1 : result;
    }

    public record Window(int[] arr, int target)
    {
        public int Beg { get; private set; }
        public int End { get; private set; }
        public int Sum { get; private set; }
        public int? MinLen { get; private set; }
        public int Len => End - Beg;

        public bool MoveOneStep(int limit)
        {
            if (End >= limit)
                return false;

            Sum += arr[End++];

            while (Sum > target && Beg < End)
                Sum -= arr[Beg++];

            if (Sum == target && MinLen == null ||
                Sum == target && MinLen >= Len)
                MinLen = Len;

            return true;
        }
    }
}