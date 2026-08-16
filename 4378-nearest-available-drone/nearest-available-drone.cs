public class Solution
{
    public int NearestDrone(int[][] drones, int[] target)
    {
        var tx = target[0];
        var ty = target[1];
        var resultIndex = -1;
        var minDistance = int.MaxValue;

        for (var i = 0; i < drones.Length; i++)
        {
            var x = drones[i][0];
            var y = drones[i][1];
            var range = drones[i][2];
            var distX = Math.Abs(tx - x);
            var distY = Math.Abs(ty - y);
            var distance = distX + distY;

            if (distance <= range &&
                distance < minDistance)
            {
                resultIndex = i;
                minDistance = distance;
            }
        }

        return resultIndex;
    }
}