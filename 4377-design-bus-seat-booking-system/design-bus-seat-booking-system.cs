public class BusBooking
{
    int[][] rows;
    int minTime, totalTime;

    public BusBooking(int n)
    {
        this.minTime = 0;
        this.totalTime = 0;
        this.rows = new int[n][];

        foreach (ref var row in rows.AsSpan())
            row = new int[4];
    }

    public int GetMinTime() => minTime;

    public int GetTotalTime() => totalTime;

    public int GetMinTime(ReadOnlySpan<int> row)
    {
        var time = 0;

        foreach (var seat in row)
            time += seat > 0 ? 1 : 0;

        return time;
    }

    public int GetBookTime(ReadOnlySpan<int> row, int seat)
    {
        var time = 1;
        time += seat == 0 && row[1] != 0 ? 2 : 0;
        time += seat == 3 && row[2] != 0 ? 2 : 0;
        return time;
    }

    public void Toggle(string seat)
    {
        var row = rows[int.Parse(seat[1..]) - 1];
        var seatNumber = seat[0] - 'A';
        ref var rowSeat = ref row[seatNumber];
        //Console.WriteLine($"befor {seat} = " + string.Join(",", row));

        minTime -= GetMinTime(row);
        totalTime -= rowSeat;
        rowSeat = rowSeat == 0 ? GetBookTime(row, seatNumber) : 0;
        totalTime += rowSeat;
        minTime += GetMinTime(row);

        //Console.WriteLine($"after {seat} = " + string.Join(",", row));
    }
}