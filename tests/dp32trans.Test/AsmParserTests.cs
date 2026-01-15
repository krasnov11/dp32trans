using dp32trans.Abstractions;
using dp32trans.AsmPaser;
using dp32trans.Models;

namespace dp32trans.Test
{
    [TestFixture]
    public class AsmParserTests
    {
        static AsmParserTests()
        {
            
        }

        [TestCase("", false)]
        [TestCase("\n\n.data .code", true)]
        [TestCase("\n\n.data add", false)]
        [TestCase("\n\n.data addwa .code", true)]
        [TestCase("\n\n.data addwa {1} .code", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw1 {11,12,13}, as .code", false)]
        [TestCase("\n\n.data1", false)]
        [TestCase("\n\n.", false)]
        [TestCase("\n\n", false)]

        [TestCase("\n\n.data .data", false)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2 : nop", false)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m1:", false)]

        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: jmp m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: jmp1", false)]

        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jmp m2", true)]
        public async Task ParseSectionsTest(string text, bool success)
        {
            using var scaner = new Scanner(new StringReader(text)) as IScanner;
            var codes = new List<uint>();
            var codeGen = new CodeGen(codes);

            var parser = new AsmParser(scaner, codeGen, TestLogger.Instance);

            var result = await parser.ParseAsync();
            Console.WriteLine(codeGen.ToString());
            Assert.That(result, Is.EqualTo(success));
        }

        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jmp m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jnz m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jgze m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jgz m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jz m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jlz m2", true)]
        [TestCase("\n\n.data addw1 {1,2,3}, addw2 {11,12,13}, as .code m1: m2: nop nop jlze m2", true)]
        public async Task ParseJumpTest2(string text, bool success)
        {
            Console.WriteLine(text);
            Console.WriteLine("--------------------------------");


            using var scaner = new Scanner(new StringReader(text)) as IScanner;
            var codes = new List<uint>();
            var codeGen = new CodeGen(codes);

            var parser = new AsmParser(scaner, codeGen, TestLogger.Instance);

            var result = await parser.ParseAsync();
            Console.WriteLine(codeGen.ToString());
            Assert.That(result, Is.EqualTo(success));
        }

        [TestCase("code/empty.dp32", false)]
        [TestCase("code/01.dp32", true)]
        [TestCase("code/02.dp32", true)]
        [TestCase("code/03.dp32", true)]
        [TestCase("code/04.dp32", true)]
        [TestCase("code/05.dp32", true)]
        [TestCase("code/06_j.dp32", true)]
        [TestCase("code/bucket_sort.dp32", true)]
        [TestCase("code/bucket_sort_with_nop.dp32", true)]
        public async Task ParseFile(string relevantPath, bool success)
        {
            var path = Common.GetFullPath(relevantPath);

            Console.WriteLine(path);
            Console.WriteLine("-----------------------");
            Console.WriteLine("");

            using var reader = Common.CreateStreamReader(path);
            var text = await reader.ReadToEndAsync();
            Common.PrintContent(text);

            Console.WriteLine("");
            Console.WriteLine("-----------------------");
            Console.WriteLine("");

            using var scanner = new Scanner(new StringReader(text)) as IScanner;
            var codes = new List<uint>();
            var codeGen = new CodeGen(codes);
            var parser = new AsmParser(scanner, codeGen, TestLogger.Instance);
            var result = await parser.ParseAsync();

            Console.WriteLine("");
            Console.WriteLine("-----------------------");
            Console.WriteLine("");

            /*Console.WriteLine(codeGen.ToString());
            Assert.That(result, Is.EqualTo(success));

            Console.WriteLine("");
            Console.WriteLine("-----------------------");
            Console.WriteLine("");

            int count = 0;
            foreach (var code in codes)
            {
                var index = $"16#{count:X}#";
                Console.WriteLine($"{index,18} => X\"{code.AsHexCode()}\",  -- ({count})");
                count++;
            }

            Console.WriteLine("");
            Console.WriteLine("-----------------------");
            Console.WriteLine("");*/

            var marks = parser.GetMarks();
            var literals = parser.GetIntLiterals();
            var vars = parser.GetVariables();

            var decompiler = new Dp32Decompiler(literals, vars, marks, codes);

            Console.WriteLine(decompiler.Decompile(
                (uint address, uint code, string decompiled) =>
                {
                    //var hex = $"{address.ToString("X").PadLeft(4, '0')}";
                    return $"{address,18} => X\"{code.AsHexCode()}\",  -- [{address.AsHexCode()}] {decompiled}";
                }));
        }
    }
}
