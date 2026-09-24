public class ScreenItem_Border : ScreenItem{
    public ScreenItem_Border(Vector2Int size) : base(size){
        foreach (Vector2Int position in Vector2Int.Range(size)) {
            if(position.y == 0) {
                if (position.x == 0) {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:0:0");
                } else if (position.x == size.x - 1) {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:0:2");
                } else {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:0:1");
                }
            } else if (position.y == size.y - 1){
                if (position.x == 0) {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:2:0");
                } else if (position.x == size.x - 1) {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:2:2");
                } else {
                    content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:2:1");
                }
            } else if (position.x == 0) {
                content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:1:0");
            } else if (position.x == size.x - 1) {
                content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:1:2");
            } else {
                content[position] = ConfigurationBridge.GetValue<string>("interface:border:symbol:1:1");
            }
        }
    }
}