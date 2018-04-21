using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SuperBot.Util
{
    class Logger
    {
        public static void Log(string message)
        {
            var desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var filePath = Path.Combine(desktopFolder, "C:\\Users\\dangq\\Documents\\cAlgo\\Sources\\Robots\\SuperBot\\SuperBot\\Logs.txt");
            File.AppendAllText(filePath, message + "\n");
        }
    }
}
