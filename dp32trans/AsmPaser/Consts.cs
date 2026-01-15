using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    internal class Consts
    {
        public static class Sections
        {
            public const string Data = "data";
            public const string Code = "code";
        }

        public static readonly IReadOnlyDictionary<string, AsmCommands> Commands = 
            new Dictionary<string, AsmCommands>(Enum.GetValues<AsmCommands>()
                .Select(x => new KeyValuePair<string, AsmCommands>(x.ToString(), x)));

        public static readonly IReadOnlyDictionary<AsmCommands, BranchCondition> JmpCondition =
            new Dictionary<AsmCommands, BranchCondition>()
            {
                [AsmCommands.jmp] = BranchCondition.Jmp,
                [AsmCommands.jnz] = BranchCondition.Jnz,
                [AsmCommands.jgze] = BranchCondition.Jgze,
                [AsmCommands.jgz] = BranchCondition.Jgz,
                [AsmCommands.jz] = BranchCondition.Jz,
                [AsmCommands.jlz] = BranchCondition.Jlz,
                [AsmCommands.jlze] = BranchCondition.Jlze,
            };

        public static readonly IReadOnlyDictionary<AsmCommands, OpCodesAlu> AluCommands =
            new Dictionary<AsmCommands, OpCodesAlu>()
            {
                [AsmCommands.add] = OpCodesAlu.Add,
                [AsmCommands.sub] = OpCodesAlu.Sub,
                [AsmCommands.mul] = OpCodesAlu.Mul,
                [AsmCommands.div] = OpCodesAlu.Div,
                [AsmCommands.and] = OpCodesAlu.And,
                [AsmCommands.or] = OpCodesAlu.Or,
                [AsmCommands.xor] = OpCodesAlu.Xor,
                [AsmCommands.mask] = OpCodesAlu.LogicMask,
            };

        /// <summary>
        /// Регистры для внутреннего использования<br/>
        /// Пользователю запрещено использовать эти регистры
        /// </summary>
        public static class SpecRegisters
        {
            /// <summary>
            /// Регистр всегда равен 0
            /// </summary>
            public const byte Zero = 250;

            /// <summary>
            /// регистры используемые в аргументах
            /// </summary>
            public const byte R1 = 251;
            public const byte R2 = 252;
            public const byte R3 = 253;

            /// <summary>
            /// Временные данные
            /// </summary>
            public const byte Tmp1 = 254;
            public const byte Tmp2 = 255;
        }
    }
}
