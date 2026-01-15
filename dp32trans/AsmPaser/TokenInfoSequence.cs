using dp32trans.Abstractions;
using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    public class TokenInfoSequence : ITokenInfoSequence
    {
        private readonly IScanner _scanner;
        private int _currentPos = -1;
        private readonly List<TokenInfo> _tokens = new List<TokenInfo>();

        public TokenInfoSequence(IScanner scanner)
        {
            _scanner = scanner ?? throw new ArgumentNullException(nameof(scanner));
        }

        public async Task<bool> NextAsync()
        {
            var tmp = _currentPos + 1;

            if (tmp < _tokens.Count)
            {
                _currentPos = tmp;
                return true;
            }

            if (await _scanner.ReadNextTokenAsync())
            {
                _tokens.Add(new TokenInfo(
                    _scanner.Token,
                    _scanner.TokenValue,
                    _scanner.TokenLine,
                    _scanner.TokenPosInLine,
                    _scanner.SpacesBeforeToken));

                ++_currentPos;
                return true;
            }

            return false;
        }

        public int SequencePos => _currentPos;

        private TokenInfo? Current
        {
            get
            {
                if (_currentPos < _tokens.Count && _currentPos >=0)
                    return _tokens[_currentPos];
                return null;
            }
        }

        public bool MoveToPrev()
        {
            if (_currentPos >= 0)
            {
                --_currentPos;
                return true;
            }

            return false;
        }

        public void MoveToStart()
        {
            _currentPos = -1;
        }

        public int TokenLine => Current?.TokenLine ?? 0;
        public int TokenPosInLine => Current?.TokenPosInLine ?? 0;
        public Token Token => Current?.Token ?? Token.None;
        public string? TokenValue => Current?.TokenValue;
        public bool SpacesBeforeToken => Current?.SpacesBeforeToken ?? false;

        public void Dispose()
        {
            _scanner.Dispose();
        }
    }
}
