namespace dp32trans.Models
{
    public enum Token
    {
        None = 0,
        Illegal = 1,

        Num,
        Id,
        Compare,
        Dot,
        Dollar,

        LeftSquareBracket,
        RightSquareBracket,

        LeftBraces,
        RightBraces,
        Assign,

        Colon,
        Comma,

        Plus,
        Minus,

        Percent
    }
}
