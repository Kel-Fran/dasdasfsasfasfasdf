using BingoCore;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BingoGUI
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void BTN_Generate_Click(object sender, RoutedEventArgs e)
		{
			GenerateGrid();
		}

		private void BTN_Save_Click(object sender, RoutedEventArgs e)
		{
			using var file = File.OpenWrite(TB_FileName.Text);
			var writer = new StreamWriter(file);

			for (byte i = 0; i < BingoCard.Rows; ++i)
			{
				for (byte j = 0; j < BingoCard.Columns; ++j)
				{
					var tb = (TextBox)G_Numbers.Children[i * BingoCard.Rows + j];
					writer.Write(tb.Text);

					// don't make a trailing;
					if (i == BingoCard.Rows - 1 && j == BingoCard.Columns - 1) continue;

					writer.Write(';');
				}

				if (i != BingoCard.Rows - 1) writer.Write('\n');
			}

			writer.Flush();
		}

		private void GenerateGrid()
		{
			Span<byte> data = stackalloc byte[BingoCard.Rows * BingoCard.Columns];

			for (byte i = 0; i < BingoCard.Rows; ++i)
			{
				for (byte j = 0; j < BingoCard.Columns; ++j)
				{
					byte value;
					do
					{
						const byte valueRange = 15;

						value = (byte)(Random.Shared.Next((BingoCard.Columns - (j+1)) * valueRange, (BingoCard.Columns - j) * valueRange));
					} while (data.Contains(value));

					data[i * BingoCard.Rows + j] = value;
				}
			}

			G_Numbers.Children.Clear();

			for (var i = 0; i < BingoCard.Rows; ++i)
			{
				for (var j = 0; j < BingoCard.Columns; ++j)
				{
					var element = new TextBox();
					element.SetValue(Grid.RowProperty, i);
					element.SetValue(Grid.ColumnProperty, j);
					element.TextAlignment = TextAlignment.Center;
					if (i == BingoCard.Rows / 2 && j == BingoCard.Columns / 2)
					{
						element.SetValue(IsEnabledProperty, false);
						element.Text = "X";
					}
					else
					{
						element.Text = data[i * BingoCard.Rows + j].ToString();
					}
					G_Numbers.Children.Add(element);
				}
			}
		}
	}
}