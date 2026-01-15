

using System.Text;
using dp32trans.Abstractions;
using dp32trans.AsmPaser;
using dp32trans.cli;
using dp32trans.Models;

if (args?.Length != 1)
{
    Console.WriteLine("dp32trans.cli.exe <input_file>");
    return;
}

try
{
    var path = args[0];

    Console.WriteLine(path);
    Console.WriteLine("-----------------------");
    Console.WriteLine("");

    using var reader = new StreamReader(path, Encoding.UTF8);
    var text = await reader.ReadToEndAsync();
    Utils.PrintContent(text);

    Console.WriteLine("");
    Console.WriteLine("-----------------------");
    Console.WriteLine("");

    using var scanner = new Scanner(new StringReader(text)) as IScanner;
    var codes = new List<uint>();
    var codeGen = new CodeGen(codes);
    var parser = new AsmParser(scanner, codeGen, CliLogger.Instance);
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

    uint codeAddress = 0;
    Console.WriteLine(decompiler.Decompile(
        (uint address, uint code, string decompiled) =>
        {
            string? prefix = null;
            switch (address)
            {
                case 0:
                    prefix = $"{Environment.NewLine}                -- jump to the code section{Environment.NewLine}";
                    break;
                case 2:
                    codeAddress = code;
                    break;
                case 3:
                    prefix = $"{Environment.NewLine}                -- data section{Environment.NewLine}";
                    break;
                default:
                    if (codeAddress == address)
                        prefix = $"{Environment.NewLine}                -- code section{Environment.NewLine}";
                    break;
            }
            return $"{prefix}{address,18} => X\"{code.AsHexCode()}\",  -- [{address.AsHexCode()}] {decompiled}";
        }));
}
catch (Exception e)
{
    Console.WriteLine(e);
}
