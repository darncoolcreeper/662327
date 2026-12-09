using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGGameLibrary.Scenes
{
    public class PauseScene : Scene
    {

        private SpriteFont _titleTextFont;
        public PauseScene(Game game) : base(game)
        {
            _titleTextFont = game.Content.Load<SpriteFont>("TitleText");
        }

        public override void Update(GameTime gameTime)
        {

        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {


            Game.GraphicsDevice.Clear(Color.Purple);
            spriteBatch.Begin();
            string creditsText = "PAUSED";
            spriteBatch.DrawString(_titleTextFont, creditsText, new Vector2(Game.GraphicsDevice.Viewport.Width / 2 - _titleTextFont.MeasureString(creditsText).X / 2, 10), Color.Black);
            spriteBatch.DrawString(_titleTextFont, "Press R to resume", new Vector2(Game.GraphicsDevice.Viewport.Width / 2 - _titleTextFont.MeasureString("Press R to resume").X / 2, Game.GraphicsDevice.Viewport.Height - 50), Color.Black);

            spriteBatch.End();


        }
    }
}
