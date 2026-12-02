

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace GameTest1
{
    internal static class GameSettings
    {
        
        private static bool isMuted = false;

        private static double _muteToggleDelay = 0.5; // Delay in seconds
        private static double _timeSinceLastMuteToggle = 0; // Time since the last toggle

        internal static bool IsMuted { get => isMuted; set => isMuted = value; }


        /// <summary>
        /// Toggles the game audio volume when the M key is down.
        /// </summary>
        /// <param name="keyboard">The keyboard state used to check whether the M key is down.</param>
        internal static void MuteGame(GameTime gameTime, KeyboardState keyboard)
        {
            if (KeyPressManager.readKeyWithDelay(gameTime, keyboard, Keys.M, ref _timeSinceLastMuteToggle, _muteToggleDelay))
            {
                isMuted = !isMuted;
                if (isMuted)
                {

                    MediaPlayer.Volume = 0f;
                    SoundEffect.MasterVolume = 0f;
                }
                else
                {
                    MediaPlayer.Volume = 1f;
                    SoundEffect.MasterVolume = 1f;
                }
            }


        }

        /// <summary>
        /// creates visual feedback for the player to see if the game is muted or not.
        /// </summary>
        /// <param name="spriteBatch">The sprite batch used to draw the mute status.</param>
        /// <param name="scoreFont">The font used to draw the mute status.</param>
        internal static void DrawMuteStatus(SpriteBatch spriteBatch, SpriteFont scoreFont)
        {
            // Draw the mute status in the top left corner of the screen.
            string muteStatus = isMuted ? "Muted" : "Unmuted";
            Vector2 muteStatusPosition = new Vector2(20, 20);
            spriteBatch.DrawString(scoreFont, muteStatus, muteStatusPosition, Color.White);
        }
    }
}