public class Solution
{
    public int MinSumOfLengths(int[] arr, int target)
    {
        var left = new Window(arr, target);
        var right = new Window(arr, target);
        var result = int.MaxValue;

        while (right.Move(limit: arr.Length))
        {
            while (left.Move(limit: right.beg));

            if (right.Sum == target && left.MinLen != int.MaxValue)
                result = Math.Min(result, left.MinLen + right.Len);
        }

        return result == int.MaxValue ? -1 : result;
    }

    public class Window(int[] arr, int target)
    {
        public int beg, end;
        public int Sum { get; private set; }
        public int MinLen { get; private set; } = int.MaxValue;
        public int Len => end - beg;

        public bool Move(int limit)
        {
            if (end >= limit)
                return false;
            
            Sum += arr[end];
            end += 1;

            while (Sum > target && beg < end)
                Sum -= arr[beg++];
            
            if (Sum == target)
                MinLen = Math.Min(MinLen, Len);
            
            return true;
        }
    }
}