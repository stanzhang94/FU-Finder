using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Locations;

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
                ShowFUFinderMenu();
            }
        }

        private void ShowFUFinderMenu()
        {
            double dailyLuck = Game1.player.team.sharedDailyLuck.Value;

            int outdoorAnimals = Game1.getFarm().animals.Count();
            int indoorAnimals = 0;
            int pigCount = 0;
            int duckCount = 0;
            int rabbitCount = 0;
            int cowCount = 0;

foreach (var building in Game1.getFarm().buildings)
{
    var indoors = building.GetIndoors();

    if (indoors is AnimalHouse animalHouse)
    {
        indoorAnimals += animalHouse.animals.Count();

        foreach (var animal in animalHouse.animals.Values)
        {
           string animalType = animal.type.Value;

    if (animalType.Contains("Pig"))
        pigCount++;

    if (animalType.Contains("Duck"))
        duckCount++;

    if (animalType.Contains("Rabbit"))
        rabbitCount++;

    if (animalType.Contains("Cow"))
        cowCount++;
        }
    }
}

int totalAnimals = outdoorAnimals + indoorAnimals;

            string info =
                $"今日幸运值：{dailyLuck:0.000}\n" +
                $"今日运气评级：{GetLuckRating(dailyLuck)}\n" +
                $"额外幸运：{Game1.player.buffs.LuckLevel}\n" +
                $"明日天气：{GetTomorrowWeather()}\n\n" +

                $"体力：{Game1.player.Stamina:0} / {Game1.player.MaxStamina}\n" +
                $"生命：{Game1.player.health} / {Game1.player.maxHealth}\n\n" +
                $"移动速度：{Game1.player.addedSpeed}\n" +
                $"攻击加成：{Game1.player.buffs.Attack}\n" +
                $"防御：{Game1.player.buffs.Defense}\n" +
                $"磁铁范围：{Game1.player.buffs.MagneticRadius}\n" +

                $"动物总数：{totalAnimals}\n" +
                $"户外动物数：{outdoorAnimals}\n" +
                $"室内动物数：{indoorAnimals}\n" +
                $"猪数量：{pigCount}\n" +
                $"牛数量：{cowCount}\n" +
                $"鸭数量：{duckCount}\n" +
                $"兔数量：{rabbitCount}\n" +

                $"当前地图：{Game1.currentLocation.NameOrUniqueName}\n" +
                $"坐标：X {Game1.player.TilePoint.X} / Y {Game1.player.TilePoint.Y}";

                
            
            Game1.activeClickableMenu = new FUFinderMenu(info);
        }
        

        private string GetLuckRating(double luck)
        {
            if (luck >= 0.07)
                return "大吉";

            if (luck >= 0.02)
                return "好运";

            if (luck > -0.02)
                return "普通";

            if (luck > -0.07)
                return "倒霉";

            return "大凶";
        }

        private string GetTomorrowWeather()
        {
            return Game1.weatherForTomorrow switch
            {
                Game1.weather_sunny => "晴天",
                Game1.weather_rain => "下雨",
                Game1.weather_lightning => "雷雨",
                Game1.weather_snow => "下雪",
                Game1.weather_debris => "大风",
                Game1.weather_festival => "节日",
                Game1.weather_wedding => "婚礼",
                _ => "未知"
            };
        }
    }
}