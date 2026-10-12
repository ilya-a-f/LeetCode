public class BusBooking
{
    int totalTime;
    int totalBooked;
    byte[] seatTimes; // flattened 1D array (row*4 + seatLabel) avoids 2D-array overhead

    const byte MinBookTime = 1;
    const byte ExtraBookTime = 2;
    const byte A = 0, B = 1, C = 2, D = 3;

    public BusBooking(int n) => seatTimes = new byte[n * 4]; // single contiguous allocation, same O(n) space

    public int GetMinTime() => totalBooked * MinBookTime;

    public int GetTotalTime() => totalTime;

    public void Toggle(string seat)
    {
        var seatLabel = seat[0] - 'A';
        var row = int.Parse(seat.AsSpan(1)) - 1; // span-based parse avoids substring allocation per call
        var baseIdx = row * 4; // precompute flat offset once
        ref var seatTime = ref seatTimes[baseIdx + seatLabel];

        if (seatTime == 0)
        {
            totalBooked += 1;
            seatTime = MinBookTime;

            if (seatLabel == A && seatTimes[baseIdx + B] > 0 ||
                seatLabel == D && seatTimes[baseIdx + C] > 0)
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