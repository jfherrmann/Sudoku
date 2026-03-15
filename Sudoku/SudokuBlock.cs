using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sudoku
{
    /// <summary>
    /// Represents a sudoku field containing 9 numbers.
    /// </summary>
    public class SudokuBlock
    {
        /// <summary>
        /// Width of one number digit in the sudoku field
        /// </summary>
        public const int DIGIT_WIDTH = 3;
        /// <summary>
		/// Height of one number digit in the sudoku field
		/// </summary>
        public const int DIGIT_HEIGHT = 1;
        /// <summary>
		/// Width of the complete field, sum of the digit widths plus 4 lines
		/// </summary>
        public const int FIELD_WIDTH = DIGIT_WIDTH * 3 + 4;
        /// <summary>
		/// Height of the complete field, sum of the digit heights plus 4 lines
		/// </summary>
        public const int FIELD_HEIGHT = DIGIT_HEIGHT * 3 + 4;

        /// <summary>
        /// The numbers of this field (row, col)
        /// </summary>
        private int[,] _numbers = new int[3, 3];

        /// <summary>
        /// The numbers of this sudoku field.
        /// </summary>
        public int[,] Numbers
        {
            get { return _numbers; }
        }

        /// <summary>
        /// Error status of the number fields, those who are set to true,
        /// have errors.
        /// </summary>
        private bool[,] _errors = new bool[3, 3];

        public SudokuBlock()
        {
        }

        /// <summary>
        /// Sets the given number at the given position.
        /// The top left field has the index 0,0 and the bottom right
        /// field has the index 2,2.
        /// </summary>
        /// <param name="row">The row of the number to set</param>
        /// <param name="col">The column of the number to set</param>
        /// <param name="number">The number to set</param>
        public void SetNumber(int row, int col, int number)
        {
            // ignoring invalid numbers
            if (number > 9 || number < 0)
            {
                return;
            }

            try
            {
                this._numbers[row, col] = number;
                this.CheckForErrors();
            }
            catch (IndexOutOfRangeException)
            {
                // Ignoring invalid indices
                return;
            }
        }


        /// <summary>
        /// Returns the number at the given position. The top left field has
        /// the index 0,0 and the bottom right field has the number 2,2.
        ///
        /// In case of invalid indices, -1 is returned.
        /// 
        /// </summary>
        /// <param name="row">The row of the number to retrieve.</param>
        /// <param name="col">The column of the number to retrieve.</param>
        public int GetNumber(int row, int col)
        {
            try
            {
                return this._numbers[row, col];
            }
            catch (IndexOutOfRangeException)
            {
                // Ignoring invalid indices
                return -1;
            }
        }


        /// <summary>
        /// Checks, which of the number fields might have an error
        /// </summary>
        private void CheckForErrors()
        {
            // all numbers that occur more than once have an error.
            var errorNumbers = new List<int>();
            for (int i = 1; i < 10; i++)
            {
                if (this.CountNumberOccurences(i) > 1)
                {
                    errorNumbers.Add(i);
                }
            }

            // setting the error flags in the error array for all numbers that
            // are marked as error.
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (errorNumbers.Contains(this._numbers[i, j]))
                    {
                        this._errors[i, j] = true;
                    }
                    else
                    {
                        this._errors[i, j] = false;
                    }
                }
            }
        }

        /// <summary>
        /// Counts the occurences of the given number in the sudoku block.
        /// </summary>
        /// <param name="number">The number to check for.</param>
        /// <returns>The occurrences of the given number.</returns>
        private int CountNumberOccurences(int number)
        {
            var result = 0;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (this._numbers[i, j] == number) { result++; }
                }
            }
            return result;
        }

        /// <summary>
        /// Draws the sudoku field to the console.
        /// </summary>
        /// <param name="startRow">The row to start the drawing.</param>
        /// <param name="startCol">The column to start the drawing.</param>
        /// <param name="drawTop">If true, the top border is drawn.</param>
        /// <param name="drawBottom">If true, the bottom border is drawn.</param>
        /// <param name="drawLeft">If true, the left border is drawn.</param>
        /// <param name="drawRight">If true, the right border is drawn.</param>
        public void DrawField(int startRow, int startCol, bool drawTop = true,
            bool drawBottom = true, bool drawLeft = true, bool drawRight = true)
        {
            // Draw the top border
            if (drawTop)
            {
                Helpers.DrawHorizontalLine(startRow: startRow, startCol: startCol,
                    length: FIELD_WIDTH);
            }
            // Draw the bottom border
            if (drawBottom)
            {
                Helpers.DrawHorizontalLine(
                    startRow: startRow + FIELD_HEIGHT - 1,
                    startCol: startCol,
                    length: FIELD_WIDTH,
                    cornerStart: "└", cornerEnd: "┘");
            }
            // Draw the left border
            if (drawLeft)
            {
                Helpers.DrawVerticalLine(
                    startRow: startRow,
                    startCol: startCol,
                    length: FIELD_HEIGHT);
            }
            // Draw the right border
            if (drawRight)
            {
                Helpers.DrawVerticalLine(
                    startRow: startRow,
                    startCol: startCol + FIELD_WIDTH - 1,
                    length: FIELD_HEIGHT,
                    cornerStart: "┐", cornerEnd: "┘");
            }

            // Draw the inside grid
            Helpers.DrawVerticalLine(
                startRow: startRow,
                startCol: startCol + DIGIT_WIDTH + 1,
                length: FIELD_HEIGHT, cornerStart: "┬", cornerEnd: "┴",
                color: ConsoleColor.DarkGray);
            Helpers.DrawVerticalLine(
                startRow: startRow,
                startCol: startCol + DIGIT_WIDTH * 2 + 2,
                length: FIELD_HEIGHT, cornerStart: "┬", cornerEnd: "┴",
                color: ConsoleColor.DarkGray);
            Helpers.DrawHorizontalLine(
                startRow: startRow + DIGIT_HEIGHT + 1,
                startCol: startCol,
                length: FIELD_WIDTH, cornerStart: "├", cornerEnd: "┤",
                color: ConsoleColor.DarkGray);
            Helpers.DrawHorizontalLine(
                startRow: startRow + DIGIT_HEIGHT * 2 + 2,
                startCol: startCol,
                length: FIELD_WIDTH, cornerStart: "├", cornerEnd: "┤",
                color: ConsoleColor.DarkGray);

            // Draw the crossed in the field
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Helpers.WriteTextAt("┼", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT + 1, colOffset: DIGIT_WIDTH + 1);
            Helpers.WriteTextAt("┼", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT + 1, colOffset: DIGIT_WIDTH * 2 + 2);
            Helpers.WriteTextAt("┼", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT * 2 + 2, colOffset: DIGIT_WIDTH + 1);
            Helpers.WriteTextAt("┼", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT * 2 + 2, colOffset: DIGIT_WIDTH * 2 + 2);

            // Draw the crossings on the outside border - white again
            // TODO: Optimize line drawings to avoid double drawing on one positon,
            //		 Especially for the crossings.
            Console.ForegroundColor = ConsoleColor.White;
            Helpers.WriteTextAt("┬", originRow: startRow, originCol: startCol,
                rowOffset: 0, colOffset: DIGIT_WIDTH + 1);
            Helpers.WriteTextAt("┬", originRow: startRow, originCol: startCol,
                rowOffset: 0, colOffset: DIGIT_WIDTH * 2 + 2);
            Helpers.WriteTextAt("┴", originRow: startRow, originCol: startCol,
                rowOffset: FIELD_HEIGHT - 1, colOffset: DIGIT_WIDTH + 1);
            Helpers.WriteTextAt("┴", originRow: startRow, originCol: startCol,
                rowOffset: FIELD_HEIGHT - 1, colOffset: DIGIT_WIDTH * 2 + 2);
            Helpers.WriteTextAt("├", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT + 1, colOffset: 0);
            Helpers.WriteTextAt("├", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT * 2 + 2, colOffset: 0);
            Helpers.WriteTextAt("┤", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT + 1, colOffset: FIELD_WIDTH - 1);
            Helpers.WriteTextAt("┤", originRow: startRow, originCol: startCol,
                rowOffset: DIGIT_HEIGHT * 2 + 2, colOffset: FIELD_WIDTH - 1);

            // Write the numbers
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    var value = this._numbers[i, j].ToString();
                    var hasError = this._errors[i, j];
                    if (value != "0")
                    {
                        var rowOffset = i * DIGIT_HEIGHT + i + 1 + (DIGIT_HEIGHT - 1) / 2;
                        var colOffset = j * DIGIT_WIDTH + j + 1 + (DIGIT_WIDTH - 1) / 2;
                        if (hasError)
                        {
                            Helpers.WriteTextAt(value,
                                originRow: startRow,
                                originCol: startCol,
                                rowOffset: rowOffset,
                                colOffset: colOffset,
                                useColor: true,
                                color: ConsoleColor.Red
                            );
                        }
                        else
                        {
                            Helpers.WriteTextAt(value,
                                originRow: startRow,
                                originCol: startCol,
                                rowOffset: rowOffset,
                                colOffset: colOffset
                            );
                        }

                    }
                }
            }

        }
    }
}

