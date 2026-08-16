public class Solution
{
    public int NearestDrone(int[][] drones, int[] target)
    {
        var resultIndex = -1;
        var resultDistance = int.MaxValue;
        var tx = target[0];
        var ty = target[1];

        for (var i = 0; i < drones.Length; i++)
        {
            var x = drones[i][0];
            var y = drones[i][1];
            var range = drones[i][2];
            var distance = Math.Abs(tx - x) + Math.Abs(ty - y);

            if (distance > range)
                continue;

            if (resultDistance > distance)
            {
                resultDistance = distance;
                resultIndex = i;
            }
        }

        return resultIndex;
    }
}