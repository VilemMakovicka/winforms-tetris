/// <summary>
/// Contains layers of screen items and merges them into one single layer allowing the renderer to take any point on screen and render the top layer.
/// </summary>
public class WindowContents {
    private Vector2Int size;
    public Vector2Int Size => size;
    private readonly List<(int priority, Vector2Int position, ScreenItem content)> layers;

    public void AddScreenItem(Vector2Int position, ScreenItem screenItem, int yPosition) {
        layers.Add((yPosition, position, screenItem));
    }

    public string Get(Vector2Int position) {
        string output = "  ";
        int currentPriority = -1;

        foreach(var layer in layers) {
            if (layer.content.Contains(position - layer.position) && layer.priority > currentPriority) {
                output = layer.content.Get(position - layer.position);
                currentPriority = layer.priority;
            }
        }

        return output;
    }

    public WindowContents() {
        size = (Console.WindowWidth/2, Console.WindowHeight);
        layers = [];
    }
}