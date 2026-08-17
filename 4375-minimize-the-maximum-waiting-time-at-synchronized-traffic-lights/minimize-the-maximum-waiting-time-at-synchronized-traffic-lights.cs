public class Solution
{
    public int MinPenalty(int period, int[] lights, int[] arrivalTime)
    {
        var light = lights.Max();
        return arrivalTime.Max(t =>
            0 < light - t % period ?
            0 : period - t % period);
    }
}