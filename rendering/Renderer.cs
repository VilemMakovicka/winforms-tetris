
public static class Renderer {
    private static WindowContents? _windowContents;
    public static WindowContents WindowContents {
        get {
            _windowContents ??= new();
            return _windowContents;
        }
    }

    public static void Render() {
        foreach (Vector2Int position in Vector2Int.Range(WindowContents.Size)) {
            Console.CursorVisible = false;
            Console.SetCursorPosition(position.x*2, position.y);
            Console.Write(WindowContents.Get(position));
        }
    }

    public static void Clear() {
        Console.Clear();
    }
}