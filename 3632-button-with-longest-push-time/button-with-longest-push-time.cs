public class Solution
{
    public int ButtonWithLongestTime(int[][] events)
    {
        var buttonIndex = int.MaxValue;
        var pushTime = int.MinValue;
        var lastTime = 0;

        foreach (var @event in events)
        {
            var index = @event[0];
            var time = @event[1];

            if (time - lastTime > pushTime ||
                time - lastTime == pushTime && index < buttonIndex)
            {
                buttonIndex = index;
                pushTime = time - lastTime;
            }

            lastTime = time;
        }

        return buttonIndex;        
    }
}