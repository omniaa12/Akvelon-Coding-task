using System;
using System.Text.RegularExpressions;

namespace FizzBuzz
{
    public class FizzBuzzResult
    {
        public string OutputString { get; }
        public int Count { get; }

        public FizzBuzzResult(string outputString, int count)
        {
            OutputString = outputString;
            Count = count;
        }
    }

    public class FizzBuzzDetector
    {
        private readonly string _article;

        public FizzBuzzDetector() : this(string.Empty)
        {
        }

        public FizzBuzzDetector(string article)
        {
            _article = article;
        }

        public FizzBuzzResult getOverlappings()
        {
            return getOverlappings(_article);
        }

        public FizzBuzzResult getOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input string length must be between 7 and 100.");
            }

            var tokens = Regex.Split(input, @"(\s+)");
            var wordIndex = 0;

            for (var i = 0; i < tokens.Length; i++)
            {
                var token = tokens[i];
                if (string.IsNullOrEmpty(token) || char.IsWhiteSpace(token[0]))
                {
                    continue;
                }

                var start = 0;
                while (start < token.Length && !char.IsLetterOrDigit(token[start]))
                {
                    start++;
                }

                var end = token.Length - 1;
                while (end >= start && !char.IsLetterOrDigit(token[end]))
                {
                    end--;
                }

                if (start <= end)
                {
                    wordIndex++;
                    var isThird = wordIndex % 3 == 0;
                    var isFifth = wordIndex % 5 == 0;

                    if (isThird || isFifth)
                    {
                        var leading = token.Substring(0, start);
                        var trailing = token.Substring(end + 1);
                        var replacement = string.Empty;

                        if (isThird && isFifth)
                        {
                            replacement = "FizzBuzz";
                        }
                        else if (isThird)
                        {
                            replacement = "Fizz";
                        }
                        else if (isFifth)
                        {
                            replacement = "Buzz";
                        }

                        tokens[i] = leading + replacement + trailing;
                    }
                }
            }

            var outputString = string.Concat(tokens);
            var count = 0;
            var matches = Regex.Matches(outputString, @"[a-zA-Z0-9]+");

            foreach (Match match in matches)
            {
                var val = match.Value;
                if (val == "Fizz" || val == "Buzz" || val == "FizzBuzz")
                {
                    count++;
                }
            }

            return new FizzBuzzResult(outputString, count);
        }
    }
}
