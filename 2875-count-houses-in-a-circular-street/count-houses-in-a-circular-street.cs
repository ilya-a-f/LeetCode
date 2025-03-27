public class Solution
{
    public int HouseCount(Street street, int k)
    {
        var result = 0;
        street.OpenDoor();

        for (var i = 0; i < k; i++)
        {
            street.MoveRight();

            if (street.IsDoorOpen())
            {
                street.CloseDoor();
                result = i + 1;
            }
        }

        return result;
    }
}