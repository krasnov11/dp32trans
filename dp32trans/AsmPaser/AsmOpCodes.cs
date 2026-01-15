namespace dp32trans.AsmPaser
{
    /// <summary>
    /// ALU OpCodes
    /// </summary>
    public enum OpCodesAlu : byte
    {
        /// <summary>
        /// r3 = r1 + r2
        /// </summary>
        Add = 0x00,

        /// <summary>
        /// r3 = r1 - r2
        /// </summary>
        Sub = 0x01,

        /// <summary>
        /// r3 = r1 * r2
        /// </summary>
        Mul = 0x02,

        /// <summary>
        /// r3 = r1 / r2
        /// </summary>
        Div = 0x03,


        /// <summary>
        /// r3 = r1 and r2
        /// </summary>
        And = 0x04,

        /// <summary>
        /// r3 = r1 or r2
        /// </summary>
        Or = 0x05,

        /// <summary>
        /// r3 = r1 xor r2
        /// </summary>
        Xor = 0x06,

        /// <summary>
        /// r3 = r1 and ~r2
        /// </summary>
        LogicMask = 0x07,


        /// <summary>
        /// r3 = r1 + i8
        /// </summary>
        AddQuick = 0x10,

        /// <summary>
        /// r3 = r1 - i8
        /// </summary>
        SubQuick = 0x11,

        /// <summary>
        /// r3 = r1 * i8
        /// </summary>
        MulQuick = 0x12,

        /// <summary>
        /// r3 = r1 / i8
        /// </summary>
        DivQuick = 0x13,
    }

    /// <summary>
    /// Memory OpCodes
    /// </summary>
    public enum OpCodesMem : byte
    {
        /// <summary>
        /// r3 = M[r1 + disp32]
        /// </summary>
        Load = 0x20,

        /// <summary>
        /// M[r1 + disp32] = r3
        /// </summary>
        Store = 0x21,
    }

    /// <summary>
    /// Memory OpCodes
    /// </summary>
    public enum OpCodesMemQuick : byte
    {
        /// <summary>
        /// r3 = M[r1 + i8]
        /// </summary>
        LoadQuick = 0x30,

        /// <summary>
        /// M[r1 + i8] = r3
        /// </summary>
        StoreQuick = 0x31,
    }

    /// <summary>
    /// Branch OpCodes 
    /// </summary>
    public enum OpCodesBranch : byte
    {
        /// <summary>
        /// if (cond) PC = PC + disp32
        /// </summary>
        Branch = 0x40,

        /// <summary>
        /// if (cond) PC = PC + i8
        /// </summary>
        BranchQuick = 0x50,

        /// <summary>
        /// if (cond) PC = r1 + disp32
        /// </summary>
        BranchIndexed = 0x41,
    }
}
