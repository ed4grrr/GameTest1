using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;

internal static class KeyPressManager
{
	
	internal static bool readKeyWithDelay(GameTime gameTime, KeyboardState keyboard, Keys key, ref double timeSinceLastToggle, double toggleDelay)
	{
        double deltaTime = gameTime.ElapsedGameTime.TotalSeconds;
        if (timeSinceLastToggle > 0)
        {
            timeSinceLastToggle -= deltaTime;
        }

        if (keyboard.IsKeyDown(key) && timeSinceLastToggle <= 0)
        {
            timeSinceLastToggle = toggleDelay; // Reset the toggle delay
            return true;
        }
        return false;
    }


}
