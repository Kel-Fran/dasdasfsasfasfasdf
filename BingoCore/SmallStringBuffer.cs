using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BingoCore
{
	[InlineArray(Length)]
	public struct SmallStringBuffer
	{
		public const byte Length = 16;
		private char _;

		public SmallStringBuffer(ReadOnlySpan<char> src)
		{
			if (src.Length > Length) src = src[..Length];
			src.CopyTo(this);
		}

		public readonly override string ToString() => ((ReadOnlySpan<char>)this).ToString();
		public readonly override int GetHashCode() => string.GetHashCode(this);
		public readonly override bool Equals([NotNullWhen(true)] object? obj) => obj switch
		{
			string str => Equals(str),
			SmallStringBuffer sstrbuf => Equals(sstrbuf),
			ReadOnlyMemory<char> romem => Equals(romem.Span),
			Memory<char> rwmem => Equals(rwmem.Span),
			_ => false
		};

		public readonly bool Equals(in string other) => Equals((ReadOnlySpan<char>)other);
		public readonly bool Equals(in SmallStringBuffer other) => Equals((ReadOnlySpan<char>)other);
		public readonly bool Equals(Span<char> other) => Equals((ReadOnlySpan<char>)other);
		public readonly bool Equals(ReadOnlySpan<char> other) => ((ReadOnlySpan<char>)this).SequenceEqual(other);
		public static bool operator ==(SmallStringBuffer left, SmallStringBuffer right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(SmallStringBuffer left, SmallStringBuffer right)
		{
			return !(left == right);
		}
	}
}
