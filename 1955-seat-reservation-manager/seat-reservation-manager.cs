public class SeatManager
{
    SortedSet<int> seatsSet = new();
    BitArray seatsArr = new(0);
    int nextSeat = 0;

    public SeatManager(int n)
    {
        seatsArr = new(n + 1);
    }

    public int Reserve()
    {
        if (seatsSet.Count > 0)
        {
            var min = seatsSet.Min;
            seatsArr[min] = false;
            seatsSet.Remove(min);
            return min;
        }

        return nextSeat += 1;
    }

    public void Unreserve(int seatNumber)
    {
        seatsArr[seatNumber] = true;
        seatsSet.Add(seatNumber);

        while (nextSeat > 0 && seatsArr[nextSeat])
        {
            seatsArr[nextSeat] = false;
            seatsSet.Remove(nextSeat);
            nextSeat -= 1;
        }
    }
}