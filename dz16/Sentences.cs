using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace dz16
{
    internal class Sentences
    {
        Logger logger = LogManager.GetCurrentClassLogger();
        public string Text {get; set;}
        public Sentences(string text) 
        {
            Text = text;
        }

        public void ContainsLower()
        {
            logger.Trace("The \"ContainsLower\" function has started");
            string sentence = "";
            bool contains = false;
            for (int i = 0; i < Text.Length; ++i)
            {
                if (char.IsLower(Text[i])) contains = true;
                if (Text[i] == '.')
                {
                    sentence += '.';
                    if (contains) Console.WriteLine($"\n{sentence}");
                    contains = false;
                    if (i + 2 > Text.Length) break;
                    else i += 2;
                    sentence = "";
                }
                sentence = sentence + Text[i];
            }
            Console.WriteLine();
            logger.Trace("The \"ContainsLower\" function has finished");
        }

        public void ContainsNumber()
        {
            logger.Trace("The \"ContainsNumber\" function has started");
            string sentence = "";
            bool contains = false;
            for (int i = 0; i < Text.Length; ++i)
            {
                if (char.IsNumber(Text[i])) contains = true;
                if (Text[i] == '.')
                {
                    sentence += '.';
                    if (contains) Console.WriteLine($"\n{sentence}");
                    contains = false;
                    if (i + 2 > Text.Length) break;
                    else i += 2;
                    sentence = "";
                }
                sentence = sentence + Text[i];
            }
            Console.WriteLine();
            logger.Trace("The \"ContainsNumber\" function has finished");
        }

        public void ContainsUpper()
        {
            logger.Trace("The \"ContainsUpper\" function has started");
            string sentence = "";
            bool contains = false;
            for (int i = 0; i < Text.Length; ++i)
            {
                if (char.IsUpper(Text[i])) contains = true;
                if (Text[i] == '.')
                {
                    sentence += '.';
                    if (contains) Console.WriteLine($"\n{sentence}");
                    contains = false;
                    if (i + 2 > Text.Length) break;
                    else i += 2;
                    sentence = "";
                }
                sentence = sentence + Text[i];

            }
            Console.WriteLine();
            logger.Trace("The \"ContainsUpper\" function has finished");
        }

    }
}
