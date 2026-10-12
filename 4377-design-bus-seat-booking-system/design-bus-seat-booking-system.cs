public class BusBooking
{
    int[,] seatTimes;
    int minTime, totalTime;

    const int BOOK_TIME = 1;
    const int EXTRA_TIME = 2;

    public int GetMinTime() => minTime;
    public int GetTotalTime() => totalTime;

    public BusBooking(int n)
    {
        minTime = totalTime = 0;
        seatTimes = new int[n, 4];
    }

    public void Toggle(string seat)
    {
        var row = int.Parse(seat[1..]) - 1;
        var seatNumber = seat[0] - 'A';
        ref var rowSeat = ref seatTimes[row, seatNumber];

        if (rowSeat != 0)
        {
            totalTime -= rowSeat;
            minTime -= 1;
            rowSeat = 0;
        }
        else
        {
            rowSeat = 1;
            rowSeat += seatNumber == 0 && seatTimes[row, 1] != 0 ? EXTRA_TIME : 0;
            rowSeat += seatNumber == 3 && seatTimes[row, 2] != 0 ? EXTRA_TIME : 0;
            minTime += 1;
            totalTime += rowSeat;
        }
    }
}