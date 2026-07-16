public class Solution
{
    public string NextClosestTime(string time)
    {
        Span<int> buffer = stackalloc int[4];
        Span<bool> digits = stackalloc bool[10];
        Span<int> nextGreater = stackalloc int[10]; // precomputed "next available digit > d" table
        ParseTime(time, buffer, digits);
        BuildNextGreaterTable(digits, nextGreater);  // O(10) one-time precomputation instead of repeated scans
        var smallest = FindSmallestDigit(digits);    // cache smallest available digit for O(1) wrap-around

        for (var valid = false; !valid;)
        {
            for (var i = buffer.Length - 1; i >= 0; i--)
            {
                if (FindNextDigit(ref buffer[i], nextGreater, smallest))
                    break;
            }

            var hh = buffer[0] * 10 + buffer[1];
            var mm = buffer[2] * 10 + buffer[3];
            valid = hh < 24 && mm < 60;
        }

        return string.Format("{0}{1}:{2}{3}",
            buffer[0], buffer[1], buffer[2], buffer[3]);
    }

    void ParseTime(string time, Span<int> buffer, Span<bool> digits)
    {
        var places = new[] { 0, 1, 3, 4 };

        for (var i = 0; i < places.Length; i++)
        {
            var place = places[i];
            var digit = time[place] - '0';
            digits[digit] = true;
            buffer[i] = digit;
        }
    }

    // For every digit 0-9, precompute the smallest available digit strictly greater than it (-1 if none)
    void BuildNextGreaterTable(Span<bool> digits, Span<int> nextGreater)
    {
        var next = -1;
        for (var d = 9; d >= 0; d--)
        {
            nextGreater[d] = next;
            if (digits[d])
                next = d;
        }
    }

    int FindSmallestDigit(Span<bool> digits)
    {
        for (var d = 0; d <= 9; d++)
            if (digits[d])
                return d;

        throw new Exception("Unreachable code");
    }

    bool FindNextDigit(ref int digit, Span<int> nextGreater, int smallest)
    {
        var next = nextGreater[digit]; // O(1) lookup replaces the old O(10) linear scan
        if (next != -1)
        {
            digit = next;
            return true;
        }

        digit = smallest; // O(1) wrap using cached smallest digit
        return false;
    }
}