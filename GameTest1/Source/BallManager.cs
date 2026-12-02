using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace GameTest1
{
    /// <summary>
    /// Specifies the direction from which a ball exits.
    /// </summary>
    public enum BallExit
    {
        None,
        Left,
        Right
    }

    /// <summary>
    /// used to create ping-pong ball
    /// </summary>
    public sealed class Ball
    {
        private readonly Texture2D _texture;
        private readonly SoundEffect _hitSound;
        private readonly float _speed;

        private Vector2 _position;
        private Vector2 _velocity;
        private Color _color;


        /// <summary>
        ///  creates a new instance of the Ball class with the specified texture, hit sound, and speed.  
        /// </summary>
        /// <param name="texture">The texture of the ball.</param>
        /// <param name="hitSound">The sound effect played when the ball hits something.</param>
        /// <param name="speed">The speed of the ball.</param>
        public Ball(Texture2D texture, SoundEffect hitSound, float speed)
        {
            _texture = texture;
            _hitSound = hitSound;
            _speed = speed;
        }

        /// <summary>
        /// Gets the rectangular bounds occupied by the object.
        /// </summary>
        public Rectangle Bounds => new Rectangle(
            (int)_position.X, (int)_position.Y,
            _texture.Width, _texture.Height);

        /// <summary>
        /// Gets or sets the color of the ball.
        /// </summary>
        internal Color Color { get => _color; set => _color = value; }



        /// <summary>
        /// Resets the ball to the center of the screen with a specified exit direction and appearance.
        /// </summary>
        /// <param name="direction">The direction from which the ball exits.</param>
        /// <param name="screen">The rectangle defining the screen bounds.</param>
        /// <param name="color">The ball color, or the default value to select a random color.</param>
        public void Reset(BallExit direction, Rectangle screen, Color color=default)
        {
            _color = color == default ? new Color(
                Random.Shared.Next(256),
                Random.Shared.Next(256),
                Random.Shared.Next(256)) : color;

            _position = new Vector2(
                screen.Left + (screen.Width - _texture.Width) / 2f,
                screen.Top + (screen.Height - _texture.Height) / 2f);

            float verticalSpeed = (Random.Shared.NextSingle() - 0.5f) * _speed;
            int dir = direction == BallExit.Left ? -1 : 1;
            _velocity = new Vector2(dir * _speed, verticalSpeed);

            _hitSound.Play(1f, -1f, 0f);
        }



        /// <summary>
        /// call when updating balls position and checking for collisions with the screen and bats.
        /// </summary>
        /// <param name="gameTime"></param>
        /// <param name="screen"></param>
        /// <param name="leftBat"></param>
        /// <param name="rightBat"></param>
        /// <returns></returns>
        public BallExit Update(
            GameTime gameTime, Rectangle screen,
            Rectangle leftBat, Rectangle rightBat)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _position += _velocity * elapsed;

            if ((_position.Y < screen.Top && _velocity.Y < 0) ||
                (_position.Y > screen.Bottom - _texture.Height && _velocity.Y > 0))
            {
                _velocity.Y = -_velocity.Y;
                _hitSound.Play(0.5f, -0.5f, 0f);
            }

            if (_velocity.X < 0 && Bounds.Intersects(leftBat))
                Hit(leftBat);
            else if (_velocity.X > 0 && Bounds.Intersects(rightBat))
                Hit(rightBat);

            if (_position.X < screen.Left - _texture.Width)
                return BallExit.Left;

            if (_position.X > screen.Right)
                return BallExit.Right;

            return BallExit.None;
        }

        /// <summary>
        /// Draws the ball on the screen.
        /// </summary>
        /// <param name="spriteBatch">The sprite batch used to draw the ball.</param>
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, _color);
        }
        
        /// <summary>
        /// Handles the ball hitting a bat, updating its velocity and playing the hit sound.
        /// </summary>
        /// <param name="bat">The rectangle representing the bat that the ball hit.</param>
        private void Hit(Rectangle bat)
        {
            _velocity.X = -_velocity.X * 1.05f;

            float ballCenter = _position.Y + _texture.Height / 2f;
            float batCenter = bat.Y + bat.Height / 2f;
            _velocity.Y = (ballCenter - batCenter) * 6f;

            _hitSound.Play();
        }

    }
}