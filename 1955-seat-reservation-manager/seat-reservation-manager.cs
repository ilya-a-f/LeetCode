public class SeatManager
{
    int lastSeat;
    SortedSet<int> freeSeats = new();

    public SeatManager(int n) { }

    public int Reserve()
    {
        if (freeSeats.Count > 0)
        {
            var min = freeSeats.Min;
            freeSeats.Remove(min);
            return min;
        }

        return lastSeat += 1;
    }

    public void Unreserve(int seatNumber)
    {
        freeSeats.Add(seatNumber);

        while (freeSeats.Remove(lastSeat))
            lastSeat -= 1;
    }
}