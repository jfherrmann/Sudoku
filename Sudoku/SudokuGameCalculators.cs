using System;
namespace Sudoku
{
	public partial class SudokuGame
	{
		/// <summary>
		/// Provides various methods for calculating field coordinates.
		/// </summary>
		public static class Calculators
		{
			/// <summary>
			/// Calculates the cursor coordinates for the given field
			/// row and colum
			/// </summary>
			/// <param name="row">The number row to calculate the
            /// coordinates for (1-9).</param>
			/// <param name="col">The number column to calculate the
            /// coordinates for (1-9).</param>
            /// <param name="originCursorCol">The origin column for the
            /// cursor positions.</param>
            /// <param name="originCursorRow">The origin row for the
            /// cursor position.</param>
			/// <returns>The cursor coordinates.</returns>
			public static CursorCoords CalculateCursorCoords(int row, int col,
                int originCursorCol, int originCursorRow)
			{
                // additional padding as the the field borders between the fields
                // also consume a row
                int rowAddition = 0;
                if (row > 3 && row< 7)
                {
                    rowAddition = 1;
                }
                else if (row >= 7)
                {
                    rowAddition = 2;
                }

                // ... the ame for the columns
                int colAddition = 0;
                if (col > 3 && col < 7)
                {
                    colAddition = 1;
                }
                else if (col >= 7)
                {
                    colAddition = 2;
                }

                int newRow =
                    originCursorRow
                    + (row - 1) * SudokuBlock.DIGIT_HEIGHT
                    + row
                    + (SudokuBlock.DIGIT_HEIGHT - 1) / 2 // if the field is padded top and bottom
                    + rowAddition; // space between the fieldsets
                int newCol =
                    originCursorCol
                    + (col - 1) * SudokuBlock.DIGIT_WIDTH
                    + col
                    + (SudokuBlock.DIGIT_WIDTH - 1) / 2 // if the field is padded left and right
                    + colAddition; // space between the fieldsets

                return new CursorCoords(row: newRow, col: newCol);
            }


            /// <summary>
            /// Calculates the index of the active block (1-3, 1-3) based
            /// on the given number row and number column.
            /// </summary>
            /// <param name="row">Number row to calculate for (1-9)</param>
            /// <param name="col">Number column to calculate for (1-9)</param>
            /// <returns>The active block coordinates.</returns>
            public static ActiveBlock CalculateActiveBlock(
                int row, int col)
            {
                int blockRow = 1;
                int blockCol = 1;

                // finding out which field (consisting of 9 digits)
                if (row > 3 && row < 7)
                {
                    blockRow = 2;
                }
                else if (row >= 7)
                {
                    blockRow = 3;
                }
                if (col > 3 && col < 7)
                {
                    blockCol = 2;
                }
                else if (col >= 7)
                {
                    blockCol = 3;
                }

                return new ActiveBlock(row: blockRow, col: blockCol);
            }


            /// <summary>
            /// Calculates the index of the field relative to the current block
            /// (1-3, 1-3).
            /// </summary>
            /// <param name="row">The number row to calculate (1-9).</param>
            /// <param name="col">The number col to calculate (1-9).</param>
            /// <returns>The coordinates pair.</returns>
            public static ActiveField CalculateActiveFieldInBlock(
                int row, int col)
            {
                var block = CalculateActiveBlock(row: row, col: col);
                int relativeRow = row - (block.Row - 1) * 3;
                int relativeCol = col - (block.Col - 1) * 3;

                return new ActiveField(row: relativeRow, col: relativeCol);
            }
        }
	}
}

