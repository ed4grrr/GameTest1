using Microsoft.Xna.Framework.Graphics;
using System;
using Microsoft.Xna.Framework;

namespace GameTest1
{

    /// <summary>
    /// Represents a particle with position, velocity, color, and lifetime.
    /// </summary>
    internal class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public Color Color;
        public float Lifetime;


        /// <summary>
        /// used when creating fireworks.
        /// </summary>
        /// <param name="position">The initial position of the particle.</param>
        /// <param name="velocity">The initial velocity of the particle.</param>
        /// <param name="color">The color of the particle.</param>
        /// <param name="lifetime">The lifetime of the particle in seconds.</param>
        public Particle(Vector2 position, Vector2 velocity, Color color, float lifetime)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            Lifetime = lifetime;
        }

        /// <summary>
        /// called when Game's Update is called
        /// </summary>
        /// <param name="deltaTime"></param>
        public void Update(float deltaTime)
        {
            Position += Velocity * deltaTime;
            Lifetime -= deltaTime;
        }


        /// <summary>
        /// called when game's draw is called
        /// Allows for texture to be arbitrarily chosen when called
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="texture"></param>
        public void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            spriteBatch.Draw(texture, Position, Color);
        }
    }
}

