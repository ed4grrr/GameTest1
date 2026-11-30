using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameTest1
{

    /// <summary>
    /// controls and shows current score of each player
    /// </summary>
    internal class ScoreBoard
    {
        private int _leftScore;
        private int _rightScore;

        private readonly SpriteFont _scoreFont;

        

        internal int LeftScore { get => _leftScore; set => _leftScore = value; }
        internal int RightScore { get => _rightScore; set => _rightScore = value; }


        /// <summary>
        /// used to keep and display score
        /// </summary>
        /// <param name="scoreFont"></param>
        public ScoreBoard(SpriteFont scoreFont)
        {
            _scoreFont = scoreFont;
            
        }


        /// <summary>
        /// calld during game's draw call
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="screen"></param>
        internal void Draw(SpriteBatch spriteBatch, Rectangle screen)
        {
            string scoreText = $"{_leftScore} - {_rightScore}";
            Vector2 textSize = _scoreFont.MeasureString(scoreText);
            Vector2 position = new Vector2(
                screen.Left + (screen.Width - textSize.X) / 2f,
                screen.Top + 20);
            spriteBatch.DrawString(_scoreFont, scoreText, position, Color.White);
        }


        /// <summary>
        /// resets the scoreboard
        /// </summary>
        internal void Reset()
        {
            _leftScore = 0;
            _rightScore = 0;
        }



        /// <summary>
        /// determines who scored a point based on the BallExit value provided.
        /// </summary>
        /// <param name="exit"> the BallExit the ball just took *either left, right or None*</param>
        internal void UpdateScore(BallExit exit)
        {
            if (exit == BallExit.Left)
            {
                _rightScore++;
            }
            else if (exit == BallExit.Right)
            {
                _leftScore++;
            }
        }






    }











}