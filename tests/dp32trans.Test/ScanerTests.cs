using dp32trans.Abstractions;
using dp32trans.Models;

namespace dp32trans.Test
{
    public class ScanerTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void WhiteSpaceCh()
        {
            Assert.False(char.IsWhiteSpace('\0'));
        }

        [Test]
        public async Task IdsTest()
        {
            var text = "qwe a22sdf\n\n\n\n ert as33ddddd";

            using var scaner = new Scanner(new StringReader(text)) as IScanner;

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1: 
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id)); 
                        Assert.That(scaner.TokenValue, Is.EqualTo("qwe"));
                        break;
                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("a22sdf"));
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("ert"));
                        break;

                    case 4:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("as33ddddd"));
                        break;
                }
            }
            Assert.That(counter, Is.EqualTo(4));
        }

        [Test]
        public async Task IdsWithSpacesTest()
        {
            var text = "qwe a22sdf\n\n\n\n ert as33ddddd";

            using var scaner = new Scanner(new StringReader(text)) as IScanner;

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("qwe"));
                        Assert.False(scaner.SpacesBeforeToken);
                        break;

                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("a22sdf"));
                        Assert.True(scaner.SpacesBeforeToken);
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("ert"));
                        Assert.True(scaner.SpacesBeforeToken);
                        break;

                    case 4:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("as33ddddd"));
                        Assert.True(scaner.SpacesBeforeToken);
                        break;
                }
            }
            Assert.That(counter, Is.EqualTo(4));
        }

        [Test]
        public async Task NumsTest1()
        {
            var text = "111 2221122\n\n\n\n 12345678901 11223331";

            using var scaner = new Scanner(new StringReader(text)) as IScanner;

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("111"));
                        break;
                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("2221122"));
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("12345678901"));
                        break;

                    case 4:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("11223331"));
                        break;
                }
            }
            Assert.That(counter, Is.EqualTo(4));
        }

        [Test]
        public async Task NumsTest2()
        {
            var text = "111 2221122asd\n\n\n\n 12345678901 11223331";

            using var scaner = new Scanner(new StringReader(text)) as IScanner;

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("111"));
                        break;
                }
            }

            Assert.That(counter, Is.EqualTo(1));
        }

        [Test]
        public async Task CompareTest()
        {
            var text = "> >=11<22<=rrr== =!=ww";

            using var scaner = new Scanner(new StringReader(text));

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo(">"));
                        break;

                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo(">="));
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("11"));
                        break;

                    case 4:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo("<"));
                        break;

                    case 5:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("22"));
                        break;

                    case 6:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo("<="));
                        break;

                    case 7:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("rrr"));
                        break;

                    case 8:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo("=="));
                        break;

                    case 9:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Assign));
                        break;

                    case 10:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Compare));
                        Assert.That(scaner.TokenValue, Is.EqualTo("!="));
                        break;

                    case 11:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("ww"));
                        break;
                }
            }

            Assert.That(counter, Is.EqualTo(11));
        }

        [Test]
        public async Task SymbolsTest()
        {
            var text = "$[].:$[].: $ [ ] . :";

            using var scaner = new Scanner(new StringReader(text)) as IScanner;

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                switch (counter)
                {
                    case 1:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dollar));
                        break;

                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.LeftSquareBracket));
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.RightSquareBracket));
                        break;

                    case 4:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dot));
                        break;

                    case 5:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Colon));
                        break;

                    case 6:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dollar));
                        break;

                    case 7:
                        Assert.That(scaner.Token, Is.EqualTo(Token.LeftSquareBracket));
                        break;

                    case 8:
                        Assert.That(scaner.Token, Is.EqualTo(Token.RightSquareBracket));
                        break;

                    case 9:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dot));
                        break;

                    case 10:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Colon));
                        break;

                    case 11:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dollar));
                        break;

                    case 12:
                        Assert.That(scaner.Token, Is.EqualTo(Token.LeftSquareBracket));
                        break;

                    case 13:
                        Assert.That(scaner.Token, Is.EqualTo(Token.RightSquareBracket));
                        break;

                    case 14:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Dot));
                        break;

                    case 15:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Colon));
                        break;
                }
            }

            Assert.That(counter, Is.EqualTo(15));
        }

        [Test]
        public async Task GetVarTokensTest()
        {
            var text = ".code input[3] = {1,2,3}, out = {2}";

            using var scaner = new Scanner(new StringReader(text));

            var counter = 0;
            while (await scaner.ReadNextTokenAsync())
            {
                ++counter;

                Console.WriteLine($"{counter,4}:  {scaner.Token} '{scaner.TokenValue}'");

                switch (counter)
                {
                    case 1: Assert.That(scaner.Token, Is.EqualTo(Token.Dot)); break;
                    case 2:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("code"));
                        break;

                    case 3:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("input"));
                        break;

                    case 4: Assert.That(scaner.Token, Is.EqualTo(Token.LeftSquareBracket)); break;

                    case 5:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("3"));
                        break;
                    
                    case 6: Assert.That(scaner.Token, Is.EqualTo(Token.RightSquareBracket)); break;

                    case 7: Assert.That(scaner.Token, Is.EqualTo(Token.Assign)); break;

                    case 8: Assert.That(scaner.Token, Is.EqualTo(Token.LeftBraces)); break;

                    case 9:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("1"));
                        break;

                    case 10: Assert.That(scaner.Token, Is.EqualTo(Token.Comma)); break;

                    case 11:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("2"));
                        break;

                    case 12: Assert.That(scaner.Token, Is.EqualTo(Token.Comma)); break;

                    case 13:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("3"));
                        break;

                    case 14: Assert.That(scaner.Token, Is.EqualTo(Token.RightBraces)); break;
                    case 15: Assert.That(scaner.Token, Is.EqualTo(Token.Comma)); break;

                    case 16:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Id));
                        Assert.That(scaner.TokenValue, Is.EqualTo("out"));
                        break;

                    case 17: Assert.That(scaner.Token, Is.EqualTo(Token.Assign)); break;

                    case 18: Assert.That(scaner.Token, Is.EqualTo(Token.LeftBraces)); break;

                    case 19:
                        Assert.That(scaner.Token, Is.EqualTo(Token.Num));
                        Assert.That(scaner.TokenValue, Is.EqualTo("2"));
                        break;

                    case 20: Assert.That(scaner.Token, Is.EqualTo(Token.RightBraces)); break;
                }
            }

            Assert.That(counter, Is.EqualTo(20));
        }
    }
}