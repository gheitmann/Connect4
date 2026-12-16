using System;

namespace Connect4
{
  /// <summary>
  /// Monitors The State of a Game Board of width [columns] w, height [rows] h,
  /// and maintains each possible winning combination of places on the
  /// game board.
  /// </summary>

  public class State
  {

    private int winPlaces = 69, maxPieces = 42, Empty = 2;
    private static bool[, ,] map;
    public int[,] board;
    private int[,] score;
    private int numPieces;
    private int w = 7, h = 6, n = 4;

    public int getW()
    {
      return w;
    }
    public int getH()
    {
      return h;
    }
    public int getN()
    {
      return n;
    }

    public State(int width, int height, int towin)
    {
      this.w = width;
      this.h = height;
      this.n = towin;

      winPlaces = (h * (w - n + 1)) + (w * (h - n + 1)) + (2 * ((h - n + 1) * (w - n + 1)));
      maxPieces = w * h;
      this.board = new int[w, h];
      this.score = new int[Empty, winPlaces];
      int i, j, k, count = 0;

      if (map == null)
      {
        map = new bool[w, h, winPlaces];
        for (i = 0; i < w; i++)
          for (j = 0; j < h; j++)
            for (k = 0; k < winPlaces; k++)
              map[i, j, k] = false;

        // Set the horizontal win positions

        for (i = 0; i < h; i++)
          for (j = 0; j < (w - n) + 1; j++)
          {
            for (k = 0; k < n; k++)
              map[j + k, i, count] = true;
            count++;
          }

        // Set the vertical win positions

        for (i = 0; i < w; i++)
          for (j = 0; j < (h - n) + 1; j++)
          {
            for (k = 0; k < n; k++)
              map[i, j + k, count] = true;
            count++;
          }

        // Set the forward diagonal win positions

        for (i = 0; i < (h - n) + 1; i++) //(i = 0; i < h - n; i++)
          for (j = 0; j < (w - n) + 1; j++)
          {
            for (k = 0; k < n; k++)
              map[j + k, i + k, count] = true;
            count++;
          }

        // Set the backward diagonal win positions
        ///
        /// NOTE: the following nested loop is buggy...
        /// one of the limit calculations is wrong...
        /// result is that various combinations of
        /// column x row sizes will cause either an exception
        /// or will let a winning sequence be missed.
        ///

        for (i = 0; i < (h - n) + 1; i++)//(i = 0; i < h - n; i++)
          for (j = w - 1; j >= w - n; j--)
          { // ;j >= w - n + 1;
            for (k = 0; k < n; k++)
              map[j - k, i + k, count] = true;
            count++;
          }
      }

      // Initialize the board

      for (i = 0; i < w; i++)
        for (j = 0; j < h; j++)
          board[i, j] = Empty;

      // Initialize the scores

      for (i = 0; i < 2; i++)
        for (j = 0; j < winPlaces; j++)
          score[i, j] = 1;

      numPieces = 0;

    }
    public State(State state, int width, int height, int towin)
    {
      this.w = width;
      this.h = height;
      this.n = towin;

      // work out the winning combinations on the given boardsize
      // this is the number of times we can fit a unique line of
      // length(n) in a board of height(h) by width(w)

      winPlaces = (h * (w - n + 1)) + (w * (h - n + 1)) + (2 * ((h - n + 1) * (w - n + 1)));

      // work out how many pieces will fill the board

      maxPieces = w * h;

      // create the board with the given height and width

      this.board = new int[w, h];

      // create an array to track player points for each move

      this.score = new int[Empty, winPlaces];

      // Copy the current board onto this one

      for (int i = 0; i < w; i++)
        for (int j = 0; j < h; j++)
          board[i, j] = state.board[i, j];

      // Copy the current scores onto this one

      for (int i = 0; i < 2; i++)
        for (int j = 0; j < winPlaces; j++)
          score[i, j] = state.score[i, j];
      numPieces = state.numPieces;
    }

    // winscore = 2^n IE. 4 balls in a row to win is 2^4 = 16

    public bool isWinner(int player)
    {
      double winscore = Math.Pow(2, n);
      for (int i = 0; i < winPlaces; i++)
        if (score[player, i] == winscore)
          return true;
      return false;
    }

    public bool isTie()
    {
      return (numPieces == maxPieces);
    }

    public int dropPiece(int player, int xPos)
    {
      int yPos = 0;

      // drop from the top to the first empty slot
      // ******** access an animation simulation routine
      // through here...

      while ((board[xPos, yPos] != Empty) && (++yPos < h)) ;
      if (yPos == h) // if the column is full
        return -1;

      // otherwise the move is OK
      // record the player now in that position

      board[xPos, yPos] = player;
      numPieces++;

      // check the game state...

      updateScore(player, xPos, yPos);
      return yPos;
    }

    // evaluate continues Connect4Engine.computerMove method
    // with alternate players

    public int evaluate(int player, int level, int depth, int alpha, int beta)
    {
      int goodness, best, maxab = alpha;
      if (level != depth)
      {
        best = -30000;

        // drop into each column

        for (int i = 0; i < w; i++)
        {
          State tempState = new State(this, w, h, n);

          // if the column is full go to the next column...

          if (tempState.dropPiece(getOtherPlayer(player), i) < 0)
            continue;

          // if the drop is a winner this is as far as we go in this
          // look forward...

          if (tempState.isWinner(getOtherPlayer(player)))
            goodness = 25000 - depth;
          else

            // otherwise play the other players turn and see what they
            // can do.

            goodness = tempState.evaluate(getOtherPlayer(player),
              level, depth + 1, -beta, -maxab);

          // if their turn was better than ours, remember it.

          if (goodness > best)
          {
            best = goodness;

            // if this is the best so far remember it.

            if (best > maxab)
              maxab = best;
          }

          // logic error occurred - passed int limit
          // simulates human error :)

          if (best > beta)
            break;
        }
        return -best;
      }
      return (calcScore(player) - calcScore(getOtherPlayer(player)));
    }

    // total a players score

    private int calcScore(int player)
    {
      int s = 0;
      for (int i = 0; i < winPlaces; i++)
        s += score[player, i];
      return s;
    }

    // update the score array. If a map array coordinate is true,
    // find which player is in that square and add the player number
    // to the scoreboard.

    private void updateScore(int player, int x, int y)
    {
      for (int i = 0; i < winPlaces; i++)
        if (map[x, y, i])
        {
          score[player, i] <<= 1;
          score[getOtherPlayer(player), i] = 0;
        }
    }

    // swap player focus

    private int getOtherPlayer(int player)
    {
      return (1 - player);
    }

    // replaces game winner with temp value for animation routine

    public int flashit(int lux)
    {
      double winner = Math.Pow(2, n);
      int i, j, k = 0;
      int winplayer = 1;
      for (i = 0; i < 2; i++)
      {
        for (j = 0; j < winPlaces; j++)
        {
          if (score[i, j] == (int)winner)
            k = j;
        }
      }
      for (i = 0; i < w; i++)
      {
        for (j = 0; j < h; j++)
        {
          if (map[i, j, k] == true)
          {
            winplayer = board[i, j];
            board[i, j] = lux;
          }
        }
      }
      return winplayer;
    }
  }
}

