namespace dp32trans.AsmPaser
{
    public enum AsmCommands
    {
        /// <summary>
        /// Нет операции
        /// </summary>
        nop = 0,

        add = 1,
        sub,
        mul,
        div,
        and,
        or,
        xor,
        mask,

        /// <summary>
        /// безусловны переход
        /// </summary>
        jmp = 10,

        /// <summary>
        /// переход если результат не 0
        /// </summary>
        jnz,

        /// <summary>
        /// переход если результат больше/равен 0
        /// </summary>
        jgze,

        /// <summary>
        /// переход если результат больше 0
        /// </summary>
        jgz,

        /// <summary>
        /// переход если результат равен 0
        /// </summary>
        jz,

        /// <summary>
        /// переход если результат меньше 0
        /// </summary>
        jlz,

        /// <summary>
        /// переход если результат меньше/равен 0
        /// </summary>
        jlze,

        mov = 20
    }
}
