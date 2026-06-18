using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace FUFinder
{
    public class FUFinderMenu : IClickableMenu
    {
        private readonly string leftText;
        private readonly string rightText;

        public FUFinderMenu(string leftText, string rightText)
            : base(
                x: (Game1.uiViewport.Width - 1000) / 2,
                y: (Game1.uiViewport.Height - 760) / 2,
                width: 1000,
                height: 760,
                showUpperRightCloseButton: true
            )
        {
            this.leftText = leftText;
            this.rightText = rightText;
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
                leftText,
                Game1.smallFont,
                new Vector2(xPositionOnScreen + 80, yPositionOnScreen + 140),
                Game1.textColor
            );

            Utility.drawTextWithShadow(
                b,
                rightText,
                Game1.smallFont,
                new Vector2(xPositionOnScreen + 560, yPositionOnScreen + 140),
                Game1.textColor
            );

            base.draw(b);

            drawMouse(b);
        }
    }
}