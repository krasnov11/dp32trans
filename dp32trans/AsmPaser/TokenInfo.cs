using dp32trans.Abstractions;
using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    public class TokenInfo : ITokenInfo
    {
        /// <summary>
        /// Информация о токене
        /// </summary>
        /// <param name="token">Токен</param>
        /// <param name="tokenValue">Значение токена</param>
        /// <param name="tokenLine"></param>
        /// <param name="tokenPosInLine"></param>
        /// <param name="spacesBeforeToken"></param>
        public TokenInfo(Token token, string? tokenValue, int tokenLine, int tokenPosInLine, bool spacesBeforeToken)
        {
            Token = token;
            TokenValue = tokenValue;
            TokenLine = tokenLine;
            TokenPosInLine = tokenPosInLine;
            SpacesBeforeToken = spacesBeforeToken;
        }

        public Token Token { get; }
        public string? TokenValue { get; }
        public bool SpacesBeforeToken { get; }
        public int TokenLine { get; }
        public int TokenPosInLine { get; }
    }
}
