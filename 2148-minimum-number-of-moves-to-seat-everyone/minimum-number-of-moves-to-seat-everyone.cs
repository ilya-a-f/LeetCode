public class Solution
{
    public int MinMovesToSeat(int[] seats, int[] students) =>
        seats.Order().Zip(students.Order()).Sum(p => Math.Abs(p.First - p.Second));
}