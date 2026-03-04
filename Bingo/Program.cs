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