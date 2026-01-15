using dp32trans.AsmPaser;
using dp32trans.Models;

namespace dp32trans.Test
{
    [TestFixture]
    public class CodeGenTest
    {
        [Test]
        public void GenAluCmdsTest()
        {
            var gen = new CodeGen(new List<uint>());

            gen.AluCmd(OpCodesAlu.Add, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.Sub, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.Mul, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.Div, 1, 2, 3);

            byte r3 = 250;
            gen.AluCmd(OpCodesAlu.Add, 1, 2, r3);

            gen.AluCmd(OpCodesAlu.AddQuick, 11, 12, 13);
            gen.AluCmd(OpCodesAlu.SubQuick, 11, 12, 13);
            gen.AluCmd(OpCodesAlu.MulQuick, 128, 150, 33);
            gen.AluCmd(OpCodesAlu.DivQuick, 1, 2, 3);

            sbyte i8 = -123;
            gen.AluCmd(OpCodesAlu.AddQuick, 1, 2, (byte)i8);

            i8 = -128;
            gen.AluCmd(OpCodesAlu.SubQuick, 1, 2, (byte)i8);

            gen.AluCmd(OpCodesAlu.And, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.Or, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.Xor, 1, 2, 3);
            gen.AluCmd(OpCodesAlu.LogicMask, 1, 2, 3);

            Console.WriteLine(gen.ToString());
        }

        [Test]
        public void ConvertTest()
        {
            int i = -128;
            sbyte b = (sbyte)i;
            Assert.That(b, Is.EqualTo(sbyte.MinValue));

            i = -1;
            uint ui = (uint)i;
            Assert.That(ui, Is.EqualTo(uint.MaxValue));
        }
    }
}
