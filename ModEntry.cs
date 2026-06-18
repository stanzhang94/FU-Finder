using System.Linq;
using System.Text;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Locations;
using StardewValley.GameData.Objects;
using StardewValley.GameData.Shops;

namespace FUFinder
{
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.Content.AssetRequested += OnAssetRequested;

            Monitor.Log("FU Finder loaded.", LogLevel.Info);
        }

        private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
        {
            if (e.NameWithoutLocale.IsEquivalentTo("Mods/Stan.FUFinder/FUFinderIcon"))
            {
                e.LoadFromModFile<Texture2D>("assets/fufinder.png", AssetLoadPriority.Exclusive);
            }

            if (e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
            {
                e.Edit(asset =>
                {
                    var data = asset.AsDictionary<string, ObjectData>().Data;

                    data["Stan.FUFinder"] = new ObjectData
                    {
                        Name = "FU Finder",
                        DisplayName = "FU Finder",
                        Description = "Reveals information the game chooses not to show. Unlike Finder.",
                        Type = "Basic",
                        Category = StardewValley.Object.junkCategory,
                        Price = 1000,
                        Edibility = -300,
                        Texture = "Mods/Stan.FUFinder/FUFinderIcon",
                        SpriteIndex = 0
                    };
                });
            }

            if (e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
            {
                e.Edit(asset =>
                {
                    var data = asset.AsDictionary<string, ShopData>().Data;

                    if (!data.TryGetValue("SeedShop", out var shop))
                        return;

                    shop.Items.Add(new ShopItemData
                    {
                        Id = "Stan.FUFinder",
                        ItemId = "Stan.FUFinder",
                        Price = 1000
                    });
                });
            }
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.K)
            {
                ShowFUFinderMenu();
                return;
            }

            if (e.Button == SButton.MouseRight)
            {
                Item? currentItem = Game1.player.CurrentItem;

                if (currentItem != null && currentItem.QualifiedItemId == "(O)Stan.FUFinder")
                {
                    ShowFUFinderMenu();
                }
            }
        }

        private void ShowFUFinderMenu()
        {
            double dailyLuck = Game1.player.team.sharedDailyLuck.Value;

            int outdoorAnimals = Game1.getFarm().animals.Count();
            int indoorAnimals = 0;

            int pigCount = 0;
            int cowCount = 0;
            int goatCount = 0;
            int sheepCount = 0;
            int chickenCount = 0;
            int duckCount = 0;
            int rabbitCount = 0;
            int dinosaurCount = 0;
            int ostrichCount = 0;

            foreach (var building in Game1.getFarm().buildings)
            {
                var indoors = building.GetIndoors();

                if (indoors is AnimalHouse animalHouse)
                {
                    indoorAnimals += animalHouse.animals.Count();

                    foreach (var animal in animalHouse.animals.Values)
                    {
                        CountAnimalType(animal.type.Value, ref pigCount, ref cowCount, ref goatCount, ref sheepCount, ref chickenCount, ref duckCount, ref rabbitCount, ref dinosaurCount, ref ostrichCount);
                    }
                }
            }

            foreach (var animal in Game1.getFarm().animals.Values)
            {
                CountAnimalType(animal.type.Value, ref pigCount, ref cowCount, ref goatCount, ref sheepCount, ref chickenCount, ref duckCount, ref rabbitCount, ref dinosaurCount, ref ostrichCount);
            }

            int totalAnimals = outdoorAnimals + indoorAnimals;

            StringBuilder animalInfo = new();
            AddAnimalLine(animalInfo, T("Pig", "猪"), pigCount);
            AddAnimalLine(animalInfo, T("Cow", "牛"), cowCount);
            AddAnimalLine(animalInfo, T("Goat", "山羊"), goatCount);
            AddAnimalLine(animalInfo, T("Sheep", "绵羊"), sheepCount);
            AddAnimalLine(animalInfo, T("Chicken", "鸡"), chickenCount);
            AddAnimalLine(animalInfo, T("Duck", "鸭"), duckCount);
            AddAnimalLine(animalInfo, T("Rabbit", "兔"), rabbitCount);
            AddAnimalLine(animalInfo, T("Dinosaur", "恐龙"), dinosaurCount);
            AddAnimalLine(animalInfo, T("Ostrich", "鸵鸟"), ostrichCount);

            string leftInfo =
                $"{T("Daily Luck", "今日幸运值")}：{dailyLuck:0.000}\n" +
                $"{T("Luck Rating", "今日运气评级")}：{GetLuckRating(dailyLuck)}\n" +
                $"{T("Extra Luck", "额外幸运")}：{Game1.player.buffs.LuckLevel}\n" +
                $"{T("Tomorrow Weather", "明日天气")}：{GetTomorrowWeather()}\n\n" +

                $"{T("Stamina", "体力")}：{Game1.player.Stamina:0} / {Game1.player.MaxStamina}\n" +
                $"{T("Health", "生命")}：{Game1.player.health} / {Game1.player.maxHealth}\n\n" +

                $"{T("Movement Speed", "移动速度")}：{Game1.player.addedSpeed}\n" +
                $"{T("Attack Bonus", "攻击加成")}：{Game1.player.buffs.Attack}\n" +
                $"{T("Defense", "防御")}：{Game1.player.buffs.Defense}\n" +
                $"{T("Magnet Radius", "磁铁范围")}：{Game1.player.buffs.MagneticRadius}\n\n" +

                $"{T("Current Map", "当前地图")}：{GetLocationName(Game1.currentLocation.NameOrUniqueName)}\n" +
                $"{T("Coordinates", "坐标")}：X {Game1.player.TilePoint.X} / Y {Game1.player.TilePoint.Y}";

            string rightInfo =
                $"{T("Total Animals", "动物总数")}：{totalAnimals}\n" +
                $"{T("Outdoor Animals", "户外动物数")}：{outdoorAnimals}\n" +
                $"{T("Indoor Animals", "室内动物数")}：{indoorAnimals}\n\n" +
                animalInfo;

            Game1.activeClickableMenu = new FUFinderMenu(leftInfo, rightInfo);
        }

        private void CountAnimalType(
            string animalType,
            ref int pigCount,
            ref int cowCount,
            ref int goatCount,
            ref int sheepCount,
            ref int chickenCount,
            ref int duckCount,
            ref int rabbitCount,
            ref int dinosaurCount,
            ref int ostrichCount
        )
        {
            if (animalType.Contains("Pig"))
                pigCount++;
            else if (animalType.Contains("Cow"))
                cowCount++;
            else if (animalType.Contains("Goat"))
                goatCount++;
            else if (animalType.Contains("Sheep"))
                sheepCount++;
            else if (animalType.Contains("Chicken"))
                chickenCount++;
            else if (animalType.Contains("Duck"))
                duckCount++;
            else if (animalType.Contains("Rabbit"))
                rabbitCount++;
            else if (animalType.Contains("Dinosaur"))
                dinosaurCount++;
            else if (animalType.Contains("Ostrich"))
                ostrichCount++;
        }

        private void AddAnimalLine(StringBuilder builder, string animalName, int count)
        {
            if (count > 0)
                builder.AppendLine($"{animalName}：{count}");
        }

        private string GetLuckRating(double luck)
        {
            if (IsEnglish())
            {
                if (luck >= 0.07)
                    return "Excellent";

                if (luck >= 0.02)
                    return "Good";

                if (luck > -0.02)
                    return "Neutral";

                if (luck > -0.07)
                    return "Bad";

                return "Terrible";
            }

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
                Game1.weather_sunny => T("Sunny", "晴天"),
                Game1.weather_rain => T("Rain", "下雨"),
                Game1.weather_lightning => T("Storm", "雷雨"),
                Game1.weather_snow => T("Snow", "下雪"),
                Game1.weather_debris => T("Windy", "大风"),
                Game1.weather_festival => T("Festival", "节日"),
                Game1.weather_wedding => T("Wedding", "婚礼"),
                _ => T("Unknown", "未知")
            };
        }

        private string GetLocationName(string locationName)
        {
            if (IsEnglish())
                return locationName;

            return locationName switch
            {
                "FarmHouse" => "农舍",
                "Farm" => "农场",
                "Town" => "鹈鹕镇",
                "Mountain" => "山区",
                "Forest" => "森林",
                "BusStop" => "巴士站",
                "Mine" => "矿井",
                "Beach" => "海滩",
                "Desert" => "沙漠",
                "IslandWest" => "姜岛西部",
                "IslandEast" => "姜岛东部",
                "IslandNorth" => "姜岛北部",
                "IslandSouth" => "姜岛南部",
                "Greenhouse" => "温室",
                "Barn" => "畜棚",
                "Coop" => "鸡舍",
                "Shed" => "小屋",
                _ => locationName
            };
        }

        private string T(string en, string zh)
        {
            return IsEnglish() ? en : zh;
        }

        private bool IsEnglish()
{
    return LocalizedContentManager.CurrentLanguageCode == LocalizedContentManager.LanguageCode.en;
}
    }
}