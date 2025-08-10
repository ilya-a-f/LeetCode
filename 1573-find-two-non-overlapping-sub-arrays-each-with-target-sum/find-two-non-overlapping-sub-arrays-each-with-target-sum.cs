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

            if (right.Sum == target && left.MinLen != int.MaxValue)
                result = Math.Min(result, left.MinLen + right.Len);
        }

        return result == int.MaxValue ? -1 : result;
    }

    public record Window(int[] arr, int target)
    {
        public int Beg, End, Sum;
        public int Len => End - Beg;
        public int MinLen = int.MaxValue;

        public bool MoveOneStep(int limit)
        {
            if (End >= limit)
                return false;

            Sum += arr[End++];

            while (Sum > target && Beg < End)
                Sum -= arr[Beg++];

            if (Sum == target)
                MinLen = Math.Min(Len, MinLen);

            return true;
        }
    }
}