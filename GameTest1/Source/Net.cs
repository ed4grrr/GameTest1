using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace GameTest1
{
    public sealed class Net
    {
        private readonly Texture2D _texture;

        public Net(Texture2D texture)
        {
            _texture = texture;
        }

        public void Draw(SpriteBatch spriteBatch, Rectangle screen)
        {
            int x = screen.Left + screen.Width / 2;

            for (int y = screen.Top; y < screen.Bottom; y += 20)
            {
                spriteBatch.Draw(_texture, new Vector2(x, y), Color.White * 0.2f);
            }
        }
    }
}