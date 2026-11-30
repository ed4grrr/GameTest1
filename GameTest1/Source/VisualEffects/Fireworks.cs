using GameTest1;
using Microsoft.Xna.Framework.Graphics;
using System;
using Microsoft.Xna.Framework;

public class Fireworks
{
	private int _particleCount;

    private int lastSeenRightScore =0;
    private int lastSeenLeftScore =0;


    public int ParticleCount{ get; set; }
    private readonly Texture2D _texture;

	private Particle[] _particles;
    private string _colorOfBat;



    /// <summary>
    /// constructor for score celebration
    /// </summary>
    /// <param name="texture"></param>
    /// <param name="particleCount"></param>
    /// <param name="bounds"></param>
    public Fireworks(Texture2D texture, int particleCount, Rectangle bounds )
	{
        _texture = texture;
        _particleCount = particleCount;
        _particles = new Particle[_particleCount];
        

    }


    /// <summary>
    /// used to initialize each explosion 
    /// CALL BEFORE EACH EXPLOSION
    /// </summary>
    /// <param name="position"> the area where all particles spawn</param>
	internal void InitializeParticles(Vector2 position)
	{
        
        for(int i = 0; i < _particleCount; i++)
        {
            float angle = MathHelper.ToRadians(Random.Shared.Next(360));
            float speed = Random.Shared.NextSingle() * 100f;
            Vector2 velocity = new Vector2(
                (float)Math.Cos(angle) * speed,
                (float)Math.Sin(angle) * speed);
            Color color = new Color(
                Random.Shared.Next(256),
                Random.Shared.Next(256),
                Random.Shared.Next(256));
            float lifetime = Random.Shared.NextSingle() * 1f +0.1f; // Lifetime between 0.1 and 1.1 seconds
            _particles[i] = new Particle(position, velocity, color, lifetime);
        }

    }



    /// <summary>
    /// method to call when firework needs to be drawn
    /// </summary>
    /// <param name="spriteBatch"> the current batch of sprites being drawn</param>
    /// <param name="font1"> the font to be used for the scoring message</param>
    /// <param name="bounds"> used to center scoring message</param>
    public void Draw(SpriteBatch spriteBatch, SpriteFont font1, Rectangle bounds)
	{
        // draw a string stating color of bat

        Vector2 FontOrigin = font1.MeasureString(_colorOfBat);

        //draw string just above the center of the screen
        spriteBatch.DrawString(font1, $"{_colorOfBat} Scored!", new Vector2(bounds.Center.X, bounds.Center.Y - 50), Color.White, 0, FontOrigin, 1.0f, SpriteEffects.None, 0.5f);

        foreach (var particle in _particles)
        {
            if (particle != null && particle.Lifetime > 0)
            {
                particle.Draw(spriteBatch, _texture);
            }
        }
    }


    /// <summary>
    /// Called when firework needs updating
    /// </summary>
    /// <param name="deltaTime"></param>
    public void Update(float deltaTime)
    {
        foreach (var particle in _particles)
        {
            if (particle != null && particle.Lifetime > 0)
            {
                particle.Update(deltaTime);
            }
        }
    }


    /// <summary>
    /// used to check if all particles' lifetimes are 0 or less.
    /// </summary>
    /// <returns> true if some particles still survive, false if none survive</returns>
    public bool IsAlive()
    {
        foreach (var particle in _particles)
        {
            if (particle != null && particle.Lifetime > 0)
            {
                return true;
            }
        }
        return false;
    }

    /// <summary>
    /// Checks whether either score has changed. used to determine if the fireworks should be displayed and which color of bat scored. 
    /// </summary>
    /// <param name="leftScore">The current score for the left side.</param>
    /// <param name="rightScore">The current score for the right side.</param>
    /// <returns><see langword="true"/> when the left or right score differs from the previously recorded score; otherwise, <see
    /// langword="false"/>.</returns>
    public bool CheckForScoreChange(int leftScore, int rightScore)
    {
        if (leftScore != lastSeenLeftScore )
        {
            lastSeenLeftScore = leftScore;
            lastSeenRightScore = rightScore;
            _colorOfBat = "Red";
            return true;
        }


        if (rightScore != lastSeenRightScore)
        {

            lastSeenLeftScore = leftScore;
            lastSeenRightScore = rightScore;
            _colorOfBat = "Blue";
            return true;
        }
        return false;
    }

}
