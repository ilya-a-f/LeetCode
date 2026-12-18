public class SeatManager
{
    int nextSeat;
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

        return nextSeat += 1;
    }

    public void Unreserve(int seatNumber)
    {
        isFreeSeat[seatNumber] = true;
        freeSeats.Add(seatNumber);

        while (nextSeat > 0 && isFreeSeat[nextSeat])
        {
            isFreeSeat[nextSeat] = false;
            freeSeats.Remove(nextSeat);
            nextSeat -= 1;
        }
    }
}