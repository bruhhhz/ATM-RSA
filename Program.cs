using System;
using System.Numerics;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;

class RSAProgram
{
    static BigInteger p, q, n, phi, e, d;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- MENU RSA ---");
            Console.WriteLine("1. Tao khoa (nhap p,q,e hoac de trong de random)");
            Console.WriteLine("2. Ma hoa (text hoac so -> HEX)");
            Console.WriteLine("3. Giai ma (HEX -> text)");
            Console.WriteLine("4. Thoat");
            Console.Write("Chon (1-4): ");
            string choice = Console.ReadLine();

            if (choice == "1") TaoKhoa();
            else if (choice == "2") MaHoa();
            else if (choice == "3") GiaiMa();
            else break;
        }
    }

    static void TaoKhoa()
    {
        Console.Write("Nhap p (de trong de random): ");
        string sp = Console.ReadLine();
        Console.Write("Nhap q (de trong de random): ");
        string sq = Console.ReadLine();

        if (string.IsNullOrEmpty(sp) || string.IsNullOrEmpty(sq))
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                p = RandomPrime(64, rng);
                q = RandomPrime(64, rng);
            }
            Console.WriteLine("Sinh ngau nhien p, q thanh cong!");
        }
        else
        {
            p = BigInteger.Parse(sp);
            q = BigInteger.Parse(sq);
        }

        n = p * q;
        phi = (p - 1) * (q - 1);

        Console.Write("Nhap e (de trong de auto): ");
        string se = Console.ReadLine();
        if (string.IsNullOrEmpty(se))
            e = 65537;
        else
            e = BigInteger.Parse(se);

        d = ModInverse(e, phi);

        Console.WriteLine("\n--- KHOA DUOC TAO ---");
        Console.WriteLine("p = " + p);
        Console.WriteLine("q = " + q);
        Console.WriteLine("n = " + n);
        Console.WriteLine("phi = " + phi);
        Console.WriteLine("e = " + e);
        Console.WriteLine("d = " + d);
    }

    static void MaHoa()
    {
        Console.Write("Nhap chuoi can ma hoa: ");
        string plain = Console.ReadLine();
        byte[] data = Encoding.UTF8.GetBytes(plain);

        int blockSize = (n.ToByteArray().Length - 1);
        List<string> hexBlocks = new List<string>();

        for (int i = 0; i < data.Length; i += blockSize)
        {
            int len = Math.Min(blockSize, data.Length - i);
            byte[] block = new byte[len];
            Array.Copy(data, i, block, 0, len);

            BigInteger m = new BigInteger(AddZeroByte(block)); // tránh âm
            BigInteger c = BigInteger.ModPow(m, e, n);
            hexBlocks.Add(c.ToString("X"));
        }

        Console.WriteLine("Ban ma HEX:");
        Console.WriteLine(string.Join(" ", hexBlocks));
    }

    static void GiaiMa()
    {
        Console.Write("Nhap chuoi HEX can giai ma: ");
        string hexInput = Console.ReadLine();
        string[] parts = hexInput.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        List<byte> allBytes = new List<byte>();

        foreach (string hex in parts)
        {
            BigInteger c = BigInteger.Parse("0" + hex, System.Globalization.NumberStyles.HexNumber);
            BigInteger m = BigInteger.ModPow(c, d, n);
            byte[] bytes = RemoveZeroByte(m.ToByteArray());
            allBytes.AddRange(bytes);
        }

        string plain = Encoding.UTF8.GetString(allBytes.ToArray());
        Console.WriteLine("Ban giai ma: " + plain);
    }

    // === Các hàm phụ ===
    static byte[] AddZeroByte(byte[] input)
    {
        byte[] temp = new byte[input.Length + 1];
        Array.Copy(input, temp, input.Length);
        temp[input.Length] = 0;
        return temp;
    }

    static byte[] RemoveZeroByte(byte[] input)
    {
        if (input[input.Length - 1] == 0)
        {
            byte[] temp = new byte[input.Length - 1];
            Array.Copy(input, temp, temp.Length);
            return temp;
        }
        return input;
    }

    static BigInteger ModInverse(BigInteger a, BigInteger m)
    {
        BigInteger m0 = m, t, q;
        BigInteger x0 = 0, x1 = 1;
        if (m == 1) return 0;
        while (a > 1)
        {
            q = a / m;
            t = m;
            m = a % m;
            a = t;
            t = x0;
            x0 = x1 - q * x0;
            x1 = t;
        }
        if (x1 < 0) x1 += m0;
        return x1;
    }

    static BigInteger RandomPrime(int bits, RandomNumberGenerator rng)
    {
        byte[] bytes = new byte[bits / 8];
        while (true)
        {
            rng.GetBytes(bytes);
            bytes[bytes.Length - 1] |= 0x01;
            BigInteger candidate = new BigInteger(bytes);
            if (IsProbablyPrime(candidate)) return candidate;
        }
    }

    static bool IsProbablyPrime(BigInteger n, int k = 5)
    {
        if (n < 2) return false;
        if (n % 2 == 0) return n == 2;
        BigInteger d = n - 1;
        int s = 0;
        while (d % 2 == 0) { d /= 2; s++; }

        var rng = RandomNumberGenerator.Create();
        byte[] bytes = new byte[n.ToByteArray().Length];
        for (int i = 0; i < k; i++)
        {
            BigInteger a;
            do
            {
                rng.GetBytes(bytes);
                a = new BigInteger(bytes);
            } while (a < 2 || a >= n - 2);
            BigInteger x = BigInteger.ModPow(a, d, n);
            if (x == 1 || x == n - 1) continue;
            bool cont = false;
            for (int r = 1; r < s; r++)
            {
                x = BigInteger.ModPow(x, 2, n);
                if (x == n - 1) { cont = true; break; }
            }
            if (!cont) return false;
        }
        return true;
    }
}
