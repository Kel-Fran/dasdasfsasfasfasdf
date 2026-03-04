using BingoCore;

const string dataRoot = "Programozás";
const byte maxPlayers = 100;

byte playerCount = 0;
Span<BingoPlayer> players = stackalloc BingoPlayer[maxPlayers];

foreach (var fi in new DirectoryInfo(dataRoot).EnumerateFiles("*.txt")) players[playerCount++] = BingoPlayer.FromFile(fi);

players = players[..playerCount];

static void WriteHeader(byte exercise)
{
	Console.Write("feladat ");
	Console.WriteLine(exercise);
}

WriteHeader(4);
Console.WriteLine(playerCount);

static bool HasPlayerWithBingo(ReadOnlySpan<BingoPlayer> players)
{
	foreach (ref readonly var player in players) if (player.Card.HasBingo()) return true;

	return false;
}

WriteHeader(7);
do
{
	var value = (byte)Random.Shared.Next(BingoSlot.ValueMin, BingoSlot.ValueMax + 1);
	foreach (ref var player in players)
	{
		var card = player.Card;
		card.MarkIfExists(value);
		player = player with { Card = card };
	}
	Console.WriteLine(value);
} while (!HasPlayerWithBingo(players));

WriteHeader(8);
foreach (ref readonly var player in players)
{
	if (player.Card.HasBingo())
	{
		Console.WriteLine(player.Name.ToString());
		Console.WriteLine(player.Card.ToString());
	}
}