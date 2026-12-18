public class SeatManager
{
    int lastSeat;
    SortedSet<int> freeSeats;

    public SeatManager(int n) => freeSeats = new();

    public int Reserve()
    {
        if (freeSeats.Count == 0)
            return lastSeat += 1;

        var min = freeSeats.Min;
        freeSeats.Remove(min);
        return min;
    }

    public void Unreserve(int seatNumber)
    {
        freeSeats.Add(seatNumber);

        while (freeSeats.Remove(lastSeat))
            lastSeat -= 1;
    }
}