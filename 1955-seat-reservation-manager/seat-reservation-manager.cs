public class SeatManager
{
    int n;
    int lastSeat;
    SortedSet<int> freeSeats = new();

    public SeatManager(int n) => this.n = n;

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