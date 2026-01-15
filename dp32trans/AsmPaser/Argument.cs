using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    public enum ArgumentType
    {
        Register,
        Variable,
        IntValue
    }

    public abstract class Argument
    {
        protected Argument(ArgumentType argumentType)
        {
            ArgumentType = argumentType;
        }

        public ArgumentType ArgumentType { get; }
    }

    public class RegisterArgument : Argument
    {
        public byte Num { get; }

        public RegisterArgument(byte num) : 
            base(ArgumentType.Register)
        {
            Num = num;
        }

        public override string ToString()
        {
            return $"{ArgumentType}: ${Num}";
        }
    }

    public class IntValueArgument : Argument
    {
        public int Value { get; }

        public IntValueArgument(int value) : 
            base(ArgumentType.IntValue)
        {
            Value = value;
        }

        public override string ToString()
        {
            return $"{ArgumentType}: {Value}";
        }
    }

    public enum ArgumentOffsetType
    {
        Register,
        Value
    }

    public class VariableArgument : Argument
    {
        public string Name { get; }
        public uint Address { get; }
        public uint Offset { get; }
        public ArgumentOffsetType OffsetType { get; }

        public VariableArgument(
            string name,
            uint address, 
            uint offset, 
            ArgumentOffsetType offsetType) : base(ArgumentType.Variable)
        {
            Name = name;
            Address = address;
            Offset = offset;
            OffsetType = offsetType;
        }

        public override string ToString()
        {
            return $"{ArgumentType} '{Name}': Address={Address.AsHexCode()} ({Address}), Offset={Offset}, OffsetTypeType={OffsetType}";
        }
    }
}
