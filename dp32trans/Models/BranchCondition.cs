namespace dp32trans.Models
{
    /// <summary>
    /// Условия сравнения
    /// </summary>
    public enum BranchCondition
    {
        /*
branch cond

  cond       ivnz   HEX
(res == 0)   1001    9
(res != 0)   0001    1
(res <  0)   1010    A
(res >= 0)   0010    2
(res <= 0)   1011    B
(res >  0)   0011    3
         */

        /// <summary>
        /// jump without condition
        /// </summary>
        Jmp = 0,

        /// <summary>
        /// (res != 0)   0001    1
        /// </summary>
        Jnz = 0x1,

        /// <summary>
        /// (res >= 0)   0010    2
        /// </summary>
        Jgze = 0x2,

        /// <summary>
        /// (res >  0)   0011    3
        /// </summary>
        Jgz = 0x3,

        /// <summary>
        /// (res == 0)   1001    9
        /// </summary>
        Jz = 0x9,

        /// <summary>
        /// (res <  0)   1010    A
        /// </summary>
        Jlz = 0xA,

        /// <summary>
        /// (res <= 0)   1011    B
        /// </summary>
        Jlze = 0xB,
    }
}
