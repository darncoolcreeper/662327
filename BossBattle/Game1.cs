using MGGameLibrary;
using MGGameLibrary.Scenes;
using MGGameLibrary.Shapes;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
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

        public List<PathNode> pathNodes;

        public SparseGraph<PathNode, PathEdge> PathGraph;

        public List<Bullet> Bullets = new();
        public Rectangle playerRect;
        public static int score = 0;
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

            playerRect =
            new Rectangle(
            (int)(player._circle.Centre.X - player._circle.radius),
            (int)(player._circle.Centre.Y - player._circle.radius),
            (int)player._circle.radius * 2,
            (int)player._circle.radius * 2);

            obstacles = new List<Rectangle>
            {
                new Rectangle(200, 150, 100, 20),
                new Rectangle(400, 300, 150, 30),
                new Rectangle(600, 100, 80, 40)
            };

            pathNodes = new List<PathNode>
            {
                
                ////top left corners
                //new PathNode(new Vector2(200, 150)),
                //new PathNode(new Vector2(400, 300)),
                //new PathNode(new Vector2(600, 100)), 

                ////top right corners
                //new PathNode(new Vector2(300, 150)),
                //new PathNode(new Vector2(550, 300)),
                //new PathNode(new Vector2(680, 100)),

                ////bottom left corners
                //new PathNode(new Vector2(200, 170)),
                //new PathNode(new Vector2(400, 330)),
                //new PathNode(new Vector2(600, 140)),

                ////bottom right corners
                //new PathNode(new Vector2(300, 170)),
                //new PathNode(new Vector2(550, 330)),
                //new PathNode(new Vector2(680, 140)),

                //20 pixels away from the obstacles

                //top left corners
                new PathNode(new Vector2(180, 120)),
                new PathNode(new Vector2(380, 270)),
                new PathNode(new Vector2(580, 70)),

                //top right corners
                new PathNode(new Vector2(320, 120)),
                new PathNode(new Vector2(570, 270)),
                new PathNode(new Vector2(700, 70)),

                //bottom left corners
                new PathNode(new Vector2(180, 200)),
                new PathNode(new Vector2(380, 360)),
                new PathNode(new Vector2(580, 170)),

                //bottom right corners
                new PathNode(new Vector2(320, 200)),
                new PathNode(new Vector2(570, 360)),
                new PathNode(new Vector2(700, 170))
            };

            PathGraph = new SparseGraph<PathNode, PathEdge>();

            //obstacle 1

            ConnectNodes(0, 3);
            ConnectNodes(3, 9);
            ConnectNodes(9, 6);
            ConnectNodes(6, 0);

            //connections between obstacle 1 and obstacle 2

            ConnectNodes(3, 4);
            ConnectNodes(9, 7);
            ConnectNodes(9, 1);
            ConnectNodes(3, 1);

            //Obstacle 2

            ConnectNodes(1, 4);
            ConnectNodes(4, 10);
            ConnectNodes(10, 7);
            ConnectNodes(7, 1);

            //obstacle 3

            ConnectNodes(2, 5);
            ConnectNodes(5, 11);
            ConnectNodes(11, 8);
            ConnectNodes(8, 2);

            ConnectNodes(4, 8);
            ConnectNodes(3, 2);
            




            //PathGraph.AddEdge(pathNodes[0], new PathEdge(Vector2.Distance(pathNodes[0].Position, pathNodes[3].Position)), pathNodes[3]);
            //PathGraph.AddEdge(pathNodes[3], new PathEdge(Vector2.Distance(pathNodes[0].Position, pathNodes[3].Position)), pathNodes[0]);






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
                    if(health <= 0)
                    {
                        _sceneManager.ChangeScene(new GameOverScreen(this, score));


                        //reset player and enemy positions
                        player = new Player(new Vector2(100, 100));
                        enemy = new Enemy(new Vector2(300, 300), player, this);

                        health = 100;
                        score = 0;
                    }
                    

                    player.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
                    enemy.Update(player, (float)gameTime.ElapsedGameTime.TotalSeconds);

                    playerRect.X = (int)(player._circle.Centre.X - player._circle.radius);
                    playerRect.Y = (int)(player._circle.Centre.Y - player._circle.radius);

                    foreach (Bullet bullet in Bullets)
                    {
                        bullet.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
                    }
                    for (int i = Bullets.Count - 1; i >= 0; i--)
                    {
                        bool removeBullet = false;

                        foreach (Rectangle obstacle in obstacles)
                        {
                            if (obstacle.Contains(Bullets[i].Position))
                            {
                                removeBullet = true;
                                break;
                            }
                        }

                        if (playerRect.Contains(Bullets[i].Position))
                        {
                            removeBullet = true;
                            health -= 10;
                        }

                        if (removeBullet)
                        {
                            Bullets.RemoveAt(i);
                        }
                    }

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
                case PauseScene pauseScene:
                    pauseScene.Draw(gameTime, _spriteBatch);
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


                    //show edges of the path graph if the player presses 9

                    if (Keyboard.GetState().IsKeyDown(Keys.D9))
                    {
                        DrawLine(enemy._circle.Centre, player._circle.Centre, Color.Red, 3f);
                        foreach (PathNode node in pathNodes)
                        {
                            _spriteBatch.Draw(_whitePixelTexture, new Rectangle((int)node.Position.X - 3, (int)node.Position.Y - 3, 6, 6), Color.Yellow);
                            foreach ((PathEdge edge, PathNode neighbour) in PathGraph.GetEdges(node))
                            {
                                DrawLine(node.Position, neighbour.Position, Color.Yellow);
                            }
                        }
                    }
                    foreach (Bullet bullet in Bullets)
                    {
                        _spriteBatch.Draw(_whitePixelTexture, new Rectangle((int)bullet.Position.X - 3, (int)bullet.Position.Y - 3, 6, 6), Color.Yellow);
                    }
                    //_spriteBatch.Draw(_whitePixelTexture, playerRect, Color.Blue);

                    _spriteBatch.End();
                    base.Draw(gameTime);
                    break;
            }

            base.Draw(gameTime);
        }
        private void ConnectNodes(int a, int b)
        {
            float cost = Vector2.Distance(pathNodes[a].Position, pathNodes[b].Position);

            PathGraph.AddEdge(pathNodes[a], new PathEdge(cost), pathNodes[b]);

            PathGraph.AddEdge(pathNodes[b], new PathEdge(cost), pathNodes[a]);
        }

        public void DrawLine(Vector2 start, Vector2 end, Color colour, float thickness = 2f)
        {
            Vector2 edge = end - start;

            float angle = (float)Math.Atan2(edge.Y, edge.X);

            float length = edge.Length();

            _spriteBatch.Draw(
                _whitePixelTexture,
                start,
                null,
                colour,
                angle,
                Vector2.Zero,
                new Vector2(length, thickness),
                SpriteEffects.None,
                0f);
        }
    }
}
