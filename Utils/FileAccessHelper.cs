namespace jcaillaguaS5online.Utils
{
    public class FileAccessHelper
    {
        public static string GetFolderPath(string filename)
        {
            return System.IO.Path.Combine(FileSystem.AppDataDirectory, filename);
        }
    }
}
