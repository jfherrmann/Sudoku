using System;
namespace Sudoku
{
    /// <summary>
    /// Holds a set of cursor coordinates.
    /// </summary>
    public readonly struct CursorCoords
    {
        public CursorCoords(int row, int col)
        {
            this.Row = row;
            this.Col = col;
        }

        /// <summary>
        /// Column of the coordinate
        /// </summary>
        public int Col { get; }
        /// <summary>
        /// Row of the coordinate
        /// </summary>
        public int Row { get; }
    }

    public static class Helpers
    {
        /// <summary>
        ///     Returns a random number in the interval [1,9], excluding the given
        ///     numbers.
        /// </summary>
        /// <param name="excludes">Numbers to exclude.</param>
        /// <exception cref="InvalidOperationException">
        ///     If the excludes array already contains 9 elements, it is assumed that
        ///     the method can't find a value.
        /// </exception>
        public static int GetNextNumber(List<int> excludes)
        {
            if (excludes.Count == 9)
            {
                throw new InvalidOperationException();
            }

            var rnd = new Random();
            int result;

            do
            {
                result = rnd.Next(1, 10);
            } while (excludes.Contains(result));

            return result;
        }

        /// <summary>
        /// Writes the given text at the specified position. The position is given
        /// by the origin and the offset, where the origin could for example be the
        /// top left position in the console window and the offset would then define
        /// the column and row of the window to write to.
        /// </summary>
        /// <param name="text">The text to write.</param>
        /// <param name="originRow">The row position to start from.</param>
        /// <param name="originCol">The column position to start from.</param>
        /// <param name="rowOffset">The row to write in.</param>
        /// <param name="colOffset">The col to write in.</param>
        /// <param name="useColor">If set to true, the color given as
        ///     parameter is used, if set to false, no color change is applied.
        /// </param>
        /// <param name="color">The color to write in, default is white.</param>
        public static void WriteTextAt(string text, int originRow, 
            int originCol, int rowOffset, int colOffset, 
            bool useColor = false,
            ConsoleColor color = ConsoleColor.White)
        {
            try
            {
                Console.SetCursorPosition(originCol + colOffset, originRow + rowOffset);
                if(useColor)
                {
                    Console.ForegroundColor = color;
                }
                Console.Write(text);
                // reset to the default white color if a different color
                // has been applied
                if(useColor && color != ConsoleColor.White)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine($"Error while writing string at {originCol + colOffset}, {originRow + rowOffset}");
                Console.WriteLine(e.Message);
            }
        }

        /// <summary>
        /// Draws a vertical line of the given length. The length includes
        /// the corners, if given.
        /// </summary>
        /// <param name="startRow">The row to start the line at.</param>
        /// <param name="startCol">The column to start the line at.</param>
        /// <param name="length">The length of the line including corners.</param>
        /// <param name="lineChar">The character to use for the line.</param>
        /// <param name="cornerStart">The character for the start corner.</param>
        /// <param name="cornerEnd">The character for the end corner.</param>
        /// <param name="color">The color to use for the line.</param>
        public static void DrawHorizontalLine(int startRow, int startCol,
            int length, string lineChar = "─", string cornerStart = "┌",
            string cornerEnd = "┐", ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            // The line length after substracting the spaces for the corners, if any
            int effLength = length;
            // The start col after adding the space for the corner, if any
            int effStartCol = startCol;
            // If a corner start or end is given, the effective length of the
            // line has to be reduced, as the corners take one space too.
            if (cornerStart != "")
            {
                effLength -= 1;
                effStartCol += 1;
                Helpers.WriteTextAt(text: cornerStart,
                    originRow: startRow, originCol: startCol,
                rowOffset: 0, colOffset: 0);
            }
            if (cornerEnd != "")
            {
                effLength -= 1;
                Helpers.WriteTextAt(text: cornerEnd,
                    originRow: startRow, originCol: startCol,
                rowOffset: 0, colOffset: effLength + 1);
            }

            for (int i = 0; i < effLength; i++)
            {
                Helpers.WriteTextAt(text: lineChar,
                    originRow: startRow, originCol: effStartCol,
                    rowOffset: 0, colOffset: i);
            }
        }


