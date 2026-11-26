using System;
using System.Security.Cryptography;

interface ICipher
{
    string encode(string text);
    string decode(string text);
}

class ACipher : ICipher
{
    private const string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string lowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    public string encode(string text)
    {
        string result = "";
        foreach (char c in text)
        {
            int index = alphabet.IndexOf(c);
            int lowerIndex =lowerAlphabet.IndexOf(c);

            if (index >= 0)
                result += alphabet[(index + 1) % alphabet.Length];//% нужен чтобы 'я' переходила в 'а'
            else if (lowerIndex >= 0)
                result += lowerAlphabet[(lowerIndex + 1) % lowerAlphabet.Length];
            else 
                result += c;
        }
        return result;
    }

    public string decode(string text)
    {
        return encode(text);
    }
}

class BCipher : ICipher
{
    private const string alphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private const string lowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
    public string encode(string text)
    {
        string result = "";
        
        foreach (char c in text)
        {
            int index = alphabet.IndexOf(c);
            int lowerIndex = lowerAlphabet.IndexOf(c);
            
            if (index >= 0 )
                result += alphabet[alphabet.Length - 1 - index];
            else if (lowerIndex >= 0)
                result += lowerAlphabet[lowerAlphabet.Length - 1 - lowerIndex];
            else
                result += c;
        }
        return result;
    }

    public string decode(string text)
    {
        return encode(text);
    }
}

class Program
{
    static void Main(string[] args)
    {
        ICipher cipherA = new ACipher();
        ICipher cipherB = new BCipher();

        string text = "Привет мир";
        Console.WriteLine("Исходный текст:" + text);
        
        // CipherA
        string encodedA = cipherA.encode(text);
        Console.WriteLine("\nШифр А:");
        Console.WriteLine("Зашифрованная строка:"  + encodedA);
        Console.WriteLine("Расшифрованная строка:" + cipherA.decode(encodedA));
        
        // CipherB
        string encodedB = cipherB.encode(text);
        Console.WriteLine("\nШифр Б:");
        Console.WriteLine("Зашифрованная строка:"  + encodedB);
        Console.WriteLine("Расшифрованная строка:" + cipherB.decode(encodedB));
    }
}