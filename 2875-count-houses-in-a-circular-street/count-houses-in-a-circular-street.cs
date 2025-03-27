public class Solution
{
    public int HouseCount(Street street, int k)
    {
        var count = 0;
        street.OpenDoor();

        for (var i = 0; i < k; i++)
        {
            street.MoveRight();

            if (street.IsDoorOpen())
            {
                street.CloseDoor();
                count = i + 1;
            }
        }

        return count;
    }
}