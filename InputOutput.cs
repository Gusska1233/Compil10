using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static Compil.StructComp;

namespace Compil
{
    class InputOutput
    {
        public const byte ERRMAX = 9;

        public static char Ch;
        public static StructComp.TextPosition PositionNow;
        public static List<StructComp.Err> Err;
        public static bool IsEof;

        private static string _line;
        private static byte _lastInLine;
        private static StreamReader _file;
        private static uint _errCount;

        public static Dictionary<byte, string> ErrorTable = new Dictionary<byte, string>();
        static public void Init(string inputPath)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"файл '{inputPath}' не найден.");
                return;
            }

            IsEof = false;
            _errCount = 0;
            PositionNow = new StructComp.TextPosition();
            Err = new List<StructComp.Err>();
            _file = new StreamReader(inputPath);

            if (!_file.EndOfStream)
            {
                _line = _file.ReadLine() + " ";
                _lastInLine = (byte)(_line.Length - 1);
                PositionNow.LineNumber = 1;
                PositionNow.CharNumber = 0;
                Ch = _line[0];
            }
            else
            {
                _line = " ";
                _lastInLine = 0;
                Ch = (char)0;
                IsEof = true;
            }
        }
        static public void NextCh()
        {
            if (IsEof)
            {
                return;
            }

            if (PositionNow.CharNumber == _lastInLine)
            {
                ListThisLine();
                if (Err.Count > 0)
                {
                    ListErrors();
                }
                ReadNextLine();
                if (IsEof)
                {
                    return;
                }
                PositionNow.LineNumber++;
                PositionNow.CharNumber = 0;
            }
            else
            {
                ++PositionNow.CharNumber;
            }

            Ch = _line[PositionNow.CharNumber];
        }

        private static void ListThisLine()
        {
            string displayLine = "      " + _line;
            Console.WriteLine(displayLine);
        }

        private static void ReadNextLine()
        {
            if (!_file.EndOfStream)
            {
                _line = _file.ReadLine() + " ";
                _lastInLine = (byte)(_line.Length - 1);
                Err = new List<StructComp.Err>();
            }
            else
            {
                End();
            }
        }

        private static void End()
        {
            Ch = (char)0;
            IsEof = true;
            _file?.Close();
            Console.WriteLine($"Компиляция завершена: ошибок — {_errCount}!");
        }

        private static void ListErrors()
        {
            int pos = 6 - $"{PositionNow.LineNumber}".Length;
            string s;

            foreach (StructComp.Err item in Err)
            {
                _errCount++;
                s = "**";
                if (_errCount < 10)
                {
                    s += "0";
                }
                s += $"{_errCount}**";

                while (s.Length - 1 < pos + item.ErrorPosition.CharNumber)
                {
                    s += " ";
                }
                s += $"^ ошибка код {item.ErrorCode}";

                if (ErrorTable.ContainsKey(item.ErrorCode))
                {
                    s += $" — {ErrorTable[item.ErrorCode]}";
                }
                Console.WriteLine(s);
            }
        }

        static public void Error(TextPosition position, byte errorCode)
        {
            if (Err == null)
            {
                Err = new List<Err>();
            }
            if (Err.Count <= ERRMAX)
            {
                Err.Add(new Err(position, errorCode));
            }
        }

        static public bool LoadErrorTable(string filename = "ErrorCodes.txt")
        {
            try
            {
                if (!File.Exists(filename))
                {
                    Console.WriteLine($"Таблица ошибок '{filename}' не найдена!");
                    return false;
                }

                ErrorTable.Clear();
                string[] lines = File.ReadAllLines(filename, Encoding.UTF8);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }
                    int pipeIndex = line.IndexOf('|');
                    if (pipeIndex > 0)
                    {
                        string codeStr = line.Substring(0, pipeIndex).Trim();
                        string message = line.Substring(pipeIndex + 1).Trim();

                        if (byte.TryParse(codeStr, out byte code))
                        {
                            if (!ErrorTable.ContainsKey(code))
                                ErrorTable[code] = message;
                        }
                    }
                }

                Console.WriteLine($"Загружено {ErrorTable.Count} кодов ошибок из '{filename}'");
                return ErrorTable.Count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки таблицы ошибок: {ex.Message}");
                return false;
            }
        }

        static public byte CheckChar(char ch)
        {
            string valid = "";
            if (char.IsLetterOrDigit(ch))
            {
                return 0;
            }
            if (ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n')
            {
                return 0;
            }
            valid = "+-*/=<>(){}[];:,.^#$'\"";
            if (valid.Contains(ch))
            {
                return 0;
            }
            return 1;
        }
    }
}