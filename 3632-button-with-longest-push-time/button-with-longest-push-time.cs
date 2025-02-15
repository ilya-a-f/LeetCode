public class Solution
{
    public int ButtonWithLongestTime(int[][] events)
    {
        var prevTime = 0;
        var result = (Time: int.MaxValue, Button: int.MaxValue);

        foreach (var @event in events)
        {
            var bttn = @event[0];
            var time = @event[1];

            if ((prevTime - time, bttn).CompareTo(result) < 0)
                result = (prevTime - time, bttn);

            prevTime = time;
        }

        return result.Button; 
    }
}