namespace dp32trans.Abstractions
{
    public interface IDp32Logger
    {
        void Info(string message);
        void Warn(string message);
        void Error(string message);
    }
}
