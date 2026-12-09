using MGGameLibrary.Scenes;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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

            player = new Player(new Vector2(100, 100));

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

                    //if(Keyboard.GetState().IsKeyDown(Keys.W))
                    //{
                    //    player.Position += new Vector2(0, -5);
                    //}
                    //if(Keyboard.GetState().IsKeyDown(Keys.S))
                    //{
                    //    player.Position += new Vector2(0, 5);
                    //}
                    //if(Keyboard.GetState().IsKeyDown(Keys.A))
                    //{
                    //    player.Position += new Vector2(-5, 0);
                    //}
                    //if(Keyboard.GetState().IsKeyDown(Keys.D))
                    //{
                    //    player.Position += new Vector2(5, 0);
                    //}
                    player.Update((float)gameTime.ElapsedGameTime.TotalSeconds);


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

                   
                    Rectangle r = new Rectangle((int)(player._circle.Centre.X - player._circle.radius), (int)(player._circle.Centre.Y - player._circle.radius), (int)player._circle.radius * 2, (int)player._circle.radius * 2);

                    _spriteBatch.Draw(textures, r, new Rectangle(256, 0, 256, 256), Color.White);

                    
                    _spriteBatch.End();
                    base.Draw(gameTime);
                    break;
            }

            base.Draw(gameTime);
        }
    }
}
