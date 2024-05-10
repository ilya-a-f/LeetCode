public class ParkingSystem
{
    private enum Size { Big = 1, Medium = 2, Small = 3 };

    private readonly Dictionary<Size, int> Spaces = new();

    public ParkingSystem(int big, int medium, int small)
    {
        Spaces[Size.Big] = big;
        Spaces[Size.Medium] = medium;
        Spaces[Size.Small] = small;
    }
    
    public bool AddCar(int carType) =>
        Enum.IsDefined(typeof(Size), carType) &&
            (Spaces[(Size)carType] -= 1) >= 0;
}