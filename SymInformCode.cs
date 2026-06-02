using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compil
{
    public enum DataPart
    {
        Unknown,
        Integer,
        Char,
        Float,
        Interval
    }
    public enum SymPart
    {
        Variable,
        Constant,
        Procedure,
        Function
    }
    class SymInformCode
    {
        private string _name;
        private DataPart _data;
        private SymPart _type;
        private int _minVal;
        private int _maxVal;

        public SymInformCode(string name, DataPart data, SymPart type)
        {
            Name = name;
            Data = data;
            Type = type;
            MinVal = 0;
            MaxVal = 0;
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
        public DataPart Data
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
        public SymPart Type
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
        public int MinVal
        {
            get
            {
                return _minVal;
            }
            set
            {
                _minVal = value;
            }
        }
        public int MaxVal
        {
            get
            {
                return _maxVal;
            }
            set
            {
                _maxVal = value;
            }
        }
    }
}
