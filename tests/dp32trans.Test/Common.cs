using System.Text;

namespace dp32trans.Test
{
    public static class Common
    {
        public static readonly string AppDir = Directory.GetParent(typeof(Common).Assembly.Location)!.FullName;

        public static StreamReader CreateStreamReader(string path, Encoding? enc = null)
        {
            var filePath = Path.Combine(AppDir, path);
            var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 0x1000, FileOptions.Asynchronous);
            var reader = new StreamReader(fs, enc ?? Encoding.UTF8);
            return reader;
        }

        public static string GetFullPath(string relevantPath)
        {
            var path = Path.Combine(relevantPath.Split('/'));
            return Path.Combine(AppDir, path);
        }

        public static void PrintContent(string text)
        {
            var count = 0;
            var lines = text.Split('\n');
            foreach (var line in lines)
            {
                ++count;
                Console.WriteLine($"{count, 5}|  {line.TrimEnd()}");
            }
        }
    }
}
