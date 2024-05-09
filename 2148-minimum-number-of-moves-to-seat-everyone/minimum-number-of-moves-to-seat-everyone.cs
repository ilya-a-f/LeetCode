public class Solution
{
    public int MinMovesToSeat(int[] seats, int[] students)
    {
        Array.Sort(seats);
        Array.Sort(students);

        return seats.Zip(students).Sum(p => Math.Abs(p.First - p.Second));
    }
}