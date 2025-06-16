public class SnakeGame
{
    readonly int width;
    readonly int height;
    Memory<int[]> food;
    readonly Snake snake = new();

    public SnakeGame(int width, int height, int[][] food)
    {
        this.food = new Memory<int[]>(food);
        this.width = width;
        this.height = height;
        snake.MoveHead(default);
    }

    public int Move(string direction)
    {
        if (!GetNextCell(direction, out var next))
            return -1;

        if (!FoundFood(next))
            snake.MoveTail();

        if (!snake.MoveHead(next))
            return -1;

        return snake.Score;
    }

    public bool GetNextCell(string direction, out Cell next)
    {
        var (row, col) = snake.Head;
        next = direction switch
        {
            "R" => new(row, col + 1),
            "L" => new(row, col - 1),
            "D" => new(row + 1, col),
            "U" => new(row - 1, col),
        };

        return next.Row >= 0 && next.Row < height
            && next.Col >= 0 && next.Col < width;
    }

    public bool FoundFood(Cell next)
    {
        var found = false;
        if (!food.IsEmpty)
            found = food.Span[0][0] == next.Row && food.Span[0][1] == next.Col;
        
        if (found)
            food = food.Slice(1);
        
        return found;
    }
}

public class Snake
{
    readonly Queue<Cell> queue = new();
    readonly HashSet<Cell> occupied = new();

    public Cell Head { get; private set; }
    public int Score => queue.Count - 1;

    public bool MoveHead(Cell next)
    {
        if (occupied.Contains(next))
            return false;

        queue.Enqueue(next);
        occupied.Add(next);
        Head = next;
        return true;
    }

    public void MoveTail()
    {
        var tail = queue.Dequeue();
        occupied.Remove(tail);
    }
}

public record struct Cell(int Row, int Col);