using System;
namespace Sudoku
{
	/// <summary>
	/// Represents a currently active field on the sudoku board, i.e.
	/// the field, the cursor is in.
	/// </summary>
	public readonly struct ActiveField
	{
		/// <summary>
		/// Initiates the active field coords
		/// </summary>
		/// <param name="row">The row of the cursor.</param>
		/// <param name="col">The col of the cursor.</param>
		public ActiveField(int row, int col)
		{
			this.Row = row;
			this.Col = col;
		}

		/// <summary>
		/// The row the cursor is currently in
		/// </summary>
		public int Row { get; }
		/// <summary>
		/// The column the cursor is currently in.
		/// </summary>
		public int Col { get; }
	}


    /// <summary>
    /// Represents a currently active block on the sudoku board, i.e.
    /// the block that has the field the cursor is in.
    /// </summary>
    public readonly struct ActiveBlock
    {
        /// <summary>
        /// Initiates the active field coords
        /// </summary>
        /// <param name="row">The row of the cursor.</param>
        /// <param name="col">The col of the cursor.</param>
        public ActiveBlock(int row, int col)
        {
            this.Row = row;
            this.Col = col;
        }

        /// <summary>
        /// The block row the cursor is currently in
        /// </summary>
        public int Row { get; }

        /// <summary>
        /// The block column the cursor is currently in.
        /// </summary>
        public int Col { get; }
    }


    /// <summary>
    /// Represents a Sudoku-Game.
    /// </summary>
    public partial class SudokuGame
	{
		/// <summary>
		/// The sudoku fields in the game
		/// </summary>
		private SudokuBlock[,] _fields = new SudokuBlock[3, 3];

		/// <summary>
		/// The numbers in the sudoku game
		/// </summary>
		private int[,] _numbers = new int[9, 9];

		/// <summary>
		/// The current position of the cursor
		/// </summary>
		public CursorCoords CursorPosition { get; private set; }

		/// <summary>
		/// The currently active field in the board.
		/// </summary>
		public ActiveField CurrentField { get; private set; }

		/// <summary>
		/// The currently active field relative to the current block.
		/// </summary>
		public ActiveField CurrentFieldInBlock { get; private set; }

		/// <summary>
		/// The currently active block in the board.
		/// </summary>
		public ActiveBlock CurrentBlock { get; private set; }

        /// <summary>
        /// The origin column to draw the board in.
        /// </summary>
        public int OriginCol { get; private set; }

        /// <summary>
        /// The origin row to draw the board in.
        /// </summary>
        public int OriginRow { get; private set; }


		/// <summary>
		/// Initiates a new sudoku game.
		/// </summary>
		/// <param name="originRow">The row to start drawing the game board in.</param>
		/// <param name="originCol">The col to start drawing the game board in.</param>
        public SudokuGame(int originRow, int originCol)
		{
			this.OriginRow = originRow;
			this.OriginCol = originCol;
			this.InitFields();
			this.CurrentField = new ActiveField(1, 1);
			this.CalculateCursorPosition();
			this.CalculateActiveBlock();
			this.CalculateActiveFieldInBlock();
		}


		/// <summary>
		/// Initializes the sudoku fields in the board.
		/// </summary>
		private void InitFields()
		{
			for(int i = 0; i < 3; i++)
			{
				for(int j = 0; j < 3; j++)
				{
					this._fields[i, j] = new SudokuBlock();
				}
			}
		}


		/// <summary>
		/// Calculates the current cursor position based on the currently
		/// active field.
		/// </summary>
		private void CalculateCursorPosition()
		{
			this.CursorPosition = Calculators.CalculateCursorCoords(
				this.CurrentField.Row, this.CurrentField.Col,
				this.OriginCol, this.OriginRow);
		}

		/// <summary>
		/// Moves the cursor to the next field below.
		/// </summary>
		public void MoveDown()
		{
			this.ChangeActiveField(rowOffset: 1, colOffset: 0);
		}

