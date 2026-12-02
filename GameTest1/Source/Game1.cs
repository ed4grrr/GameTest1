
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace GameTest1
{
    public partial class Game1 : Microsoft.Xna.Framework.Game
    {
        // Game state variables
        private Ball _ball;
        private Bat _leftBat;
        private Bat _rightBat;
        private Net _net;
        private ScoreBoard _scoreBoard;

        private Fireworks _fireworks;

        private PauseMenu _pauseMenu;


        // Game content variables
        private Texture2D _batTexture;
        private Texture2D _ballTexture;
        private SpriteFont _scoreFont;
        private SoundEffect _hitSound;



        // Graphics Engine variables
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            //create a new SpriteBatch, which can be used to draw textures quickly
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Get the screen bounds for positioning the bats and ball.
            Rectangle screen = GraphicsDevice.Viewport.Bounds;

            // Load the bat texture and create the bats.
            _batTexture = Content.Load<Texture2D>("bat");
            float batY = (screen.Height - _batTexture.Height) / 2f;
            _leftBat = new Bat(_batTexture, new Vector2(20, batY), 400f, Keys.W, Keys.S);
            _rightBat = new Bat(_batTexture, new Vector2(screen.Width - 20 - _batTexture.Width, batY), 400f, Keys.Up, Keys.Down);
            _leftBat.Color = Color.Red;
            _rightBat.Color = Color.Blue;

            // Load the ball texture and create the net and ball.
            // The net reuses the bat texture, but is drawn with a different color and transparency.
            _ballTexture = Content.Load<Texture2D>("ball");
            _net = new Net(_ballTexture);
            // Load the fireworks texture and create the fireworks effect.
            _fireworks = new Fireworks(_ballTexture, 100, GraphicsDevice.Viewport.Bounds);
            // Create the ball and reset it to start moving to the right.
            _hitSound = Content.Load<SoundEffect>("hit");
            _ball = new Ball(_ballTexture, _hitSound, 400f);
            _ball.Reset(BallExit.Right, GraphicsDevice.Viewport.Bounds);



            // Load the score font and create the scoreboard.
            _scoreFont = Content.Load<SpriteFont>("Fonts/Score");
            _scoreBoard = new ScoreBoard(_scoreFont);
            _pauseMenu = new PauseMenu(_scoreFont, Keys.P);






        }

        protected override void Update(GameTime gameTime)
        {
            KeyboardState keyboard = Keyboard.GetState();
#if !__IOS__
            // Exit the game if the Back button (GamePad) or Escape key (Keyboard) is pressed.
            // (iOS does not allow programmatically closing an app.)
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || keyboard.IsKeyDown(Keys.Escape))
                Exit();
#endif
           _pauseMenu.Update(gameTime, keyboard);

            if (!_pauseMenu.IsPaused)
            {
                ResumeGame(gameTime, keyboard);
            }
        }
        /// <summary>
        /// Function to hold running game logic. Used to enable pausing
        /// </summary>
        /// <param name="gameTime"></param>
        /// <param name="keyboard"></param>
        private void ResumeGame(GameTime gameTime, KeyboardState keyboard)
        {
            GameSettings.MuteGame(gameTime, keyboard);

            float elapsed = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Rectangle screen = GraphicsDevice.Viewport.Bounds;


            _leftBat.Update(gameTime, keyboard, screen);
            _rightBat.Update(gameTime, keyboard, screen);
            GameRules.ColorBallAfterCollision(_ball, _leftBat, _rightBat);
            GameRules.DetectScoringAction(screen, gameTime, _ball, _scoreBoard, _leftBat, _rightBat);


            if (_fireworks.CheckForScoreChange(_scoreBoard.LeftScore, _scoreBoard.RightScore))
                _fireworks.InitializeParticles(new Vector2(screen.Center.X, screen.Center.Y));

            if (_fireworks.IsAlive())
                _fireworks.Update(elapsed);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            if (_pauseMenu.IsPaused)
            {
                //ResumeDraw();
                _pauseMenu.Draw(_spriteBatch, GraphicsDevice.Viewport.Bounds);
            }
            else
            {
                ResumeDraw();
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        private void ResumeDraw()
        {
            _net.Draw(_spriteBatch, GraphicsDevice.Viewport.Bounds);


            _leftBat.Draw(_spriteBatch);
            _rightBat.Draw(_spriteBatch);
            _ball.Draw(_spriteBatch);
            _scoreBoard.Draw(_spriteBatch, GraphicsDevice.Viewport.Bounds);
            if (_fireworks.IsAlive())
                _fireworks.Draw(_spriteBatch, _scoreFont, GraphicsDevice.Viewport.Bounds);

            GameSettings.DrawMuteStatus(_spriteBatch, _scoreFont);
        }













    }



}
