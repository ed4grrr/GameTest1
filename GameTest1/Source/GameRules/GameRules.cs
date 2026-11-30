using Microsoft.Xna.Framework;

namespace GameTest1
{
  internal static class GameRules
    {
        internal static int WinningScore { get; set; } = 5;
        internal static bool IsGameOver(int leftScore, int rightScore)
        {
            return leftScore >= WinningScore || rightScore >= WinningScore;
        }


        /// <summary>
        /// used to see which bat last hit the ball.
        /// </summary>
        /// <param name="_ball"></param>
        /// <param name="_leftBat"></param>
        /// <param name="_rightBat"></param>
        internal static void ColorBallAfterCollision(Ball _ball, Bat _leftBat, Bat _rightBat)
        {
            if (_ball.Bounds.Intersects(_leftBat.Bounds))
            {
                _ball.Color = _leftBat.Color;
            }
            else if (_ball.Bounds.Intersects(_rightBat.Bounds))
            {
                _ball.Color = _rightBat.Color;
            }
        }

        /// <summary>
        /// used to detect when/if scoring occurs and who does it
        /// </summary>
        /// <param name="screen"></param>
        /// <param name="gameTime"></param>
        /// <param name="_ball"></param>
        /// <param name="_scoreBoard"></param>
        /// <param name="_leftBat"></param>
        /// <param name="_rightBat"></param>
        internal static void DetectScoringAction(Rectangle screen, GameTime gameTime, Ball _ball, ScoreBoard _scoreBoard, Bat _leftBat, Bat _rightBat)
        { 
            BallExit exit = _ball.Update(
                gameTime, screen,
                _leftBat.Bounds,
                _rightBat.Bounds);

            if (exit == BallExit.None) return;

            

            _scoreBoard.UpdateScore(exit);

            _ball.Reset(exit, screen);
        }
    }


}