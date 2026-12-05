namespace PaymentProviders.Api.LiqPay.Transport;

/// <summary>SHA3-256 (FIPS 202), which not every platform of .NET provides.</summary>
internal static class Sha3
{
	private const int Rate = 136;

	private static readonly ulong[] RoundConstants =
	{
		0x0000000000000001UL, 0x0000000000008082UL, 0x800000000000808aUL, 0x8000000080008000UL,
		0x000000000000808bUL, 0x0000000080000001UL, 0x8000000080008081UL, 0x8000000000008009UL,
		0x000000000000008aUL, 0x0000000000000088UL, 0x0000000080008009UL, 0x000000008000000aUL,
		0x000000008000808bUL, 0x800000000000008bUL, 0x8000000000008089UL, 0x8000000000008003UL,
		0x8000000000008002UL, 0x8000000000000080UL, 0x000000000000800aUL, 0x800000008000000aUL,
		0x8000000080008081UL, 0x8000000000008080UL, 0x0000000080000001UL, 0x8000000080008008UL
	};

	private static readonly int[] Rotations =
		{ 1, 3, 6, 10, 15, 21, 28, 36, 45, 55, 2, 14, 27, 41, 56, 8, 25, 43, 62, 18, 39, 61, 20, 44 };

	private static readonly int[] Lanes =
		{ 10, 7, 11, 17, 18, 3, 5, 16, 8, 21, 24, 4, 15, 23, 19, 13, 12, 2, 20, 14, 22, 9, 6, 1 };

	public static byte[] Hash256(byte[] data)
	{
		var state = new ulong[25];
		var padded = new byte[(data.Length / Rate + 1) * Rate];
		Buffer.BlockCopy(data, 0, padded, 0, data.Length);
		padded[data.Length] ^= 0x06;
		padded[padded.Length - 1] ^= 0x80;

		for (var block = 0; block < padded.Length; block += Rate)
		{
			for (var i = 0; i < Rate; i++)
				state[i / 8] ^= (ulong)padded[block + i] << (8 * (i % 8));
			Permute(state);
		}

		var hash = new byte[32];
		for (var i = 0; i < hash.Length; i++)
			hash[i] = (byte)(state[i / 8] >> (8 * (i % 8)));
		return hash;
	}

	private static void Permute(ulong[] state)
	{
		var column = new ulong[5];
		foreach (var constant in RoundConstants)
		{
			// Theta
			for (var x = 0; x < 5; x++)
				column[x] = state[x] ^ state[x + 5] ^ state[x + 10] ^ state[x + 15] ^ state[x + 20];
			for (var x = 0; x < 5; x++)
			{
				var mix = column[(x + 4) % 5] ^ Rotate(column[(x + 1) % 5], 1);
				for (var y = 0; y < 25; y += 5)
					state[y + x] ^= mix;
			}

			// Rho and pi
			var current = state[1];
			for (var i = 0; i < Lanes.Length; i++)
			{
				var next = state[Lanes[i]];
				state[Lanes[i]] = Rotate(current, Rotations[i]);
				current = next;
			}

			// Chi
			for (var y = 0; y < 25; y += 5)
			{
				for (var x = 0; x < 5; x++)
					column[x] = state[y + x];
				for (var x = 0; x < 5; x++)
					state[y + x] = column[x] ^ (~column[(x + 1) % 5] & column[(x + 2) % 5]);
			}

			// Iota
			state[0] ^= constant;
		}
	}

	private static ulong Rotate(ulong value, int bits) => (value << bits) | (value >> (64 - bits));
}
