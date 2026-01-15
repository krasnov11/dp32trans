namespace dp32trans.cli
{
    internal static class Utils
    {
        public static void PrintContent(string text)
        {
            var count = 0;
            var lines = text.Split('\n');
            foreach (var line in lines)
            {
                ++count;
                Console.WriteLine($"{count,5}|  {line.TrimEnd()}");
            }
        }
    }
}
