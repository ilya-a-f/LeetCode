public class Solution
{
    public string TrafficSignal(int timer) => timer switch
    {
        0 => "Green",
        30 => "Orange",
        > 30 and <= 90 => "Red",
        _ => "Invalid"  
    };
}