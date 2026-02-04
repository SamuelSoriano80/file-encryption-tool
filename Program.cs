using System;
using System.IO;
using System.Text;

namespace SimpleFileCrypto
{
    public class SimpleCipher
    {
        public struct CipherConfig
        {
            public string Method;
            public int Shift;
            public bool Reverse;
        }

        private CipherConfig config;

        public SimpleCipher()
        {
            config = new CipherConfig
            {
                Method = "XOR",
                Shift = 3,
                Reverse = false
            };
        }

        // Change encryption settings
        public void ChangeMethod()
        {
            Console.WriteLine("\n=== Change Encryption Method ===");
            Console.WriteLine("1. XOR Method (default)");
            Console.WriteLine("2. Reverse Method");
            Console.WriteLine("3. Caesar Cipher");
            Console.Write("Choose method (1-3): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    config.Method = "XOR";
                    Console.WriteLine("Method set to XOR");
                    break;

                case "2":
                    config.Method = "Reverse";
                    Console.WriteLine("Method set to Reverse");
                    break;

                case "3":
                    config.Method = "Caesar";
                    Console.WriteLine("Method set to Caesar Cipher");
                    break;

                default:
                    Console.WriteLine("Invalid choice, keeping current method");
                    break;
            }

            // If using XOR or Caesar, let user change shift value
            if (config.Method == "XOR" || config.Method == "Caesar")
            {
                Console.Write($"Enter shift value (current: {config.Shift}): ");
                string shiftInput = Console.ReadLine();

                // Try to parse the input, keep current if invalid
                if (int.TryParse(shiftInput, out int newShift))
                {
                    config.Shift = newShift;
                    Console.WriteLine($"Shift value set to {config.Shift}");
                }
                else
                {
                    Console.WriteLine($"Invalid input, keeping shift value as {config.Shift}");
                }
            }

            ShowCurrentSettings();
        }

        // Method to show current settings
        public void ShowCurrentSettings()
        {
            Console.WriteLine("\n=== Current Settings ===");
            Console.WriteLine($"Method: {config.Method}");
            Console.WriteLine($"Shift Value: {config.Shift}");
            Console.WriteLine("========================\n");
        }

        public void ProcessFile(string inputFile, string outputFile, bool encrypt)
        {
            // Validate files
            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Error: File '{inputFile}' not found.");
                return;
            }

            try
            {
                string content = File.ReadAllText(inputFile);
                string processedContent = "";

                // Show which method we're using
                Console.WriteLine($"Using {config.Method} method...");

                // Using loops to process each character
                if (config.Method == "XOR")
                {
                    // XOR encryption/decryption
                    for (int i = 0; i < content.Length; i++)
                    {
                        char originalChar = content[i];
                        char processedChar = (char)(originalChar ^ config.Shift);
                        processedContent += processedChar;
                    }
                }
                else if (config.Method == "Reverse")
                {
                    // Reverse the string
                    char[] charArray = content.ToCharArray();
                    Array.Reverse(charArray);
                    processedContent = new string(charArray);
                }
                else
                {
                    // Caesar cipher
                    for (int i = 0; i < content.Length; i++)
                    {
                        char originalChar = content[i];
                        char processedChar;

                        if (encrypt)
                        {
                            processedChar = (char)(originalChar + config.Shift);
                        }
                        else
                        {
                            processedChar = (char)(originalChar - config.Shift);
                        }

                        processedContent += processedChar;
                    }
                }

                // Write to output file
                File.WriteAllText(outputFile, processedContent);
                Console.WriteLine($"File processed successfully! Method: {config.Method}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public int CalculateChecksum(string filePath)
        {
            string content = File.ReadAllText(filePath);
            int checksum = 0;

            // Using a loop to calculate checksum
            foreach (char c in content)
            {
                checksum += (int)c;
            }

            return checksum;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            SimpleCipher cipher = new SimpleCipher();

            // Show initial settings
            cipher.ShowCurrentSettings();

            bool continueRunning = true;

            // Menu
            while (continueRunning)
            {
                Console.WriteLine("\n=== Simple File Cipher ===");
                Console.WriteLine("1. Encrypt File");
                Console.WriteLine("2. Decrypt File");
                Console.WriteLine("3. Calculate Checksum");
                Console.WriteLine("4. Change Encryption Method");
                Console.WriteLine("5. Show Current Settings");
                Console.WriteLine("6. Exit");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Input file: ");
                        string inputEncrypt = Console.ReadLine();
                        Console.Write("Output file: ");
                        string outputEncrypt = Console.ReadLine();
                        cipher.ProcessFile(inputEncrypt, outputEncrypt, true);
                        break;

                    case "2":
                        Console.Write("Input file: ");
                        string inputDecrypt = Console.ReadLine();
                        Console.Write("Output file: ");
                        string outputDecrypt = Console.ReadLine();
                        cipher.ProcessFile(inputDecrypt, outputDecrypt, false);
                        break;

                    case "3":
                        Console.Write("File path: ");
                        string checkFile = Console.ReadLine();
                        int checksum = cipher.CalculateChecksum(checkFile);
                        Console.WriteLine($"Checksum: {checksum}");
                        break;

                    case "4":
                        cipher.ChangeMethod();
                        break;

                    case "5":
                        cipher.ShowCurrentSettings();
                        break;

                    case "6":
                        continueRunning = false;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}