using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Net.Quic;

namespace MonoGame_Topic4_Time_and_sound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        SpriteFont bombFont;

        Texture2D bombTexture;
        Rectangle bombRect;

        Texture2D explosionTexture;

        Rectangle window;

        SoundEffect explosion;
        SoundEffectInstance explosionInstance;

        float seconds;
        bool exploded;

        Rectangle resetRect;

        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            this.Window.Title = "SQN";  

            bombRect = new Rectangle(50, 50, 700, 400);
            resetRect = new Rectangle(253, 132, 10, 17);

            seconds = 0;

            exploded = false;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            bombTexture = Content.Load<Texture2D>("bomb");
            bombFont = Content.Load<SpriteFont>("BombFont");
            explosion = Content.Load<SoundEffect>("explosion");
            explosionInstance = explosion.CreateInstance();
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            // this.Window.Title = mouseState.Position.ToString();

            if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position))
            {
                seconds = 0;
            }

            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (seconds >= 5 && !exploded)
            {
                seconds = 0;
                explosionInstance.Play();
                exploded = true;
            }
            if (explosionInstance.State == SoundState.Stopped && exploded)
            {
                Exit();
            }

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture, bombRect, Color.White);
            _spriteBatch.DrawString(bombFont, seconds.ToString("0:00"), new Vector2(270, 200), Color.Black);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
