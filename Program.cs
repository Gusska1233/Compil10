using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compil
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Компилятор Pascal (модуль ввода-вывода)\n");

            if (!InputOutput.LoadErrorTable("C:\\Users\\apale\\source\\repos\\C#\\Compil\\Compil\\ErrorCodes.txt"))
            {
                Console.WriteLine("Продолжение без таблицы ошибок (будут только коды)");
            }
            Console.WriteLine();

            InputOutput.Init("C:\\Users\\apale\\source\\repos\\C#\\Compil\\Compil\\ExampleComp.pas");
            char current;
            byte errorCode;
            while (!InputOutput.IsEof && InputOutput.Ch != '\0')
            {
                current = InputOutput.Ch;
                errorCode = InputOutput.CheckChar(current);
                if (errorCode != 0)
                {
                    InputOutput.Error(InputOutput.PositionNow, errorCode);
                }
                InputOutput.NextCh();
            }

        }
    }
}
