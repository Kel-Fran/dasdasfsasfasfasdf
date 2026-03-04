using System.Runtime.CompilerServices;
using System.Text;

namespace BingoCore
{

	[InlineArray(Rows * Columns)]
	public struct BingoCard
	{
		public const byte Rows = 5;
		public const byte Columns = 5;

		private BingoSlot _;

		public BingoSlot this[byte row, byte column]
		{
			readonly get => this[row * Rows + column];
			set => this[row * Rows + column] = value;
		}

		public static BingoCard ParseUnchecked(ReadOnlySpan<char> src)
		{
			src = src.Trim();
			BingoCard card = default;

			byte idx = 0;
			foreach (var lineRange in src.Split('\n'))
			{
				var line = src[lineRange].Trim();
				foreach (var range in line.Split(';'))
				{
					var region = line[range].Trim().Trim(';');

					card[idx++] = region[0] == 'X' ? BingoSlot.Joker : new BingoSlot(byte.Parse(region));
				}
			}

			return card;
		}

		public bool MarkIfExists(byte value)
		{
			var foundAtLeastOne = false;
			foreach (ref var slot in this)
			{
				if (slot.Value == value)
				{
					foundAtLeastOne = true;
					slot = slot.AsMarked();
				}
			}

			return foundAtLeastOne;
		}

		public readonly bool HasBingo()
		{
			// check by row
			for (byte i = 0; i < Rows; ++i)
			{
				byte markedCount = 0;

				for (byte j = 0; j < Columns; ++j)
				{
					if (!this[i, j].IsMarked) break;
					markedCount++;
				}

				if (markedCount == Columns) return true;
			}

			// check by columns
			for (byte i = 0; i < Columns; ++i)
			{
				byte markedCount = 0;

				for (byte j = 0; j < Rows; ++j)
				{
					if (!this[j, i].IsMarked) break;
					markedCount++;
				}

				if (markedCount == Rows) return true;
			}

			// check diagonal (\)
			System.Diagnostics.Debug.Assert(Rows == Columns, "this only works if rows are equal to columns");

			{
				/*
				 |x     [0,0]
				 | x    [1,1]
				 |  x   [2,2]
				 |   x  [3,3]
				 |    x [4,4]
				 */
				byte markedCount = 0;
				for (byte i = 0; i < Columns; ++i)
				{
					if (!this[i, i].IsMarked) break;
					markedCount++;
				}
				if (markedCount == Columns) return true;
			}

			// checl diagonal (/)
			{
				/*
				 * |    x [0,4]
				 * |   x  [1,3]
				 * |  x   [2,2]
				 * | x    [3,1]
				 * |x     [4,0]
				 */
				byte markedCount = 0;
				for (byte i = 0; i < Rows; ++i)
				{
					if (!this[i, (byte)(Columns - (i + 1))].IsMarked) break;
					markedCount++;
				}
				if (markedCount == Rows) return true;
			}

			return false;
		}

		public readonly void GetCardStringPretty(StringBuilder builder)
		{
			Span<char> formattedNumber = stackalloc char[2];
			for (byte i = 0; i < Rows; ++i)
			{
				for (byte j = 0; j < Columns; ++j)
				{
					var slot = this[i, j];
					if (!slot.IsMarked) builder.Append("00;");
					else if (slot.IsJoker) builder.Append("xx;");
					else
					{

						slot.Value.TryFormat(formattedNumber, out var _, "00");
						builder.Append(formattedNumber);
						builder.Append(';');
					}
				}

				builder.AppendLine();
			}
		}

		public readonly override string ToString()
		{
			var sb = new StringBuilder();
			GetCardStringPretty (sb);
			return sb.ToString();
		}
	}
}
