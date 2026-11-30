using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
namespace GameTest1
{

    /// <summary>
    /// Represents a movable bat controlled by keyboard input.
    /// These represent each player and their paddle/bat
    /// </summary>
    public sealed class Bat
    {
        private readonly Texture2D _texture;
        private readonly float _speed;
        private Vector2 _position;
        private Color _color = Color.White;

        private Keys _upControl;
        private Keys _downControl;

        /// <summary>
        ///  the bats used within the game
        /// </summary>
        /// <param name="texture"> texture ball is using</param>
        /// <param name="position"> current position of ball</param>
        /// <param name="speed"> current speed of ball</param>
        /// <param name="upControl"> key to be pressed to move bat up</param>
        /// <param name="downControl">key to be preseed to move bat down</param>
        public Bat(Texture2D texture, Vector2 position, float speed, Keys upControl, Keys downControl)
        {
            _texture = texture;
            _position = position;
            _speed = speed;
            _upControl = upControl;
            _downControl = downControl;

        }

        public Rectangle Bounds => new Rectangle(
            (int)_position.X, (int)_position.Y,
            _texture.Width, _texture.Height);

        public Keys UpControl { get => _upControl; set => _upControl = value; }
        public Keys DownControl { get => _downControl; set => _downControl = value; }
        public Color Color { get => _color; set => _color = value; }

        
        /// <summary>
        /// Direction is -1 for up, 1 for down, or 0 to stay. 
        /// </summary>
        /// <param name="gameTime"></param>
        /// <param name="keyboard"></param>
        /// <param name="screen"></param>
        public void Update(GameTime gameTime, KeyboardState keyboard, Rectangle screen)
        {
            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            float direction = GetDirection(keyboard);
            _position.Y += direction * _speed * elapsed;
            _position.Y = MathHelper.Clamp(
                _position.Y, screen.Top, screen.Bottom - _texture.Height);
        }

        
        /// <summary>
        /// call when drawing required
        /// </summary>
        /// <param name="spriteBatch"></param>
        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _position, _color);
        }



        /// <summary>
        /// Returns -1 to move up, 1 to move down, or 0 to stay.
        /// used to control where bat will go next.
        /// </summary>
        /// <param name="keyboard"></param>
        /// <returns></returns>
        public float GetDirection(KeyboardState keyboard)
        {




            if (keyboard.IsKeyDown(_upControl))
            {
                return -1;
            }

            if (keyboard.IsKeyDown(_downControl))
            {
                return 1;
            }

            return 0;
        }
    }
}