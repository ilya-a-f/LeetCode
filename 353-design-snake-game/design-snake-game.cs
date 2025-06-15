public class SnakeGame
{
    readonly int width;
    readonly int height;
    readonly int[][] food;
    readonly Snake snake = new();

    public SnakeGame(int width, int height, int[][] food)
    {
        this.food = food;
        this.width = width;
        this.height = height;
    }

    public int Move(string direction)
    {
        if (!GetNextCell(direction, out var next))
            return -1;

        var ateFood = snake.TryEatFood(next, food);

        if (!snake.TryMakeMove(next))
            return -1;

        return snake.Score;
    }

    private bool GetNextCell(string direction, out Cell next)
    {
        var (r, c) = snake.Head;
        next = direction switch
        {
            "R" => new Cell(r, c + 1),
            "L" => new Cell(r, c - 1),
            "D" => new Cell(r + 1, c),
            "U" => new Cell(r - 1, c),
        };

        return next.Row >= 0 && next.Row < height
            && next.Col >= 0 && next.Col < width;
    }
}

public record struct Cell(int Row, int Col);

public class Snake
{
    readonly LinkedList<Cell> snake = new();
    readonly HashSet<Cell> occupied = new();

    public Cell Head => snake.First.Value;
    public int Score => snake.Count - 1;

    public Snake()
    {
        occupied.Add(new Cell(0, 0));
        snake.AddFirst(new Cell(0, 0));
    }

    public bool TryMakeMove(Cell next)
    {
        if (occupied.Contains(next))
            return false;

        snake.AddFirst(next);
        occupied.Add(next);
        return true;
    }

    public bool TryEatFood(Cell next, int[][] food)
    {
        if (Score is int score && score < food.Length &&
            food[score][0] == next.Row &&
            food[score][1] == next.Col)
            return true;

        var tail = snake.Last.Value;
        occupied.Remove(tail);
        snake.RemoveLast();
        return false;
    }
}