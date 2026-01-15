using dp32trans.Abstractions;
using dp32trans.AsmPaser;
using dp32trans.Models;

namespace dp32trans.Test
{
    [TestFixture]
    public class TokenInfoSequenceTests
    {
        [Test]
        public async Task TokenInfoSequenceTest()
        {
            var text = ".code input[3] = {1,2,3}, out = {2}";

            Console.WriteLine(text); 

            using var sequence = new TokenInfoSequence(
                new Scanner(new StringReader(text)));

            var counter = 0;

            while (await sequence.NextAsync())
            {
                ++counter;

                Assert.NotNull(sequence.SequencePos >= 0);
                ProcessTokenInfo(counter, sequence);
            }
        }

        private static void ProcessTokenInfo(int counter, ITokenInfo ti)
        {
            Console.WriteLine($"{counter,4}:  {ti.Token} '{ti.TokenValue}'");

            switch (counter)
            {
                case 1:
                    Assert.That(ti.Token, Is.EqualTo(Token.Dot));
                    break;
                case 2:
                    Assert.That(ti.Token, Is.EqualTo(Token.Id));
                    Assert.That(ti.TokenValue, Is.EqualTo("code"));
                    break;

                case 3:
                    Assert.That(ti.Token, Is.EqualTo(Token.Id));
                    Assert.That(ti.TokenValue, Is.EqualTo("input"));
                    break;

                case 4:
                    Assert.That(ti.Token, Is.EqualTo(Token.LeftSquareBracket));
                    break;

                case 5:
                    Assert.That(ti.Token, Is.EqualTo(Token.Num));
                    Assert.That(ti.TokenValue, Is.EqualTo("3"));
                    break;

                case 6:
                    Assert.That(ti.Token, Is.EqualTo(Token.RightSquareBracket));
                    break;

                case 7:
                    Assert.That(ti.Token, Is.EqualTo(Token.Assign));
                    break;

                case 8:
                    Assert.That(ti.Token, Is.EqualTo(Token.LeftBraces));
                    break;

                case 9:
                    Assert.That(ti.Token, Is.EqualTo(Token.Num));
                    Assert.That(ti.TokenValue, Is.EqualTo("1"));
                    break;

                case 10:
                    Assert.That(ti.Token, Is.EqualTo(Token.Comma));
                    break;

                case 11:
                    Assert.That(ti.Token, Is.EqualTo(Token.Num));
                    Assert.That(ti.TokenValue, Is.EqualTo("2"));
                    break;

                case 12:
                    Assert.That(ti.Token, Is.EqualTo(Token.Comma));
                    break;

                case 13:
                    Assert.That(ti.Token, Is.EqualTo(Token.Num));
                    Assert.That(ti.TokenValue, Is.EqualTo("3"));
                    break;

                case 14:
                    Assert.That(ti.Token, Is.EqualTo(Token.RightBraces));
                    break;
                case 15:
                    Assert.That(ti.Token, Is.EqualTo(Token.Comma));
                    break;

                case 16:
                    Assert.That(ti.Token, Is.EqualTo(Token.Id));
                    Assert.That(ti.TokenValue, Is.EqualTo("out"));
                    break;

                case 17:
                    Assert.That(ti.Token, Is.EqualTo(Token.Assign));
                    break;

                case 18:
                    Assert.That(ti.Token, Is.EqualTo(Token.LeftBraces));
                    break;

                case 19:
                    Assert.That(ti.Token, Is.EqualTo(Token.Num));
                    Assert.That(ti.TokenValue, Is.EqualTo("2"));
                    break;

                case 20:
                    Assert.That(ti.Token, Is.EqualTo(Token.RightBraces));
                    break;
            }
        }
    }
}
