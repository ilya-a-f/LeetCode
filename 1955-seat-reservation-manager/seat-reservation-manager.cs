public class SeatManager
{
    PriorityQueue<int, int> seats = new();
    int nextSeat = 1;

    public SeatManager(int n) { }

    public int Reserve()
    {
        if (seats.Count > 0)
            return seats.Dequeue();
        else
            return nextSeat++;
    }

    public void Unreserve(int seatNumber)
    {
        seats.Enqueue(seatNumber, seatNumber);
    }
}