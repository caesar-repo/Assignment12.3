using System.IO.Pipes;

namespace Assignment_12._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string input = "azxxzy";

            var x = Stackme(input);
            Console.WriteLine(x);

            
        }
        static string Stackme(string s)
        {
            Stack<char> stack = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                if (stack.Count > 0 && s[i] == stack.Peek())
                {
                    stack.Pop();    
                }
                else
                {
                    stack.Push(s[i]);
                }
            }

            var x = new string(stack.ToArray().Reverse().ToArray());
            return x;
        }
    }
}
