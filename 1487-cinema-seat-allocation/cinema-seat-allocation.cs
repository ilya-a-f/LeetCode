using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    const int block1 = 1 << 2 | 1 << 3 | 1 << 4 | 1 << 5;
    const int block2 = 1 << 4 | 1 << 5 | 1 << 6 | 1 << 7;
    const int block3 = 1 << 6 | 1 << 7 | 1 << 8 | 1 << 9;

    public int MaxNumberOfFamilies(int n, int[][] reservedSeats)
    {
        var seats = new Dictionary<int, int>();

        foreach (var reservedSeat in reservedSeats)
        {
            var row = reservedSeat[0];
            var seat = reservedSeat[1];

            ref var reserved = ref GetValueRefOrAddDefault(seats, row, out bool _);
            reserved |= 1 << seat;
        }

        var result = (n - seats.Count) * 2;

        foreach (var row in seats.Values)
        {
            if ((row & (block1 | block3)) == 0)
                result += 2;
            else if ((row & block1) == 0)
                result += 1;
            else if ((row & block2) == 0)
                result += 1;
            else if ((row & block3) == 0)
                result += 1;
        }

        return result;
    }
}