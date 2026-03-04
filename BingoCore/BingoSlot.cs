namespace BingoCore
{
	public readonly record struct BingoSlot(byte Data)
	{
		public const byte ValueMin     = 0b0000_0001; // 1
		public const byte ValueMax     = 0b0100_1011; // 75
		public const byte JokerValue   = 0b1111_1111;
		public const byte ValueMask    = 0b0111_1111;
		public const byte IsMarkedMask = 0b1000_0000;
		public const byte JokerMask    = 0b1111_1111;

		public static BingoSlot Joker => new(JokerValue);

		public readonly byte Value => (byte)(Data & ValueMask);
		public readonly bool IsMarked => (Data & IsMarkedMask) != 0;
		public readonly bool IsJoker => Data == JokerValue;
		public readonly BingoSlot AsMarked(bool isMarked = true) => new((byte)(((isMarked ? 1 : 0) << 7) | (ValueMask & Data)));
	}
}
