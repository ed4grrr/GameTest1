using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using Microsoft.Xna.Framework.Input;


/// <summary>
/// used to operate
/// </summary>
internal class PauseMenu
{
	private bool _isPaused;
	private SpriteFont _font;

    private Keys _pauseKey;
    private double _pauseToggleDelay = 0.5; // Delay in seconds
    private double _timeSinceLastToggle = 0; // Time since the last toggle


    internal PauseMenu(SpriteFont font, Keys pauseKey)
	{
		_font = font;
        _pauseKey = pauseKey;
	}

    internal bool IsPaused { get => _isPaused; set => _isPaused = value; }
	internal SpriteFont Font { get => _font; set => _font = value; }

    internal Keys PauseKey { get => _pauseKey; set => _pauseKey = value; }

    internal void Draw(SpriteBatch spriteBatch, Rectangle screen)
    {
        if (_isPaused)
        {
            string pauseText = "Game Paused";
            Vector2 textSize = _font.MeasureString(pauseText);
            Vector2 position = new Vector2(
                screen.Left + (screen.Width - textSize.X) / 2f,
                screen.Top + (screen.Height - textSize.Y) / 2f);
            spriteBatch.DrawString(_font, pauseText, position, Color.White);
        }
    }



    internal void Update(GameTime gameTime, KeyboardState keyboard)
    {
        

        if (KeyPressManager.readKeyWithDelay(gameTime, keyboard, _pauseKey, ref _timeSinceLastToggle, _pauseToggleDelay))
        {
            _isPaused = !_isPaused;
        }




    }



}
