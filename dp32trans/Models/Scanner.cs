using System.Text;
using dp32trans.Abstractions;

namespace dp32trans.Models
{
    public class Scanner : IScanner
    {
        private readonly char[] _buffer;
        private readonly TextReader _reader;
        private readonly Queue<char> _charQueue;
        private char _curChar = '\0';
        private string? _tokenValue;
        private Token _token;
        private int _tokenLine, _tokenPosOnLine;
        private bool _eof;
        private bool _spacesBeforeToken;

        public Scanner(TextReader reader)
        {
            _reader = reader ?? throw new ArgumentNullException(nameof(reader));
            _buffer = new char[1024];
            _charQueue = new Queue<char>(_buffer.Length);
            _tokenLine = 1;
            _tokenPosOnLine = 1;
            _eof = false;
            _token = Token.None;
            _curChar = (char)_reader.Read();
            _spacesBeforeToken = false;
        }

        private async Task<bool> LoadAsync()
        {
            if (_eof)
                return false;

            var read = await _reader.ReadAsync(_buffer, 0, _buffer.Length);
            for (var i = 0; i < read; ++i)
            {
                _charQueue.Enqueue(_buffer[i]);
            }

            _eof = read == 0;

            return !_eof;
        }

        protected async Task<bool> ReadNextCharAsync()
        {
            if (_charQueue.Count == 0)
            {
                if (!await LoadAsync())
                {
                    _curChar = '\0';
                    return false;
                }
            }

            _curChar = _charQueue.Dequeue();
            OnGotNextChar();
            return true;
        }

        public int TokenLine => _tokenLine;
        public int TokenPosInLine => _tokenPosOnLine;
        public bool SpacesBeforeToken => _spacesBeforeToken;

        protected async Task<char?> TryPeekCharAsync()
        {
            if (_charQueue.Count == 0)
            {
                if (!await LoadAsync())
                    return null;
            }

            return _charQueue.Peek();
        }

        protected char CurrentChar => _curChar;

        public Token Token => _token;
        public string? TokenValue => _tokenValue;

        public async Task<bool> ReadNextTokenAsync()
        {
            _tokenValue = null;
            _spacesBeforeToken = await SkipSpacesAsync();

            // Comments
            while (_curChar == '/')
            {
                if (!await ReadNextCharAsync())
                {
                    _token = Token.Illegal;
                    return false;
                }

                switch (_curChar)
                {
                    case '/':
                        while (await ReadNextCharAsync() && _curChar != '\n') ;
                        _spacesBeforeToken = await SkipSpacesAsync();
                        break;
                }
            }

            if (char.IsAsciiLetter(_curChar))
            {
                // Id

                var sb = new StringBuilder();
                sb.Append(_curChar);

                while (await ReadNextCharAsync()
                       && (char.IsAsciiLetterOrDigit(_curChar) || _curChar == '_'))
                {
                    sb.Append(_curChar);
                }

                _tokenValue = sb.ToString();
                _token = Token.Id;
            }
            else if (char.IsAsciiDigit(_curChar))
            {
                // Num

                var sb = new StringBuilder();
                sb.Append(_curChar);

                while (await ReadNextCharAsync()
                       && char.IsAsciiDigit(_curChar))
                {
                    sb.Append(_curChar);
                }

                if (char.IsAsciiLetter(_curChar))
                    return false;

                _tokenValue = sb.ToString();
                _token = Token.Num;
            }
            else
            {
                _tokenValue = $"{_curChar}";

                switch (_curChar)
                {
                    case '[': _token = Token.LeftSquareBracket; break;
                    case ']': _token = Token.RightSquareBracket; break;
                    case ':': _token = Token.Colon; break;
                    case '$': _token = Token.Dollar; break;
                    case '.': _token = Token.Dot; break;
                    case ',': _token = Token.Comma; break;
                    case '{': _token = Token.LeftBraces; break;
                    case '}': _token = Token.RightBraces; break;
                    case '+': _token = Token.Plus; break;
                    case '-': _token = Token.Minus; break;
                    case '%': _token = Token.Percent; break;

                    case '>':
                    case '<':
                    case '=':
                        {
                            var next = await TryPeekCharAsync();
                            if (next == '=')
                            {
                                _token = Token.Compare;
                                _tokenValue = $"{_curChar}{next.Value}";
                                await ReadNextCharAsync(); // get peaked
                            }
                            else
                            {
                                if (_curChar == '=')
                                {
                                    _token = Token.Assign;
                                }
                                else
                                {
                                    _token = Token.Compare;
                                }
                            }
                        }
                        break;

                    case '!':
                        {
                            if (!await ReadNextCharAsync())
                                return false;

                            if (_curChar != '=')
                                return false;

                            _token = Token.Compare;
                            _tokenValue = "!=";
                        }
                        break;

                    default:
                        if (_curChar == '\u0000')
                            return false;

                        _token = Token.Illegal;
                        break;
                }

                await ReadNextCharAsync();
            }

            return true;
        }

        /// <summary>
        /// Пропуск пробельных символов
        /// </summary>
        /// <returns>true - пробельные символы были пропущены, false - пробельных символов не было</returns>
        private async Task<bool> SkipSpacesAsync()
        {
            var hasWs = false;
            while (char.IsWhiteSpace(_curChar))
            {
                hasWs = true;
                var readResult = await ReadNextCharAsync();
                if (!readResult)
                    return true;
            }

            return hasWs;
        }

        private void OnGotNextChar()
        {
            if (_curChar == '\n')
            {
                ++_tokenLine;
                _tokenPosOnLine = 1;
            }
            else
            {
                ++_tokenPosOnLine;
            }
        }

        public void Dispose()
        {
            _reader.Dispose();
        }
    }
}
