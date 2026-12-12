namespace PersonalFinanceManager.UI;

public class MenuItem
{
    public MenuItem(string key, string title, Action action)
    {
        Key = key;
        Title = title;
        Action = action;
    }

    public string Key { get; }

    public string Title { get; }

    public Action Action { get; }
}
