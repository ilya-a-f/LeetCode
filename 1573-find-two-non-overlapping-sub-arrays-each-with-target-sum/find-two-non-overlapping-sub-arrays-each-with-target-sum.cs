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
        public int Beg;
        public int End;
        public int Sum;
        public int? MinLen;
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