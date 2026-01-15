using dp32trans.AsmPaser;
using System.Text;

namespace dp32trans.Models
{
    public class Dp32Decompiler
    {
        private readonly IReadOnlyDictionary<int, uint> _literals;
        private readonly IReadOnlyDictionary<string, Variable> _vars;
        private readonly IReadOnlyDictionary<string, uint> _marks;
        private readonly IReadOnlyList<uint> _codes;
        

        public Dp32Decompiler(
            IReadOnlyDictionary<int, uint> literals,
            IReadOnlyDictionary<string, Variable> vars,
            IReadOnlyDictionary<string, uint> marks,
            IReadOnlyList<uint> codes)
        {
            _literals = literals;
            _vars = vars;
            _marks = marks;
            _codes = codes;
        }

        public string Decompile(Func<uint, uint, string, string> formatLine)
        {
            var variablesOnAddress = _vars.ToDictionary(x => x.Value.Address, x => x.Value);
            var literalOnAddress = _literals.ToDictionary(x => x.Value, x => x.Key);

            const int startData = 3;
            var dataLen = literalOnAddress.Count;
            foreach (var (key, value) in variablesOnAddress)
            {
                dataLen += value.Length;
            }
            var startCode = startData + dataLen;
            
            var marksOnAddress = new Dictionary<uint, List<string>>();
            foreach (var (key, value) in _marks)
            {
                if (!marksOnAddress.TryGetValue(value, out var list))
                {
                    list = new List<string>();
                    marksOnAddress.Add(value, list);
                }
                list.Add(key);
            }

            var sb = new StringBuilder();
            var nextDisp = false;
            for (var i = 0; i < _codes.Count; ++i)
            {
                var command = _codes[i];

                if (i < startData || i >= startCode)
                {
                    if (nextDisp)
                    {
                        sb.AppendLine(formatLine((uint)i, command, $"disp32: {command.AsHexCode()} ({command})"));
                        nextDisp = false;
                        continue;
                    }

                    // code

                    var r2 = (byte)command & 0xFF;
                    var r1 = (byte)(command >> 8) & 0xFF;
                    var r3 = (byte)(command >> 16) & 0xFF;
                    var opCode = (Dp32OpCodes)(command >> 24);

                    switch (opCode)
                    {
                        case Dp32OpCodes.add:
                        case Dp32OpCodes.subtract:
                        case Dp32OpCodes.multiply:
                        case Dp32OpCodes.divide:
                        case Dp32OpCodes.logical_and:
                        case Dp32OpCodes.logical_or:
                        case Dp32OpCodes.logical_xor:
                        case Dp32OpCodes.logical_mask:
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} r{r3}, r{r1}, r{r2}"));
                            break;

                        case Dp32OpCodes.add_quick:
                        case Dp32OpCodes.subtract_quick:
                        case Dp32OpCodes.multiply_quick:
                        case Dp32OpCodes.divide_quick:
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} r{r3}, r{r1}, {(sbyte)r2}"));
                            break;

                        case Dp32OpCodes.load:   // r3 <- M[r1+disp32]
                            // op r3 r1 XXXX
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} r{r3} <- M[ r{r1} + disp32 ]"));
                            nextDisp = true;
                            break;

                        case Dp32OpCodes.store:  // M[r1+disp32] <- r3
                            // op r3 r1 XXXX
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} M[ r{r1} + disp32 ] <- r{r3}"));
                            nextDisp = true;
                            break;

                        case Dp32OpCodes.load_quick: // r3 <- M[r1+i8]
                            // op r3 r1 i8
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} r{r3} <- M[ r{r1} + ({(sbyte)r2}) ]"));
                            break;

                        case Dp32OpCodes.store_quick: // M[r1+i8] <- r3
                            // op r3 r1 i8
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} M[ r{r1} + ({(sbyte)r2}) ] <- r{r3}"));
                            break;

                        case Dp32OpCodes.branch:
                            // op xxxx_ivnz XXXX XXXX
                            // disp32

                            // if <условие> then PC <- PC + disp32

                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} {r3:X}"));
                            nextDisp = true;
                            break;

                        case Dp32OpCodes.branch_quick:
                            // op xxxx ivnz XXXX i8

                            // if <условие> then PC <- PC + i8
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} {r3:X} {(sbyte)r2}"));
                            break;
                        case Dp32OpCodes.branch_indexed:
                            // op xxxx  ivnz r1 XXXX
                            // disp32

                            // if <условие> then PC <- r1 + disp32
                            sb.AppendLine(formatLine((uint)i, command, $"{opCode} {r3:X} r{r1}"));
                            nextDisp = true;
                            break;

                        default:
                            sb.AppendLine(formatLine((uint)i, command, "Unknown command"));
                            break;
                    }
                }
                else
                {
                    // data
                    if (literalOnAddress.TryGetValue((uint)i, out var v))
                    {
                        sb.AppendLine(formatLine((uint)i, command, $"Literal {v}"));
                    }
                    else if (variablesOnAddress.TryGetValue((uint)i, out var variable))
                    {
                        sb.AppendLine(formatLine((uint)i, command, $"Variable '{variable.Name}' (len = {variable.Length})"));
                    }
                    else
                    {
                        sb.AppendLine(formatLine((uint)i, command, $""));
                    }
                }
            }

            return sb.ToString();
        }
    }
}
