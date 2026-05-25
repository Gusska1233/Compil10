using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using static Compil.StructComp;

namespace Compil
{
    class LexicalAnalyzer
    {
        public const byte
            IDENT = 2,
            INTC = 15,
            FLOATC = 82,
            PLUS = 70,
            MINUS = 71,
            STAR = 21,
            SLASH = 60,
            EQUAL = 16,
            LESS = 65,
            GREATER = 66,
            LESS_EQUAL = 67,
            GREATER_EQUAL = 68,
            NOT_EQUAL = 69,
            COMMA = 20,
            SEMICOLON = 14,
            COLON = 5,
            ASSIGN = 51,
            POINT = 61,
            DOTDOT = 74,
            LEFT_PAR = 9,
            RIGHT_PAR = 4,
            LEFT_BRACKET = 11,
            RIGHT_BRACKET = 12,
            LEFT_BRACE = 63,
            RIGHT_BRACE = 64,
            ERROR = 0;

        private static List<byte> _tokens = new List<byte>();

        public static List<byte> Tokens
        {
            get
            {
                return _tokens;
            }
            set
            {
                _tokens = value;
            }
        }

        public void Analyze()
        {
            Console.WriteLine("\nЛЕКСИЧЕСКИЙ АНАЛИЗ\n");

            while (!InputOutput.EofCh && InputOutput.Ch != '\0')
            {
                if (char.IsWhiteSpace(InputOutput.Ch))
                {
                    InputOutput.NextCh();
                    continue;
                }
                byte token = NextToken();
                if (token != ERROR)
                {
                    Tokens.Add(token);
                }
            }

            SaveTokensToFile();
            PrintTokens();
        }

        private byte NextToken()
        {
            char ch = InputOutput.Ch;

            if (char.IsDigit(ch))
            {
                return ReadNumber();
            }
            if (char.IsLetter(ch))
            {
                return ReadIdentifierOrKeyword();
            }
            return ReadOperator();
        }

        private byte ReadNumber()
        {
            string numberStr = "";
            TextPosition startPos = InputOutput.PositionNow;
            bool isFloat = false;

            while (char.IsDigit(InputOutput.Ch))
            {
                numberStr += InputOutput.Ch;
                InputOutput.NextCh();
            }

            if (InputOutput.Ch == '.')
            {
                InputOutput.NextCh();
                if (InputOutput.Ch == '.')
                {
                    InputOutput.Ch = '.';
                    return ProcessInt(numberStr, startPos);
                }

                isFloat = true;
                numberStr += ".";

                while (char.IsDigit(InputOutput.Ch))
                {
                    numberStr += InputOutput.Ch;
                    InputOutput.NextCh();
                }
            }

            if (isFloat)
            {
                return FLOATC;
            }
            else
            {
                return ProcessInt(numberStr, startPos);
            }
        }

        private byte ProcessInt(string numberStr, TextPosition startPos)
        {
            const int MAX_INT = 2147483647;
            const int MIN_INT = -2147483648;

            if (int.TryParse(numberStr, out int val))
            {
                if (val > MAX_INT || val < MIN_INT)
                {
                    InputOutput.Error(startPos, 203);
                }
                return INTC;
            }
            else
            {
                InputOutput.Error(startPos, 203);
                return ERROR;
            }
        }

        private byte ReadIdentifierOrKeyword()
        {
            string name = "";
            while (char.IsLetterOrDigit(InputOutput.Ch))
            {
                name += InputOutput.Ch;
                InputOutput.NextCh();
            }

            if (Keywords.IsKeyword(name.ToLower(), out byte keywordCode))
            {
                return keywordCode;
            }

            return IDENT;
        }

        private byte ReadOperator()
        {
            char ch = InputOutput.Ch;
            InputOutput.NextCh();

            switch (ch)
            {
                case '+':
                    {
                        return PLUS;
                    }
                case '-':
                    {
                        return MINUS;
                    }
                case '*':
                    {
                        return STAR;
                    }
                case '/':
                    {
                        return SLASH;
                    }
                case '=':
                    {
                        return EQUAL;
                    }
                case ',':
                    {
                        return COMMA;
                    }
                case ';':
                    {
                        return SEMICOLON;
                    }
                case ':':
                    {
                        return ReadColon();
                    }
                case '<':
                    {
                        return ReadLess();
                    }
                case '>':
                    {
                        return ReadGreater();
                    }
                case '.':
                    {
                        return ReadPoint();
                    }
                case '(':
                    {
                        return LEFT_PAR;
                    }
                case ')':
                    {
                        return RIGHT_PAR;
                    }
                case '[':
                    {
                        return LEFT_BRACKET;
                    }
                case ']':
                    {
                        return RIGHT_BRACKET;
                    }
                case '{':
                    {
                        return LEFT_BRACE;
                    }
                case '}':
                    {
                        return RIGHT_BRACE;
                    }
                default:
                    {
                        InputOutput.Error(InputOutput.PositionNow, 1);
                        return ERROR;
                    }
            }
        }

        private byte ReadColon()
        {
            if (InputOutput.Ch == '=')
            {
                InputOutput.NextCh();
                return ASSIGN;
            }
            return COLON;
        }

        private byte ReadLess()
        {
            if (InputOutput.Ch == '=')
            {
                InputOutput.NextCh();
                return LESS_EQUAL;
            }
            if (InputOutput.Ch == '>')
            {
                InputOutput.NextCh();
                return NOT_EQUAL;
            }
            return LESS;
        }

        private byte ReadGreater()
        {
            if (InputOutput.Ch == '=')
            {
                InputOutput.NextCh();
                return GREATER_EQUAL;
            }
            return GREATER;
        }

        private byte ReadPoint()
        {
            if (InputOutput.Ch == '.')
            {
                InputOutput.NextCh();
                return DOTDOT;
            }
            return POINT;
        }

        private void SaveTokensToFile()
        {
            using (StreamWriter writer = new StreamWriter
                ("C:\\Users\\apale\\source\\repos\\C#\\Compil\\Compil\\TokenPas.txt",
                false, Encoding.UTF8))
            {
                for (int i = 0; i < Tokens.Count; i++)
                {
                    writer.Write(Tokens[i]);
                    if (i < Tokens.Count - 1)
                    {
                        writer.Write(" ");
                    }
                }
            }
            Console.WriteLine($"Сохранено {Tokens.Count} токенов в 'TokenPas.txt' ");
        }

        private void PrintTokens()
        {
            Console.WriteLine("\nПоследовательность кодов токенов:");
            for (int i = 0; i < Tokens.Count; i++)
            {
                Console.Write($"{Tokens[i]} ");
                if ((i + 1) % 20 == 0) Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}