		/// <summary>
		/// Moves the cursor to the next field above.
		/// </summary>
		public void MoveUp()
		{
			this.ChangeActiveField(rowOffset: -1, colOffset: 0);
		}

		/// <summary>
		/// Moves the cursor to the next field on the right.
		/// </summary>
		public void MoveRight()
		{
			this.ChangeActiveField(rowOffset: 0, colOffset: 1);
		}

		/// <summary>
		/// Moves the cursor to the next field on the left.
		/// </summary>
		public void MoveLeft()
		{
			this.ChangeActiveField(rowOffset: 0, colOffset: -1);
		}

		/// <summary>
		/// Changes the active field by the given offsets. Rows and cols
		/// start again at the first one, if the last one has been passed and
		/// move to the last one if the first one has been passed.
		/// </summary>
		/// <param name="rowOffset">Row offset.</param>
		/// <param name="colOffset">Col offset.</param>
		private void ChangeActiveField(int rowOffset, int colOffset)
		{
			int newRow = this.CurrentField.Row + rowOffset;
			if(newRow > 9)
			{
				newRow = 1;
			} else if (newRow < 1)
			{
				newRow = 9;
			}

			int newCol = this.CurrentField.Col + colOffset;
			if(newCol > 9)
			{
				newCol = 1;
			} else if (newCol < 1)
			{
				newCol = 9;
			}

			this.CurrentField = new ActiveField(row: newRow, col: newCol);
			this.CalculateCursorPosition();
			this.CalculateActiveBlock();
			this.CalculateActiveFieldInBlock();
		}

		/// <summary>
		/// Returns a list of all numbers in the given row.
		/// </summary>
		/// <param name="row">The row to get the numbers of.</param>
		/// <returns></returns>
		private int[] GetNumbersInRow(int row)
		{
			int[] numbers = new int[9];

			return numbers;
		}

		/// <summary>
		/// Calculates the coordinates of the block the current field belongs
		/// to.
		/// </summary>
		private void CalculateActiveBlock()
		{
			this.CurrentBlock = Calculators.CalculateActiveBlock(
				row: this.CurrentField.Row,
				col: this.CurrentField.Col);
        }


		/// <summary>
		/// Calculates the coordinates of the currently active field in
		/// relation to the currently active block.
		/// </summary>
		private void CalculateActiveFieldInBlock()
		{
			this.CurrentFieldInBlock = Calculators.CalculateActiveFieldInBlock(
				row: this.CurrentField.Row,
				col: this.CurrentField.Col);
        }


		/// <summary>
		/// Retrieves the block, the current field belongs to.
		/// </summary>
		/// <returns>The block instance.</returns>
		private SudokuBlock GetCurrentBlock()
		{
            var currentBlock = this._fields[
				this.CurrentBlock.Row - 1,
				this.CurrentBlock.Col - 1];
			return currentBlock;
        }


		/// <summary>
		/// Updates the current field with the given number.
		/// </summary>
		/// <param name="number"></param>
		public void UpdateCurrentField(int number)
		{
			var currentBlock = this.GetCurrentBlock();
			currentBlock.SetNumber(row: this.CurrentFieldInBlock.Row - 1,
				col: this.CurrentFieldInBlock.Col - 1, number: number);
		}


		/// <summary>
		/// Draws the game board consisting of the sudoku fields.
		/// </summary>
		public void DrawGameBoard()
		{
			for(int i = 0; i < 3; i++)
			{
				for(int j = 0; j < 3; j++)
				{
					var field = this._fields[i, j];
                    if(field != null)
					{
						field.DrawField(
							startRow: this.OriginRow + i * SudokuBlock.FIELD_HEIGHT,
							startCol: this.OriginCol + j * SudokuBlock.FIELD_WIDTH);
					}
				}
			}
		}
	}
}

