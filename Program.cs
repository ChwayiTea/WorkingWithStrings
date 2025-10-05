// See https://aka.ms/new-console-template for more information

using System.Text;

namespace WorkingWithStrings
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
            string myString = "My \"so cold\" life";
            //new line
            string myNewLine = " This is a new a \n new line";
            //using backslash
            string myBackslash = "Go to the c:\\ drive";
            string myBackslash2 = @"Go to the c:\ drive";
            
            Console.WriteLine(myString);
            Console.WriteLine(myNewLine);
            Console.WriteLine(myBackslash);
            Console.WriteLine(myBackslash2);
            */

            //string myString = string.Format(" {0} = {1}", "First", "Second");
            //with currency
            //string myString = string.Format("{0:C}", 123.45);
            
            //format a number to include commas
            //string myString = string.Format("{0:N}", 1234567890);
            
            //percentage
            //string myString = string.Format("{0:P}", .123);
            
            //create my own format - phone number
            //string myString = string.Format("{0:(###) ###-####}", 1234567890);
            
            //
            //string myString = (" That summer was amazing across the three borders  ");
            
            //truncate
            //myString = myString.Substring(6, 14);
            
            //uppercase
            //myString = myString.ToUpper();
            
            //replace
            //myString = myString.Replace("SUMMER", "WINTER");
            
            //remove
            //myString = myString.Remove(6, 14);
            
            /*
            //trim
            myString = string.Format("Length before trim : {0} \nLength after trim: {1}", 
                myString.Length, 
                myString.Trim().Length);
            //myString = myString.Trim();
            */
            
            /*
            //for statement
            string myString = "";
            for (int i = 0; i < 100; i++)
            {
                myString += "--" + i.ToString();
                //Console.WriteLine(myString[i]);
            }
            Console.WriteLine(myString);
            */
            
            //string builder - 
            StringBuilder myString = new StringBuilder();
            for (int i = 0; i < 100; i++)
            {
                myString.Append("--" );
                myString.Append(i);
            }
            Console.WriteLine(myString);
        }
    }
};

