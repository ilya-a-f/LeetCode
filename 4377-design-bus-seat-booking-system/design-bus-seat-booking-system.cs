public class BusBooking
{
    byte[,] seatTimes;
    int minTime, totalTime;

    const byte MIN_BOOK_TIME = 1;
    const byte EXTRA_BOOK_TIME = 2;

    public BusBooking(int n) => seatTimes = new byte[n, 4];

    public int GetTotalTime() => totalTime;

    public int GetMinTime() => minTime;

    public void Toggle(string seat)
    {
        var row = int.Parse(seat[1..]) - 1;
        ref var seatTime = ref seatTimes[row, seat[0] - 'A'];

        if (seatTime != 0)
        {
            minTime -= MIN_BOOK_TIME;
            totalTime -= seatTime;
            seatTime = 0;
        }
        else
        {
            minTime += MIN_BOOK_TIME;
            seatTime = MIN_BOOK_TIME;

            if (seat[0] == 'A' && seatTimes[row, 1] != 0 ||
                seat[0] == 'D' && seatTimes[row, 2] != 0)
                seatTime += EXTRA_BOOK_TIME;

            totalTime += seatTime;
        }
    }
}