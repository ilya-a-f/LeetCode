public class Solution
{
    public int MinPenalty(int period, int[] lights, int[] arrivalTime)
    {
        var light = lights.Max();
        return arrivalTime.Max(t => (t % period < light) ? 0 : period - t % period);
    }
}