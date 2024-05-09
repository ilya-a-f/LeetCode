public class Solution
{
    public int MinMovesToSeat(int[] seats, int[] students) =>
        seats.Order().Zip(students.Order(), (a, b) => Math.Abs(a - b)).Sum();
}