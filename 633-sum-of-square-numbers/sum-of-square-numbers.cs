public class Solution
{
    public bool JudgeSquareSum(int c)
    {
        var sqrt = (int)Math.Sqrt(c);
        var squares = new long[sqrt + 2];

        for (var i = 1; i <= sqrt; i++)
            squares[i] = i * i;

        //Console.WriteLine(squares.Length);
        //Console.WriteLine(string.Join(",", squares));

        for (var a = 0; a <= sqrt; a++)
        {
            var b = BinarySearch(0, sqrt, b => squares[a] + squares[b] >= c);

            if (squares[a] + squares[b] == c)
                return true;
        }

        return false;
    }

    public int BinarySearch(int left, int right, Predicate<int> predicate)
    {
        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;
    }
}