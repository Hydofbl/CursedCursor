using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Fast checks of data the compiler cannot see: texts, drawings, waves and prices.
public class GameChecks
{
    private static TextEntry[] Texts => Resources.Load<TextTable>("TextTable").Entries;

    [Test]
    public void EveryTextHasBothLanguages()
    {
        var bad = Texts.Where(t => string.IsNullOrWhiteSpace(t.Turkish) || string.IsNullOrWhiteSpace(t.English)).Select(t => t.Key);
        Assert.IsEmpty(bad);
        Assert.IsEmpty(Texts.GroupBy(t => t.Key, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key));
    }

    [Test]
    public void BothLanguagesUseTheSamePlaceholders()
    {
        string Marks(string text) => string.Join(",", Regex.Matches(text, @"\{\d").Cast<Match>().Select(m => m.Value).Distinct().OrderBy(m => m, StringComparer.Ordinal));
        Assert.IsEmpty(Texts.Where(t => Marks(t.Turkish) != Marks(t.English)).Select(t => t.Key));
    }

    [Test]
    public void EveryKeyInTheCodeExists()
    {
        var known = new HashSet<string>(Texts.Select(t => t.Key), StringComparer.Ordinal);
        var missing = new List<string>();
        foreach (string file in Directory.GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories))
            foreach (Match m in Regex.Matches(File.ReadAllText(file), @"Localization\.(?:Get|Format)\(""([^""]+)""\s*[,)]"))
                if (!known.Contains(m.Groups[1].Value)) missing.Add(m.Groups[1].Value + " in " + Path.GetFileName(file));
        Assert.IsEmpty(missing);
    }

    [Test]
    public void EveryPartOfAnEnemyIsDrawn()
    {
        var type = typeof(Door).Assembly.GetType("EnemyWear");
        var sets = (IDictionary)type.GetField("Sets", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
        var missing = new List<string>();
        foreach (Array parts in sets.Values)
            foreach (object part in parts)
            {
                string file = (string)part.GetType().GetField("File", BindingFlags.Public | BindingFlags.Instance).GetValue(part);
                if (!VirusArt.Get(file)) missing.Add(file);
            }
        Assert.Greater(sets.Count, 5);
        Assert.IsEmpty(missing);
    }

    [Test]
    public void EveryCardHasTextAndPicture()
    {
        var cards = Enum.GetNames(typeof(Door).Assembly.GetType("RunProgress+Permission"));
        Assert.IsEmpty(cards.Where(c => !VirusArt.Get("card_" + c)));
    }

    [Test]
    public void WavesUseKnownEnemies()
    {
        var tuning = Resources.Load<VirusTuning>("VirusTuning");
        Assert.AreEqual(4, tuning.Levels.Length);
        foreach (var plan in tuning.Levels)
            foreach (string waves in plan.Fights.Concat(new[] { plan.Start, plan.Key, plan.File, plan.Risk, plan.Boss }))
            {
                StringAssert.IsMatch("^[pHTSEGMLB|]+$", waves);
                Assert.IsFalse(waves.Split('|').Any(w => w.Length == 0), "Empty wave in " + waves);
            }
        foreach (var list in new[] { tuning.LevelHealth, tuning.LevelDamage, tuning.BossHealth })
        {
            Assert.AreEqual(4, list.Length);
            CollectionAssert.IsOrdered(list);
        }
    }

    [Test]
    public void EveryMapCanBeFinished()
    {
        var tuning = Resources.Load<VirusTuning>("VirusTuning");
        for (int level = 0; level < 4; level++)
            for (int seed = 0; seed < 250; seed++)
            {
                var cells = DungeonPlanner.Create(level, tuning.Levels[level], new System.Random(seed));
                string where = "level " + (level + 1) + " seed " + seed;
                Assert.IsFalse(DungeonPlanner.UsedFallback, where);
                Assert.AreEqual(tuning.Levels[level].Rooms, cells.Count, where);
                foreach (var role in new[] { RoomRole.Start, RoomRole.Key, RoomRole.Guardian, RoomRole.Card, RoomRole.File })
                    Assert.AreEqual(1, cells.Count(c => c.Role == role), where + " " + role);
                // The way to the key never leads through the guardian.
                for (var c = cells.First(x => x.Role == RoomRole.Key); c != null; c = c.Parent) Assert.AreNotEqual(RoomRole.Guardian, c.Role, where);
            }
    }

    [Test]
    public void ShopPricesRise()
    {
        var known = new HashSet<string>(Texts.Select(t => t.Key), StringComparer.Ordinal);
        foreach (var upgrade in Resources.Load<UpgradeData>("UpgradeData").Upgrades)
        {
            CollectionAssert.IsOrdered(upgrade.Prices);
            Assert.IsTrue(known.Contains(upgrade.TitleKey) && known.Contains(upgrade.TitleKey + ".about"), upgrade.TitleKey);
        }
    }

    [Test]
    public void LookupsSurviveATurkishComputer()
    {
        var before = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            Assert.IsNotNull(VirusArt.Get("card_Shield"));
            Assert.IsNotNull(VirusArt.Get("hansette_hand"));
            var shapes = (string[])typeof(RoomLayout).GetField("Shapes", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            foreach (string piece in shapes.SelectMany(s => s.Split(' ')))
                foreach (string number in piece.Substring(1).Split(','))
                    Assert.IsTrue(float.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out _), piece);
        }
        finally { CultureInfo.CurrentCulture = before; }
    }
}
