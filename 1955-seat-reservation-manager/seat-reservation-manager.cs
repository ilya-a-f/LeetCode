public class SeatManager
{
    PriorityQueue<int, int> seats = new();

    public SeatManager(int n)
    {
        var range = Enumerable.Range(1, n);
        seats.EnqueueRange(range.Select(r => (r, r)));
    }

    public int Reserve()
    {
        return seats.Dequeue();
    }

    public void Unreserve(int seatNumber)
    {
        seats.Enqueue(seatNumber, seatNumber);
    }
}