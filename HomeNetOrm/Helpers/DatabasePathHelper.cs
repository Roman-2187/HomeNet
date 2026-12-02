namespace HomeNetOrm.Helpers
{
    public static class DatabasePathHelper
    {
        private static readonly string AppDataRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HomeNet");

#if DEBUG
        private static readonly string DbFolder = Path.Combine(AppDataRoot, "BD_Debug");
#else
        private static readonly string DbFolder = Path.Combine(AppDataRoot, "BD_Release");
#endif

        public static string GetDatabasePath(string dbFileName)
        {
            Directory.CreateDirectory(DbFolder);

            var fullPath = Path.Combine(DbFolder, dbFileName);

            if (!File.Exists(fullPath))
            {
                File.Create(fullPath).Dispose();
            }

            return fullPath;
        }
    }
}


