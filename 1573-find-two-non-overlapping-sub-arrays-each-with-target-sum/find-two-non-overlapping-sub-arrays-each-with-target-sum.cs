public class Solution
{
    public int MinSumOfLengths(int[] arr, int target)
    {
        var result = int.MaxValue;
        var first  = new Window(arr, target);
        var second = new Window(arr, target);

        while (first.SlideOneStepRight(limit: arr.Length))
        {
            while (second.SlideOneStepRight(limit: first.Beg));

            if (first.Sum == target && int.MaxValue != second.MinLen)
                result = Math.Min(result, first.Len + second.MinLen);
        }

        return result == int.MaxValue ? -1 : result;
    }

    public record Window(int[] arr, int target)
    {
        public int Beg, End, Sum;
        public int Len => End - Beg;
        public int MinLen = int.MaxValue;

        public bool SlideOneStepRight(int limit)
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