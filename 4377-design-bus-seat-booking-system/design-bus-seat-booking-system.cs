public class BusBooking
{
    int totalTime;
    int totalBooked;
    byte[,] seatTimes;

    const byte MinBookTime = 1;
    const byte ExtraBookTime = 2;
    const byte A = 0, B = 1, C = 2, D = 3;

    public BusBooking(int n) => seatTimes = new byte[n, 4];

    public int GetMinTime() => totalBooked * MinBookTime;

    public int GetTotalTime() => totalTime;

    public void Toggle(string seat)
    {
        var seatLabel = seat[0] - 'A';
        var row = int.Parse(seat.AsSpan(1..)) - 1;
        ref var seatTime = ref seatTimes[row, seatLabel];

        if (seatTime == 0)
        {
            totalBooked += 1;
            seatTime = MinBookTime;

            if (seatLabel == A && seatTimes[row, B] > 0 ||
                seatLabel == D && seatTimes[row, C] > 0)
                seatTime += ExtraBookTime;

            totalTime += seatTime;
        }
        else // seatTime > 0
        {
            totalTime -= seatTime;
            totalBooked -= 1;
            seatTime = 0;
        }
    }
}