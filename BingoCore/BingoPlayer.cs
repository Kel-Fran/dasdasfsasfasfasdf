namespace BingoCore
{

	public readonly record struct BingoPlayer(SmallStringBuffer Name, BingoCard Card)
	{
		public static BingoPlayer FromFile(FileInfo file)
		{
			using var stream = file.OpenText();
			return new(new SmallStringBuffer(file.Name), BingoCard.ParseUnchecked(stream.ReadToEnd()));
		}
	}
}
