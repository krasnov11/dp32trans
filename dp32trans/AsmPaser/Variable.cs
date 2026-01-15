using dp32trans.Models;

namespace dp32trans.AsmPaser
{
    public class Variable
    {
        public Variable(uint address, string name, int length)
        {
            Name = name;
            Length = length;
            Address = address;
        }

        public string Name { get; }
        public int Length { get; }
        public uint Address { get; }

        public override string ToString()
        {
            return $"Name: '{Name}', Address: {Address.AsHexCode()} ({Address}), Length: {Length}";
        }
    }
}