        /// <summary>
        /// Draws a vertical line of the given length (height). The length
        /// includes the corners, if given.
        /// </summary>
        /// <param name="startRow">The row to start the line in.</param>
        /// <param name="startCol">The column to start the line in.</param>
        /// <param name="length">The length of the line.</param>
        /// <param name="lineChar">The character to use for the line.</param>
        /// <param name="cornerStart">The character for the start corner.</param>
        /// <param name="cornerEnd">The charavter for the end corner.</param>
        /// <param name="color">The color to use for the line.</param>
        public static void DrawVerticalLine(int startRow, int startCol,
            int length, string lineChar = "│", string cornerStart = "┌",
            string cornerEnd = "└", ConsoleColor color = ConsoleColor.White)
        {
            Console.ForegroundColor = color;
            // The line length after substracting the spaces for the corners, if any
            int effLength = length;
            // The start row after adding the space for the corner, if any
            int effStartRow = startRow;
            // If a corner start or end is given, the effective length of the
            // line has to be reduced, as the corners take one space too.
            if (cornerStart != "")
            {
                effLength -= 1;
                effStartRow += 1;
                Helpers.WriteTextAt(text: cornerStart,
                    originRow: startRow, originCol: startCol,
                rowOffset: 0, colOffset: 0);
            }
            if (cornerEnd != "")
            {
                effLength -= 1;
                Helpers.WriteTextAt(text: cornerEnd,
                    originRow: startRow, originCol: startCol,
                rowOffset: effLength + 1, colOffset: 0);
            }

            // Drawing the left border
            for (int i = 0; i < effLength; i++)
            {
                Helpers.WriteTextAt(text: lineChar,
                    originRow: effStartRow, originCol: startCol,
                    rowOffset: i, colOffset: 0);
            }
        }

        /// <summary>
        /// Draws the window border around the game window.
        /// </summary>
        public static void DrawWindowBorder()
        {
            int height = Console.WindowHeight;
            int width = Console.WindowWidth;
            int originRow = 0;
            int originCol = 0;
                        
            // Drawing the top border
            Helpers.DrawHorizontalLine(startRow: originRow, startCol: originCol, length: width,
               lineChar: "═", cornerStart: "╔", cornerEnd: "╗");

            // Drawing the bottom border
            Helpers.DrawHorizontalLine(startRow: height - 1, startCol: originCol, length: width,
               lineChar: "═", cornerStart: "╚", cornerEnd: "╝");

            // Drawing the left border
            Helpers.DrawVerticalLine(startRow: originRow + 1, startCol: originCol,
                length: height - 2, lineChar: "║", cornerStart: "", cornerEnd: "");

            // Drawing the right border
            Helpers.DrawVerticalLine(startRow: originRow + 1, startCol: width - 1,
                length: height - 2, lineChar: "║", cornerStart: "", cornerEnd: "");

            // Drawing the window caption
            var caption = " Sudoku ";
            Helpers.WriteTextAt(caption, originRow: originRow, originCol: originCol,
                rowOffset: 0, (width - caption.Length) / 2);
        }

        /// <summary>
        /// Draws the status bar.
        /// </summary>
        public static void DrawStatusBar(string text, bool error = false)
        {
            Console.BackgroundColor = ConsoleColor.DarkCyan;
            int height = Console.WindowHeight;
            int width = Console.WindowWidth;
            int originRow = Console.CursorTop;
            int originCol = Console.CursorLeft;

            WriteTextAt(text.PadRight(width),
                originRow: height - 1, originCol: 0, 0, 0);
            Console.BackgroundColor = ConsoleColor.DarkBlue;

        }

        /// <summary>
        /// Draws the game window.
        /// </summary>
        public static void DrawWindow(SudokuGame game)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();
            DrawWindowBorder();

            var statusText = $"Field: {game.CurrentField.Row}, {game.CurrentField.Col}";
            DrawStatusBar(statusText);


            game.DrawGameBoard();
            Console.SetCursorPosition(game.CursorPosition.Col,
                game.CursorPosition.Row);
        }
    }
}

