using System;
using System.Text;

public static class NTLM
{
    static uint RotateLeft(uint x, int n)
    {
        return (x << n) | (x >> (32 - n));
    }

    static uint F(uint x, uint y, uint z)
    {
        return (x & y) | (~x & z);
    }

    static uint G(uint x, uint y, uint z)
    {
        return (x & y) | (x & z) | (y & z);
    }

    static uint H(uint x, uint y, uint z)
    {
        return x ^ y ^ z;
    }

    static void Transform(uint[] state, byte[] block, int offset)
    {
        uint[] x = new uint[16];

        for (int i = 0; i < 16; i++)
            x[i] = BitConverter.ToUInt32(block, offset + i * 4);

        uint a = state[0];
        uint b = state[1];
        uint c = state[2];
        uint d = state[3];

        int[] r1 = { 0,1,2,3,4,5,6,7,8,9,10,11,12,13,14,15 };
        int[] r2 = { 0,4,8,12,1,5,9,13,2,6,10,14,3,7,11,15 };
        int[] r3 = { 0,8,4,12,2,10,6,14,1,9,5,13,3,11,7,15 };

        int[] s1 = { 3,7,11,19 };
        int[] s2 = { 3,5,9,13 };
        int[] s3 = { 3,9,11,15 };

        for (int i = 0; i < 48; i++)
        {
            int k;
            int shift;
            uint value;

            if (i < 16)
            {
                k = r1[i];
                shift = s1[i % 4];
                value = F(b, c, d);
            }
            else if (i < 32)
            {
                k = r2[i - 16];
                shift = s2[i % 4];
                value = G(b, c, d) + 0x5a827999;
            }
            else
            {
                k = r3[i - 32];
                shift = s3[i % 4];
                value = H(b, c, d) + 0x6ed9eba1;
            }

            if (i % 4 == 0)
                a = RotateLeft(a + value + x[k], shift);
            else if (i % 4 == 1)
                d = RotateLeft(d + value + x[k], shift);
            else if (i % 4 == 2)
                c = RotateLeft(c + value + x[k], shift);
            else
                b = RotateLeft(b + value + x[k], shift);
        }

        state[0] += a;
        state[1] += b;
        state[2] += c;
        state[3] += d;
    }

    static byte[] MD4(byte[] input)
    {
        ulong bitLength = (ulong)input.Length * 8;

        int paddedLength = ((input.Length + 9 + 63) / 64) * 64;
        byte[] data = new byte[paddedLength];

        Buffer.BlockCopy(input, 0, data, 0, input.Length);
        data[input.Length] = 0x80;

        byte[] lengthBytes = BitConverter.GetBytes(bitLength);

        Buffer.BlockCopy(
            lengthBytes, 0,
            data, paddedLength - 8,
            8
        );

        uint[] state =
        {
            0x67452301,
            0xefcdab89,
            0x98badcfe,
            0x10325476
        };

        for (int i = 0; i < data.Length; i += 64)
            Transform(state, data, i);

        byte[] result = new byte[16];

        for (int i = 0; i < 4; i++)
        {
            byte[] part = BitConverter.GetBytes(state[i]);
            Buffer.BlockCopy(part, 0, result, i * 4, 4);
        }

        return result;
    }

    public static string Hash(string password)
    {
        byte[] input = Encoding.Unicode.GetBytes(password);
        byte[] result = MD4(input);

        StringBuilder output = new StringBuilder();

        foreach (byte b in result)
            output.Append(b.ToString("x2"));

        return output.ToString();
    }
}
