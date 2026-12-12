using MGGameLibrary.Scenes;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;


namespace BossBattle
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public SceneManager _sceneManager;
        public SpriteFont titleFont;
        public Color _backgroundColour = Color.CornflowerBlue;
        public Texture2D textures;

        public Player player;
        public Enemy enemy;

        public List<Rectangle> obstacles;

        public float health = 100f;

        const int HEALTH_BAR_WIDTH = 300;
        const int HEALTH_BAR_HEIGHT = 30;

        public Texture2D _whitePixelTexture;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _sceneManager = new SceneManager();
            _sceneManager.ChangeScene(new FlashScene(this, 3.0f));
            textures = Content.Load<Texture2D>("textures");
            _whitePixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            _whitePixelTexture.SetData(new Color[] { Color.White });

            player = new Player(new Vector2(100, 100));
            enemy = new Enemy(new Vector2(300, 300), player, this);

            obstacles = new List<Rectangle>
            {
                new Rectangle(200, 150, 100, 20),
                new Rectangle(400, 300, 150, 30),
                new Rectangle(600, 100, 80, 40)
            };
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);




            titleFont = Content.Load<SpriteFont>("TitleText");
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            switch (_sceneManager.CurrentScene)
            {
                case FlashScene flashScene:
                    flashScene.Update(gameTime);
                    //mouse down skips it
                    if (flashScene.Finished || Mouse.GetState().LeftButton == ButtonState.Pressed)
                    {
                        _sceneManager.ChangeScene(new TitleScene("Boss Battle", this));
                    }
                    break;
                case TitleScene titleScene:
                    if (Keyboard.GetState().IsKeyDown(Keys.Space))
                    {

                        _sceneManager.CurrentScene = null;

                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.C))
                    {
                        _sceneManager.ChangeScene(new CreditScene(this));
                    }
                    break;

                case CreditScene creditScene:
                    creditScene.Update(gameTime);
                    if (Keyboard.GetState().IsKeyDown(Keys.T))
                    {
                        _sceneManager.ChangeScene(new TitleScene("Boss Battle", this));
                    }
                    break;
                case GameOverScreen gameOverScene:
                    gameOverScene.Update(gameTime);
                    if (Keyboard.GetState().IsKeyDown(Keys.R))
                    {
                        _sceneManager.ChangeScene(new TitleScene("Boss Battle", this));
                        
                    }
                    break;
                case PauseScene pauseScene:
                    pauseScene.Update(gameTime);
                    if (Keyboard.GetState().IsKeyDown(Keys.R))
                    {
                        _sceneManager.CurrentScene = null;

                    }
                    break;
                default:
                    if(Keyboard.GetState().IsKeyDown(Keys.P))
                    {
                        _sceneManager.ChangeScene(new PauseScene(this));
                    }
                    if(Keyboard.GetState().IsKeyDown(Keys.Q))
                    {
                        health--;
                    }


                    player.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
                    enemy.Update(player, (float)gameTime.ElapsedGameTime.TotalSeconds);
                    


                    base.Update(gameTime);

                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            

            switch (_sceneManager.CurrentScene)
            {
                case FlashScene flashScene:
                    flashScene.Draw(gameTime, _spriteBatch);
                    break;
                case TitleScene titleScene:
                    titleScene.Draw(gameTime, _spriteBatch);
                    break;
                case CreditScene creditScene:
                    creditScene.Draw(gameTime, _spriteBatch);
                    break;
                case GameOverScreen gameOverScene:
                    gameOverScene.Draw(gameTime, _spriteBatch);
                    break;
                default:
                    GraphicsDevice.Clear(_backgroundColour);

                    _spriteBatch.Begin();

                    for (int i = 0; i < obstacles.Count; i++)
                    {
                        _spriteBatch.Draw(textures, obstacles[i], new Rectangle(0, 256, 256, 256), Color.White);
                    }



                    Rectangle r = new Rectangle((int)(player._circle.Centre.X - player._circle.radius), (int)(player._circle.Centre.Y - player._circle.radius), (int)player._circle.radius * 2, (int)player._circle.radius * 2);
                    Rectangle r2 = new Rectangle((int)(enemy._circle.Centre.X - enemy._circle.radius), (int)(enemy._circle.Centre.Y - enemy._circle.radius), (int)enemy._circle.radius * 2, (int)enemy._circle.radius * 2);
                    _spriteBatch.Draw(textures, r, new Rectangle(256, 0, 256, 256), Color.White);
                    _spriteBatch.Draw(textures, r2, new Rectangle(512, 0, 256, 256), Color.White);


                    _spriteBatch.DrawString(titleFont, "Health: ", new Vector2(10, 10), Color.White);

                    //draw a black rectangle top middle of screen.

                    Rectangle borderRect = new Rectangle((GraphicsDevice.Viewport.Width - HEALTH_BAR_WIDTH) / 2, 20, HEALTH_BAR_WIDTH, HEALTH_BAR_HEIGHT);

                    _spriteBatch.Draw(_whitePixelTexture, borderRect, Color.Black);

                    float healthPercent = health / 100f;

                    Rectangle fillRect = new Rectangle(borderRect.X + 2, borderRect.Y + 2, (int)((HEALTH_BAR_WIDTH - 4) * healthPercent), HEALTH_BAR_HEIGHT - 4);

                    _spriteBatch.Draw(_whitePixelTexture, fillRect, Color.Red);

                    _spriteBatch.Draw(
    _whitePixelTexture,
    new Rectangle(
        (int)enemy.ChasePathTarget.X - 5,
        (int)enemy.ChasePathTarget.Y - 5,
        10,
        10),
    Color.Yellow);


                    _spriteBatch.End();
                    base.Draw(gameTime);
                    break;
            }

            base.Draw(gameTime);
        }
    }
}
