/// <summary>
/// Two-dimensional collection of strings creating one item that can be displayed on screen.
/// </summary>
public class ScreenItem {
    Vector2Int size;
    protected Dictionary<Vector2Int, string?> content;
    protected List<(ScreenItem item, int yPosition)> contentModifiers;
    public ScreenItem(Vector2Int size){
        this.size = size;
        content = [];
        contentModifiers = [];
        foreach (Vector2Int position in Vector2Int.Range(size)) {
            content[position] = "*!";
        }
    }
    public bool Contains(Vector2Int key) {
        return content.ContainsKey(key);
    }

    public string Get(Vector2Int key) {
        content.TryGetValue(key, out string? output);

        if(contentModifiers.Count > 0) {
            int currentYPosition = -1;
            foreach(var (item, yPosition) in contentModifiers) {
                if(yPosition > currentYPosition) {
                    string modifierSymbol = item.Get(key);
                    if(modifierSymbol != "  ") output = modifierSymbol;
                }
            }
        }

        return output ?? "*!";
    }

    public void Set(Vector2Int key, string value) {
        if(Vector2Int.PositionIsWithinRange(key, size)) {
            content[key] = value;
        }
    }
}