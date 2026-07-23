using System;
using Xunit;

namespace FizzBuzz.Tests
{
    public class FizzBuzzDetectorTests
    {
        [Fact]
        public void ThrowsArgumentNullExceptionWhenInputIsNull()
        {
            var detector = new FizzBuzzDetector();
            Assert.Throws<ArgumentNullException>(() => detector.getOverlappings(null));
        }

        [Fact]
        public void ThrowsArgumentExceptionWhenInputTooShort()
        {
            var detector = new FizzBuzzDetector();
            Assert.Throws<ArgumentException>(() => detector.getOverlappings("Short"));
        }

        [Fact]
        public void ThrowsArgumentExceptionWhenInputTooLong()
        {
            var detector = new FizzBuzzDetector();
            var longInput = new string('a', 101);
            Assert.Throws<ArgumentException>(() => detector.getOverlappings(longInput));
        }

        [Fact]
        public void ProcessesExampleStringCorrectly()
        {
            var input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIt's fleece was white as snow";
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            var expectedOutput = "Mary had Fizz little Buzz\nFizz lamb, little Fizz\nBuzz had Fizz little lamb\nFizzBuzz fleece was Fizz as Buzz";
            
            Assert.Equal(expectedOutput, result.OutputString);
            Assert.Equal(9, result.Count);
        }

        [Fact]
        public void PreservesLeadingAndTrailingPunctuation()
        {
            var input = "One, two, three, four, five.";
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Assert.Equal("One, two, Fizz, four, Buzz.", result.OutputString);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void SkipsPurePunctuationTokens()
        {
            var input = "One ... two ... three ... four ... five";
            var detector = new FizzBuzzDetector();
            var result = detector.getOverlappings(input);

            Assert.Equal("One ... two ... Fizz ... four ... Buzz", result.OutputString);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public void UsesConstructorParameterIfNoArgumentProvided()
        {
            var input = "One, two, three, four, five.";
            var detector = new FizzBuzzDetector(input);
            var result = detector.getOverlappings();

            Assert.Equal("One, two, Fizz, four, Buzz.", result.OutputString);
            Assert.Equal(2, result.Count);
        }
    }
}
