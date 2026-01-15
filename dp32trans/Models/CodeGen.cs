using System.Text;
using dp32trans.Abstractions;
using dp32trans.AsmPaser;

namespace dp32trans.Models
{
    public class CodeGen : ICodeGen
    {
        private readonly List<uint> _codes = new();

        public CodeGen(List<uint> codes)
        {
            _codes = codes ?? throw new ArgumentNullException(nameof(codes));
        }

        /// <summary>
        /// Сгенерировать команду АЛУ
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="r2i8">Регистр2 / байт (со знаком)</param>
        /// <returns>Адрес сгенерированной команды</returns>
        public uint AluCmd(OpCodesAlu opCode, byte r3, byte r1, byte r2i8)
        {
            var i = PeekNextAddress();

            uint code = (uint)opCode << 24;

            code |= (uint)r3 << 16;
            code |= (uint)r1 << 8;
            code |= r2i8;

            _codes.Add(code);

            return (uint)i;
        }

        /// <summary>
        /// Сгенерировать команду Load/Store
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="disp32">Смещение</param>
        /// <returns>Адрес начала команды</returns>
        public uint MemCmd(OpCodesMem opCode, byte r3, byte r1, uint disp32)
        {
            var i = PeekNextAddress();

            uint code = (uint)opCode << 24;
            code |= (uint)r3 << 16;
            code |= (uint)r1 << 8;

            _codes.Add(code);
            _codes.Add(disp32);

            return (uint)i;
        }

        /// <summary>
        /// Сгенерировать команду Load/Store
        /// </summary>
        /// <param name="opCode">Код операции</param>
        /// <param name="r3">Регистр3</param>
        /// <param name="r1">Регистр1</param>
        /// <param name="i8">Смещение (+/-)</param>
        /// <returns>Адрес начала команды</returns>
        public uint MemQuickCmd(OpCodesMemQuick opCode, byte r3, byte r1, sbyte i8)
        {
            var i = PeekNextAddress();

            uint code = (uint)opCode << 24;
            code |= (uint)r3 << 16;
            code |= (uint)r1 << 8;
            code |= (byte)i8;

            _codes.Add(code);

            return (uint)i;
        }

        /// <summary>
        /// Длинный относительный переход по условию<br/>
        /// if (cond) PC = PC + disp32
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="disp32"></param>
        /// <returns></returns>
        public uint BranchCmd(BranchCondition cond, int disp32)
        {
            var i = PeekNextAddress();

            uint code = (uint)OpCodesBranch.Branch << 24;
            code |= (uint)cond << 16;

            _codes.Add(code);
            _codes.Add((uint)disp32);

            return (uint)i;
        }

        /// <summary>
        /// Короткий относительный переход по условию<br/>
        /// if (cond) PC = PC + i8
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="i8"></param>
        /// <returns></returns>
        public uint BranchQuickCmd(BranchCondition cond, sbyte i8)
        {
            var i = PeekNextAddress();

            uint code = (uint)OpCodesBranch.BranchQuick << 24;
            code |= (uint)cond << 16;
            code |= (byte)i8;

            _codes.Add(code);

            return (uint)i;
        }

        /// <summary>
        /// Переход по индексу<br/>
        /// if (cond) PC = r1 + disp32
        /// </summary>
        /// <param name="cond"></param>
        /// <param name="r1"></param>
        /// <param name="disp32"></param>
        /// <returns></returns>
        public uint BranchIndexedCmd(BranchCondition cond, byte r1, uint disp32)
        {
            var i = PeekNextAddress();

            uint code = (uint)OpCodesBranch.BranchIndexed << 24;
            code |= (uint)cond << 16;
            code |= (uint)r1 << 8;

            _codes.Add(code);
            _codes.Add(disp32);

            return (uint)i;
        }

        public uint SetValueToNext(int value)
        {
            return SetValueToNext((uint)value);
        }

        public uint SetValueToNext(uint value)
        {
            var i = PeekNextAddress();
            var code = value;
            _codes.Add(code);
            return i;
        }

        public void SetValue(uint address, int value)
        {
            _codes[(int)address] = (uint)value;
        }

        public void SetValue(uint address, uint value)
        {
            _codes[(int)address] = value;
        }

        public uint PeekNextAddress()
        {
            return (uint)_codes.Count;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();

            uint address = 0;
            foreach (var code in _codes)
            {
                sb
                    .AppendFormat("{0,7}: ", address.AsHexCode())
                    .AppendLine(code.AsHexCode());
                ++address;
            }

            return sb.ToString();
        }
    }
}
