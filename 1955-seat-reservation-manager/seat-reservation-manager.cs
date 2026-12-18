public class SeatManager
{
    int nextSeat = 1;
    SortedSet<int> seats = new();

    public SeatManager(int n) { }

    public int Reserve()
    {
        if (seats.Count > 0)
        {
            var min = seats.Min;
            seats.Remove(min);
            return min;
        }

        return nextSeat++;
    }

    public void Unreserve(int seatNumber)
    {
        seats.Add(seatNumber);
    }
}