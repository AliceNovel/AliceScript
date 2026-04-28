using System.Linq.Expressions;

namespace AliceScript;

class Program
{
    static int Main(string[] args)
    {
        Console.WriteLine("-- Alice Script (Experimental) --");
        Console.WriteLine("If you want to exit, type `exit` or Ctrl + C.");
        Console.WriteLine();

        Dictionary<string, ParameterExpression> variables = [];

        ParameterExpression GetVariable(string name, Type? type = null)
        {
            if (!variables.ContainsKey(name))
            {
                if (type is null) throw new TypeLoadException();

                variables[name] = Expression.Variable(type, name);
            }
            return variables[name];
        }

        while (true)
        {
            Console.Write(">>> ");
            string input = Console.ReadLine() ?? "";

            if (input == "exit")
                break;

            string[] elements = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            if (elements.Length == 1)
            {
                if (elements[0] == "list")
                {
                    foreach (var variable in variables)
                    {
                        Console.WriteLine($"[{variable.Key}, {variable.Value}] - {variable.Value.Type}");
                    }
                }
                else
                {
                    string x = GetVariable(elements[0]).ToString();
                    Console.WriteLine(x);
                }
                continue;
            }

            switch (elements[0])
            {
                case "string":
                    GetVariable(elements[1], typeof(string));
                    break;

                case "int":
                    GetVariable(elements[1], typeof(int));
                    break;

                default:
                    break;
            }

            if (elements.Length == 2) continue;

            for (int i = 1; i <= 2; i++)
            {
                if (elements[i] != "=") continue;

                string left = elements[i - 1];
                string right = elements[i + 1];

                variables[left] = Expression.Variable(GetVariable(left).Type, right);
            }
        }
        return 0;
    }
}
