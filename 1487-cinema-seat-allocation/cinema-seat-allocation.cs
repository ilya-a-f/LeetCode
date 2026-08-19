using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    const int blockL = 1 << 2 | 1 << 3 | 1 << 4 | 1 << 5;
    const int blockC = 1 << 4 | 1 << 5 | 1 << 6 | 1 << 7;
    const int blockR = 1 << 6 | 1 << 7 | 1 << 8 | 1 << 9;

    public int MaxNumberOfFamilies(int n, int[][] reservedSeats)
    {
        var seats = new Dictionary<int, int>();

        foreach (var reservedSeat in reservedSeats)
        {
            var row = reservedSeat[0];
            var seat = reservedSeat[1];

            ref var reserved = ref GetValueRefOrAddDefault(
                seats, row, out bool exists);

            reserved |= 1 << seat;
        }

        var result = (n - seats.Count) * 2;

        foreach (var row in seats.Values)
        {
            if ((row & (blockL | blockR)) == 0)
                result += 2;
            else if ((row & blockL) == 0)
                result += 1;
            else if ((row & blockC) == 0)
                result += 1;
            else if ((row & blockR) == 0)
                result += 1;
        }

        return result;
    }
}