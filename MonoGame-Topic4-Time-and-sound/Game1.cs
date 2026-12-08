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

        Texture2D pliersTexture;
        Rectangle pliersRect;

        Texture2D explosionTexture;

        Rectangle window;

        SoundEffect explosion;
        SoundEffectInstance explosionInstance;

        SoundEffect cheer;

        float seconds;
        bool exploded;
        bool defused;

        Rectangle resetRect;

        Rectangle redWireRect;
        Rectangle greenWireRect;

        MouseState mouseState;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            this.Window.Title = "BOMBS AWAY!";  

            bombRect = new Rectangle(50, 50, 700, 400);
            resetRect = new Rectangle(253, 132, 10, 17);

            greenWireRect = new Rectangle(500, 160, 100, 50);
            redWireRect = new Rectangle(725, 200, 20, 50);

            pliersRect = new Rectangle(0, 0, 188, 164);

            seconds = 0;

            exploded = false;
            defused = false;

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
            explosionTexture = Content.Load<Texture2D>("explosionp");
            pliersTexture = Content.Load<Texture2D>("pliers");
            cheer = Content.Load<SoundEffect>("cheer");
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();
            // this.Window.Title = mouseState.Position.ToString();

            pliersRect.Location = mouseState.Position;

            if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position))
            {
                seconds = 0;
            }

            if (!defused && !exploded)
            {
                if (mouseState.LeftButton == ButtonState.Pressed && greenWireRect.Contains(mouseState.Position))
                {
                    explosionInstance.Play();
                    exploded = true;
                }

                if (mouseState.LeftButton == ButtonState.Pressed && redWireRect.Contains(mouseState.Position))
                {
                    seconds = 0;
                    cheer.Play();
                    defused = true;
                }

                seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (seconds >= 10 && !exploded)
                {
                    seconds = 0;
                    explosionInstance.Play();
                    exploded = true;
                }

                if (explosionInstance.State == SoundState.Stopped && exploded)
                {
                    Exit();
                } 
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

            if (exploded == true)
            {
                _spriteBatch.Draw(explosionTexture, window, Color.White);
            }

            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
