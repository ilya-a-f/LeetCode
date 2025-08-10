public class Solution
{
    public class Window
    {
        public int beg;
        public int end;
        public int sum;
        public int len = int.MaxValue;

        public override string ToString() => $"{{beg={beg} end={end} sum={sum} len={len}}}";
    }

    public int MinSumOfLengths(int[] arr, int target)
    {
        var left = new Window();
        var right = new Window();
        var result = int.MaxValue;

        while (MoveWindow(right, arr.Length))
        {
            while (MoveWindow(left, right.beg));

            //Console.WriteLine($"left={left} right={right}");

            if (right.sum == target && left.len != int.MaxValue)
                result = Math.Min(result, left.len + right.end - right.beg + 1);
        }

        return result == int.MaxValue ? -1 : result;

        bool MoveWindow(Window win, int length)
        {
            if (win.end >= length)
                return false;
            
            win.sum += arr[win.end];

            while (win.sum > target && win.beg < win.end)
                win.sum -= arr[win.beg++];
            
            if (win.sum == target)
                win.len = Math.Min(win.len, win.end - win.beg);
            
            win.end += 1;
            return true;
        }
    }
}