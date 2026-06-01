using System;
using System.Collections.Generic;
using static Compil.StructComp;

namespace Compil
{
    public enum DataType
    {
        Unknown,
        Integer,
        Char,
        Interval
    }
    public enum SymbolType
    {
        Variable,
        Constant,
        Procedure,
        Function
    }
    public class SymInform
    {
        private string _name;
        private DataType _data;
        private SymbolType _type;
        private int _minValue;
        private int _maxValue;

        public SymInform(string name, DataType data, SymbolType type)
        {
            Name = name;
            Data = data;
            Type = type;
            MinValue = 0;
            MaxValue = 0;
        }

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }
        public DataType Data
        {
            get
            {
                return _data;
            }
            set
            {
                _data = value;
            }
        }
        public SymbolType Type
        {
            get
            {
                return _type;
            }
            set
            {
                _type = value;
            }
        }
        public int MinValue
        {
            get
            {
                return _minValue;
            }
            set
            {
                _minValue = value;
            }
        }
        public int MaxValue
        {
            get
            {
                return _maxValue;
            }
            set
            {
                _maxValue = value;
            }
        }
    }

    class SemanticAnalyzer
    {
        private static Dictionary<string, SymInform> _symTab;

        public static Dictionary<string, SymInform> SymTab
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
            SymTab = new Dictionary<string, SymInform>
            {
                { "writeln", new SymInform("writeln", 
                DataType.Unknown, SymbolType.Procedure) },
                { "readln", new SymInform("readln", 
                DataType.Unknown, SymbolType.Procedure) },
                { "write", new SymInform("write", 
                DataType.Unknown, SymbolType.Procedure) },
                { "read", new SymInform("read", 
                DataType.Unknown, SymbolType.Procedure) },
                { "abs", new SymInform("abs", 
                DataType.Integer, SymbolType.Function) },
                { "sqr", new SymInform("sqr", 
                DataType.Integer, SymbolType.Function) },
                { "ord", new SymInform("ord", 
                DataType.Integer, SymbolType.Function) },
                { "chr", new SymInform("chr", 
                DataType.Char, SymbolType.Function) }
            };
        }

        public static void DecSymbol(string name, DataType data, SymbolType type, TextPosition pos)
        {
            string lowerName = name.ToLower();
            if (SymTab.ContainsKey(lowerName))
            {
                InputOutput.Error(pos, 114);
            }
            else
            {
                SymTab.Add(lowerName, new SymInform(name, data, type));
            }
        }

        public static SymInform GetSymbol(string name, TextPosition pos)
        {
            string lowName = name.ToLower();
            if (!SymTab.ContainsKey(lowName))
            {
                InputOutput.Error(pos, 0);
                return new SymInform(name, DataType.Unknown, SymbolType.Variable);
            }
            return SymTab[lowName];
        }
    }
}
