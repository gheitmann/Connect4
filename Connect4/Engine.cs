using System;
using System.Drawing;

namespace Connect4
{
  /// <summary>
  /// Engine class handles the maintenance of player positions
  /// on the game board and determines winning sequences of tokens.
  /// </summary>
  public class Engine
  {
    private static Random rand = new Random(System.DateTime.Now.Millisecond);
    public State state;

    public Engine(int w, int h, int n)
    {
      state = new State(w, h, n);
    }

    public State getState()
    {
      return state;
    }
    // drop a 'player' piece  in column 'x'

    public Point makeMove(int player, int xPos)
    {
      int yPos = state.dropPiece(player, xPos);
      return (new Point(xPos, yPos));
    }

    // AI algorithm

    public Point computerMove(int player, int level)
    {
      int bestXPos = -1, goodness = 0, bestWorst = -30000;
      int numOfEqual = 0;

      // Simulate a drop in each of the columns

      for (int i = 0; i < state.getW(); i++)
      {
        State tempState = new State
          (state, state.getW(), state.getH(), state.getN());

        // If column is full, move on to the next column

        if (tempState.dropPiece(player, i) < 0)
          continue;

        // If this drop wins the game, then cool

        if (tempState.isWinner(player))
        {
          bestWorst = 25000;
          bestXPos = i;
        }

          // If its not a winner, run evaluate algorithm 'level' times
        // to find the best column to drop into. IE level 2 will
        // look Columns x 2 drops into the future... etc etc.

        else
          goodness = tempState.evaluate(player, level, 1, -30000,
            -bestWorst);

        // If this move looks better than the previous move remember it

        if (goodness > bestWorst)
        {
          bestWorst = goodness;
          bestXPos = i;
          numOfEqual = 1;
        }

        // If two moves are equally good, make a random choice

        if (goodness == bestWorst)
        {
          numOfEqual++;
          if (Math.Abs(rand.NextDouble()) % 10000 <
            (10000 / numOfEqual))
            bestXPos = i;
        }
      }

      // Drop the piece in the best column

      if (bestXPos >= 0)
      {
        int yPos = state.dropPiece(player, bestXPos);
        if (yPos >= 0)
          return (new Point(bestXPos, yPos));
      }
      return new Point(-1, -1);
    }

    // returns the state of the current gameboard

    public int[,] getBoard()
    {
      return state.board;
    }

    public bool isWinner(int player)
    {
      return state.isWinner(player);
    }

    public bool isTie()
    {
      return state.isTie();
    }
  }
}

