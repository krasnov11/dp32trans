namespace dp32trans.Models
{
    public enum Dp32OpCodes : byte
    {
        add = 0x00,
        subtract = 0x01,
        multiply = 0x02,
        divide = 0x03,
        add_quick = 0x10,
        subtract_quick = 0x11,
        multiply_quick = 0x12,
        divide_quick = 0x13,

        logical_and = 0x04,
        logical_or = 0x05,
        logical_xor = 0x06,
        logical_mask = 0x07,

        load = 0x20,
        store = 0x21,
        load_quick = 0x30,
        store_quick = 0x31,

        branch = 0x40,
        branch_quick = 0x50,
        branch_indexed = 0x41,
    }
}
