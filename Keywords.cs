using System.Collections.Generic;

namespace Compil
{
    public static class Keywords
    {
        public const byte
            DOSY = 54,
            IFSY = 56,
            INSY = 100,
            OFSY = 101,
            ORSY = 102,
            TOSY = 103,
            ENDSY = 104,
            VARSY = 105,
            DIVSY = 106,
            ANDSY = 107,
            NOTSY = 108,
            FORSY = 109,
            MODSY = 110,
            NILSY = 111,
            SETSY = 112,
            BEGINsy = 113,
            WHILESY = 114,
            ARRAYSY = 115,
            CONSTSY = 116,
            LABELSY = 117,
            DOWNTOsy = 118,
            PACKEDSY = 119,
            RECORDSY = 120,
            REPEATSY = 121,
            PROGRAMsy = 122,
            FUNCTIONSY = 123,
            PROCEDURESY = 124,
            THENSY = 52,
            ELSESY = 32,
            CASESY = 31,
            TYPESY = 34,
            UNTILSY = 53,
            WITHsy = 37,
            GOTOSY = 33,
            FILESY = 57;

        private static Dictionary<byte, Dictionary<string, byte>> _keywords;
        public static Dictionary<byte, Dictionary<string, byte>> Keyword
        {
            get 
            { 
                return _keywords;
            }
            set 
            { 
                _keywords = value;
            }
        }

        static Keywords()
        {
            Keyword = new Dictionary<byte, Dictionary<string, byte>>();

            Keyword[2] = new Dictionary<string, byte>
            {
                ["do"] = DOSY,
                ["if"] = IFSY,
                ["in"] = INSY,
                ["of"] = OFSY,
                ["or"] = ORSY,
                ["to"] = TOSY
            };
            Keyword[3] = new Dictionary<string, byte>
            {
                ["end"] = ENDSY,
                ["var"] = VARSY,
                ["div"] = DIVSY,
                ["and"] = ANDSY,
                ["not"] = NOTSY,
                ["for"] = FORSY,
                ["mod"] = MODSY,
                ["nil"] = NILSY,
                ["set"] = SETSY
            };
            Keyword[4] = new Dictionary<string, byte>
            {
                ["then"] = THENSY,
                ["else"] = ELSESY,
                ["case"] = CASESY,
                ["file"] = FILESY,
                ["goto"] = GOTOSY,
                ["type"] = TYPESY,
                ["with"] = WITHsy
            };
            Keyword[5] = new Dictionary<string, byte>
            {
                ["begin"] = BEGINsy,
                ["while"] = WHILESY,
                ["array"] = ARRAYSY,
                ["const"] = CONSTSY,
                ["label"] = LABELSY,
                ["until"] = UNTILSY
            };
            Keyword[6] = new Dictionary<string, byte>
            {
                ["downto"] = DOWNTOsy,
                ["packed"] = PACKEDSY,
                ["record"] = RECORDSY,
                ["repeat"] = REPEATSY
            };
            Keyword[7] = new Dictionary<string, byte>
            {
                ["program"] = PROGRAMsy
            };
            Keyword[8] = new Dictionary<string, byte>
            {
                ["function"] = FUNCTIONSY
            };
            Keyword[9] = new Dictionary<string, byte>
            {
                ["procedure"] = PROCEDURESY
            };
        }

        public static bool IsKeyword(string word, out byte code)
        {
            code = 0;
            if (Keyword.TryGetValue((byte)word.Length, out var dict))
            {
                return dict.TryGetValue(word, out code);
            }
            return false;
        }
    }
}