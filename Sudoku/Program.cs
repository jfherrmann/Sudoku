using Sudoku;

var numbers = new List<int>();

for (int i = 0; i < 9; i++)
{
    int number = Helpers.GetNextNumber(numbers);
    numbers.Add(number);
}

var sudokuGame = new SudokuGame(originRow: 1, originCol: 1);

// Main loop
char[] numberKeys = { '1', '2', '3', '4', '5', '6', '7', '8', '9' }; // valid numbers
do
{
    Helpers.DrawWindow(game: sudokuGame);
    ConsoleKeyInfo key = Console.ReadKey(true);

    // quitting the game
    if (key.KeyChar.ToString().ToLower() == "q" || key.Key == ConsoleKey.Escape)
    {
        break;
    }
    // moving the cursor
    else if (key.Key == ConsoleKey.DownArrow)
    {
        sudokuGame.MoveDown();
    }
    else if (key.Key == ConsoleKey.UpArrow)
    {
        sudokuGame.MoveUp();
    }
    else if (key.Key == ConsoleKey.LeftArrow)
    {
        sudokuGame.MoveLeft();
    }
    else if (key.Key == ConsoleKey.RightArrow)
    {
        sudokuGame.MoveRight();
    }
    else if (numberKeys.Contains(key.KeyChar))
    {
        int value = Convert.ToInt16(Char.GetNumericValue(key.KeyChar));
        sudokuGame.UpdateCurrentField(number: value);
    }
} while (true);

// Cleanup console
Console.BackgroundColor = ConsoleColor.Black;
Console.ForegroundColor = ConsoleColor.White;
Console.Clear();
