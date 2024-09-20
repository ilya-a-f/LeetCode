/**
 * Definition for a street.
 * class Street {
 *     public Street(int[] doors);
 *     public void OpenDoor();
 *     public void CloseDoor();
 *     public bool IsDoorOpen();
 *     public void MoveRight();
 *     public void MoveLeft();
 * }
 */
public class Solution
{
    public int HouseCount(Street street, int k)
    {
        for (var i = 0; i < k; i++)
        {
            street.CloseDoor();
            street.MoveRight();
        }
        
        street.OpenDoor();

        for (var i = 1; i <= k; i++)
        {
            street.MoveRight();
            if (street.IsDoorOpen())
                return i;
        }

        throw new InvalidOperationException("Unreachable code");
    }
}