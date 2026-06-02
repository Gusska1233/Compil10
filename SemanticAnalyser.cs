using System;
using System.Collections.Generic;
using static Compil.StructComp;

namespace Compil
{
    class SemanticAnalyzer
    {
        private static Dictionary<string, SymInformCode> _symTab;
        public static Dictionary<string, SymInformCode> SymTab
        {
            get
            {
                return _symTab;
            }
            set
            {
                _symTab = value;
            }
        }
        static SemanticAnalyzer()
        {
            SymTab = new Dictionary<string, SymInformCode>
            {
                { "writeln", new SymInformCode("writeln", 
                DataPart.Unknown, SymPart.Procedure) },
                { "readln", new SymInformCode("readln",
                DataPart.Unknown, SymPart.Procedure) },
                { "write", new SymInformCode("write",
                DataPart.Unknown, SymPart.Procedure) },
                { "read", new SymInformCode("read",
                DataPart.Unknown, SymPart.Procedure) },
                { "abs", new SymInformCode("abs",
                DataPart.Integer, SymPart.Function) },
                { "sqr", new SymInformCode("sqr",
                DataPart.Float, SymPart.Function) },
            };
        }
        
        public static void DecSym(string name, DataPart data, SymPart type, TextPosition pos)
        {
            string lowerName = name.ToLower();
            if (SymTab.ContainsKey(lowerName))
            {
                InputOutput.Error(pos, 16);
            }
            else
            {
                SymTab.Add(lowerName, new SymInformCode(name, data, type));
            }
        }

        public static SymInformCode GetSym(string name, TextPosition pos)
        {
            string lowName = name.ToLower();
            if (!SymTab.ContainsKey(lowName))
            {
                InputOutput.Error(pos, 17);
                return new SymInformCode(name, DataPart.Unknown, SymPart.Variable);
            }
            return SymTab[lowName];
        }
    }

}
