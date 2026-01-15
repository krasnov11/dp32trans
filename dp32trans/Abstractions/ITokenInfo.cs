using dp32trans.Models;

namespace dp32trans.Abstractions
{
    public interface ITokenInfo
    {
        int TokenLine { get; }
        int TokenPosInLine { get; }
        Token Token { get; }
        string? TokenValue { get; }

        /// <summary>
        /// Были ли пробельные символы перед токенов
        /// </summary>
        bool SpacesBeforeToken { get; }
    }
}
