public class Solution
{
    public int HouseCount(Street street, int k)
    {
        var result = 0;
        street.OpenDoor();

        for (var i = 1; i <= k; i++)
        {
            street.MoveRight();

            if (street.IsDoorOpen())
            {
                street.CloseDoor();
                result = i;
            }
        }

        return result;
    }
}