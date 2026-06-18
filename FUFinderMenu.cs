using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace FUFinder
{
    public class FUFinderMenu : IClickableMenu
    {
        private readonly string infoText;

        public FUFinderMenu(string infoText)
            : base(
                x: (Game1.uiViewport.Width - 900) / 2,
                y: (Game1.uiViewport.Height - 600) / 2,
                width: 900,
                height: 600,
                showUpperRightCloseButton: true
            )
        {
            this.infoText = infoText;
        }

        public override void draw(SpriteBatch b)
        {
            Game1.drawDialogueBox(xPositionOnScreen, yPositionOnScreen, width, height, false, true);

            Utility.drawTextWithShadow(
                b,
                "FU Finder",
                Game1.dialogueFont,
                new Vector2(xPositionOnScreen + 64, yPositionOnScreen + 48),
                Game1.textColor
            );

            Utility.drawTextWithShadow(
                b,
                infoText,
                Game1.smallFont,
                new Vector2(xPositionOnScreen + 80, yPositionOnScreen + 140),
                Game1.textColor
            );

            base.draw(b);

            drawMouse(b);
        }
    }
}