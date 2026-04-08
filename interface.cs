using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;


namespace InterfaceExample
{
    public interface ILoggable
    {
        void Log(string message);
    }

    public interface ISerializable
    {
        string Serialize();
        void Deserialize(string data);
    }
    
    public interface IPlugin   
    {
         string Name { get; }
         void Initialize();
        string Execute(string input);
    }


    public class Product : ILoggable, ISerializable
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public void Log(string msg) => Console.WriteLine($"[LOG] {msg}");

        public string Serialize() => $"{Name} | {Price}";

        public void Deserialize(string data)
        {
            var parts = data.Split('|');
            
            Name = parts[0].Trim();
            Price = decimal.Parse(parts[1]);
        }
    }

    public class UpperCasePlugin : IPlugin
    {
        public string Name => "Uppercase Plugin";

        public void Initialize() {
            Console.WriteLine($"{Name} initialized");
        }

        public string Execute(string input)
        {
            return input.ToUpper();
        }
    }
    public class ReverseCasePlugin : IPlugin
    {
        public string Name => "Reverse Plugin";

        public void  Initialize()
        {
            Console.WriteLine($"{Name} initialized");
        }
        public string Execute(string input)
        {
            char[] chars = input.ToCharArray();
            Array.Reverse(chars);
            return new string(chars);

        }
    }

    public class WordCountPlugin : IPlugin
    {
        public string Name => "wordcount Plugin";

        public void Initialize()
        {
            Console.WriteLine($"{Name} initialized");
        }

        public string Execute(string input)
        {
            var words = input.Split(' ');
            return words.Length.ToString();
        }
    }
    public class PluginManager
    {
        private List<IPlugin> plugins = new List<IPlugin>();


        public void RegisterPlugin(IPlugin p)
        {
            plugins.Add(p);
            p.Initialize();

        }
        public void ListPlugins()
        {
            Console.WriteLine("Available Plugins:");

            int i = 0;
            foreach (var plugin in plugins) {
                Console.WriteLine($"-{i+1} {plugin.Name}");
                i++;
            }
        }

    
        public void RunPlugin(int index, string input)
        {
          
          
                if (index <0 || index >= plugins.Count)
                {
                    Console.WriteLine("invalid index");
                    return;
                }

                var plugin = plugins[index+1];
                string result = plugin.Execute(input);
                Console.WriteLine($"Result: {result}");
            }

     
        
    }
    class Program
    {
        static void LogItem(ILoggable item) => item.Log("Processing item...");

            static void Main()
            {
                var product = new Product { Name = "Laptop", Price = 1299.99m };

                LogItem(product);

                string serializedData = product.Serialize();
                Console.WriteLine($"Serialized: {serializedData}");

                var newProduct = new Product();
                newProduct.Deserialize(serializedData);

                Console.WriteLine($"Deserialized Product: Name={newProduct.Name}, Price={newProduct.Price}");

                Console.WriteLine("enter string");
                string input = Console.ReadLine();

                var upper = new UpperCasePlugin();
                var reverse = new ReverseCasePlugin();
                var wordCount = new WordCountPlugin();

                upper.Initialize();
                Console.WriteLine(upper.Execute(input));

                reverse.Initialize();
                Console.WriteLine(reverse.Execute(input));

                wordCount.Initialize();
                Console.WriteLine(wordCount.Execute(input));


            var manager = new PluginManager();

            manager.RegisterPlugin(new UpperCasePlugin());
            manager.RegisterPlugin(new ReverseCasePlugin());
            manager.RegisterPlugin(new WordCountPlugin());

            manager.ListPlugins();

            Console.WriteLine("Enter plugin number:");
            int pluginNumber = int.Parse(Console.ReadLine());


            Console.WriteLine("Enter input:");
            string cinput = Console.ReadLine();

            manager.RunPlugin(pluginNumber, cinput);


        }



            
    }
}
