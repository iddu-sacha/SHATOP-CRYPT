using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;

class ShatopCrypt
{
    static string Hash(string input, string algorithm)
    {
        byte[] data = Encoding.UTF8.GetBytes(input);
        byte[] result;
        HashAlgorithm hash = null;

        switch (algorithm)
        {
            case "MD5": hash = MD5.Create(); break;
            case "SHA1": hash = SHA1.Create(); break;
            case "SHA256": hash = SHA256.Create(); break;
            case "SHA512": hash = SHA512.Create(); break;
            case "NTLM": return NTLM.Hash(input);
            default: throw new ArgumentException("Unsupported algorithm");
        }

        using (hash)
            result = hash.ComputeHash(data);

        StringBuilder output = new StringBuilder();

        foreach (byte b in result)
            output.Append(b.ToString("x2"));

        return output.ToString();
    }

    static string JohnFormat(string algorithm)
    {
        switch (algorithm)
        {
            case "MD5": return "raw-md5";
            case "SHA1": return "raw-sha1";
            case "SHA256": return "raw-sha256";
            case "SHA512": return "raw-sha512";
            case "NTLM": return "nt";
            default: return "unknown";
        }
    }

    static void Main()
    {
        Console.Title = "SHATOP-CRYPT";

        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n==================================");
            Console.WriteLine("          SHATOP-CRYPT");
            Console.WriteLine("       TEXT HASHING ENGINE");
            Console.WriteLine("==================================");
            Console.ResetColor();

            Console.WriteLine("1. MD5");
            Console.WriteLine("2. SHA1");
            Console.WriteLine("3. SHA256");
            Console.WriteLine("4. SHA512");
            Console.WriteLine("5. NTLM");
            Console.WriteLine("6. Generate bcrypt");
            Console.WriteLine("7. Verify bcrypt");
            Console.WriteLine("0. Exit");
            Console.Write("\ncrypt> ");

            string choice = Console.ReadLine();

            if (choice == "0")
                break;

            if (choice == "6")
            {
                Console.Write("\nEnter password: ");
                string password = Console.ReadLine();

                if (password == null)
                    continue;

                try
                {
                    string result = Bcrypt.Generate(password);

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nBcrypt hash: " + result);
                    Console.ResetColor();

                    Console.WriteLine("John format: bcrypt");
                    Console.Write("\nExport hash? (y/n): ");

                    if ((Console.ReadLine() ?? "").ToLower() == "y")
                    {
                        Directory.CreateDirectory("Output");
                        File.AppendAllText(
                            "Output/bcrypt_hashes.txt",
                            result + Environment.NewLine
                        );
                        Console.WriteLine("Saved: Output/bcrypt_hashes.txt");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Bcrypt error: " + ex.Message);
                }

                continue;
            }

            if (choice == "7")
            {
                Console.Write("\nEnter password to verify: ");
                string password = Console.ReadLine();

                Console.Write("Enter bcrypt hash: ");
                string hash = Console.ReadLine();

                if (password == null || hash == null)
                    continue;

                try
                {
                    bool valid = Bcrypt.Verify(password, hash.Trim());

                    Console.ForegroundColor = valid
                        ? ConsoleColor.Green
                        : ConsoleColor.Red;

                    Console.WriteLine(valid
                        ? "\nPASSWORD MATCH"
                        : "\nPASSWORD DOES NOT MATCH");

                    Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Verification error: " + ex.Message);
                }

                continue;
            }

            string algorithm;

            switch (choice)
            {
                case "1": algorithm = "MD5"; break;
                case "2": algorithm = "SHA1"; break;
                case "3": algorithm = "SHA256"; break;
                case "4": algorithm = "SHA512"; break;
                case "5": algorithm = "NTLM"; break;
                default:
                    Console.WriteLine("Invalid selection.");
                    continue;
            }

            Console.Write("\nEnter plaintext: ");
            string input = Console.ReadLine();

            if (input == null)
                continue;

            string resultHash = Hash(input, algorithm);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nAlgorithm: " + algorithm);
            Console.WriteLine("Hash: " + resultHash);
            Console.ResetColor();

            Console.WriteLine("John format: " + JohnFormat(algorithm));
            Console.Write("\nExport to John format file? (y/n): ");

            if ((Console.ReadLine() ?? "").ToLower() == "y")
            {
                Directory.CreateDirectory("Output");

                string filename = "Output/" +
                    algorithm.ToLower() + "_hashes.txt";

                File.AppendAllText(
                    filename,
                    resultHash + Environment.NewLine
                );

                Console.WriteLine("Saved: " + filename);
            }
        }

        Console.WriteLine("SHATOP-CRYPT terminated.");
    }
}
