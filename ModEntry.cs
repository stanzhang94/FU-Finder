using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace FUFinder
{
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            helper.Events.Input.ButtonPressed += OnButtonPressed;

            Monitor.Log("FU Finder loaded.", LogLevel.Info);
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.K)
            {
                Game1.addHUDMessage(new HUDMessage("FU Finder Online", HUDMessage.newQuest_type));
            }
        }
    }
}