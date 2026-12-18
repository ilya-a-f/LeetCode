public class SeatManager
{
    int lastSeat;
    BitArray isFreeSeat;
    SortedSet<int> freeSeats;

    public SeatManager(int n)
    {
        isFreeSeat = new(n + 1);
        freeSeats = new();
    }

    public int Reserve()
    {
        if (freeSeats.Count > 0)
        {
            var min = freeSeats.Min;
            isFreeSeat[min] = false;
            freeSeats.Remove(min);
            return min;
        }

        return lastSeat += 1;
    }

    public void Unreserve(int seatNumber)
    {
        isFreeSeat[seatNumber] = true;
        freeSeats.Add(seatNumber);

        while (lastSeat > 0 && isFreeSeat[lastSeat])
        {
            isFreeSeat[lastSeat] = false;
            freeSeats.Remove(lastSeat);
            lastSeat -= 1;
        }
    }
}