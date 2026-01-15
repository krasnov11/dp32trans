namespace dp32trans.Abstractions
{
    public interface IScanner : ITokenInfo, IDisposable
    {
        /// <summary>
        /// Прочитать след токен
        /// </summary>
        /// <returns></returns>
        Task<bool> ReadNextTokenAsync();
    }
}
