namespace PersonalFinanceManager.Utilities;

public static class AppPaths
{
    private const string DataFolderName = "data";
    private const string SolutionFileName = "PersonalFinanceManager.sln";

    public static string TransactionsFile => Path.Combine(GetDataFolder(), "transactions.json");

    public static string BudgetsFile => Path.Combine(GetDataFolder(), "budgets.json");

    public static string SettingsFile => Path.Combine(GetDataFolder(), "settings.json");

    public static string GetDataFolder()
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, SolutionFileName)))
            {
                return Path.Combine(directory.FullName, DataFolderName);
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, DataFolderName);
    }
}
