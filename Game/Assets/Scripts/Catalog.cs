using System;
using System.Globalization;

namespace NightShift
{
    public sealed class Spirit
    {
        public readonly string Name, District, Label, Color, Hint, Tip;
        public readonly int Move, Talent;
        public bool IsBoss => Move == 11;
        public Spirit(string[] parts)
        {
            District=parts[0]; Color=parts[1]; Name=parts[2]; Label=parts[6];
            Hint=parts[7];Tip=parts[8];
            Move=int.Parse(parts[4]); Talent=int.Parse(parts[5]);
        }
    }

    // IDs are also used for save slots and sprite positions. Keep this in the
    // same order as the toy catalog. A simulation test checks every name.
    public enum Charm
    {
        LuckyFish, SnowPea, HotSauce, StarCandy, CloverCoin,
        YarnBall, GlacierRing, Sunflower, DiscoBall, MoonPearl,
        JingleBell, PolarPlug, LavaLamp, CloudNine, LuckyBamboo,
        PuddingCup, SnowGlobe, FireComet, SodaPop, MatchaMug,
        BassDrum, MintBubble, Volcano, BoomBox, TempleGong,
        HoneyBee, SnowFinch, PocketDrake, RoboMouse, JadeTurtle,
        PawMitt, FrostFan, SizzleWand, NeonRibbon, PalmFrond,
        Jackbox, IceTray, ChiliOil, PopRocks, CatnipBag,
        YoYo, ArcticDisc, FireKite, PaperPlane, DuckFloat,
        Pinwheel, IceCastle, FestivalLamp, PlasmaTV, LuckyPot
    }

    public sealed class Toy
    {
        public readonly string Name, Family, Effect, Color, Action, Evolution, Trick;
        public readonly float Delay, Damage;
        public Toy(string[] parts)
        {
            Name=parts[0]; Family=parts[1]; Effect=parts[2]; Color=parts[3];
            Action=parts[4]; Evolution=parts[5];
            Delay=float.Parse(parts[6],CultureInfo.InvariantCulture);
            Damage=float.Parse(parts[7],CultureInfo.InvariantCulture);
            Trick=parts[8];
        }
    }

    public sealed class Outfit
    {
        public readonly string Name, Color, Perk;
        public readonly int Cost;
        public Outfit(string name, string color, string perk, int cost)
        {
            Name=name; Color=color; Perk=perk; Cost=cost;
        }
    }

    public sealed class Boost
    {
        public readonly string Name, Description, Art;
        public Boost(string name, string description, string art)
        {
            Name=name; Description=description; Art=art;
        }
    }

    public sealed class Catalog
    {
        public const int ToyCount=50, DistrictCount=10, SpiritCount=120, WardrobeCount=12;
        public readonly Toy[] Toys = new Toy[ToyCount];
        public readonly Spirit[] Spirits = new Spirit[SpiritCount];
        public static readonly string[] EffectHints = {
            "Pushes small spirits away", "Slows movement by 52%", "Keeps dealing damage after a hit",
            "Arcs to a nearby spirit", "Heals on hit with a short delay"
        };
        public static readonly string[] Coats = {"Orange","Smoke","Cream","Cocoa"};
        public static readonly Outfit[] Wardrobe = {
            new Outfit("Gizmo","ff9c48","Starts with an extra reroll",0),
            new Outfit("Gizmo","98b9dc","Starts with an extra reroll",0),
            new Outfit("Gizmo","ffe8b8","Starts with an extra reroll",0),
            new Outfit("Gizmo","bd7951","Starts with an extra reroll",0),
            new Outfit("Sprout","b5f678","Heals 1 HP every 6 seconds",15),
            new Outfit("Mochi","ffcade","Starts with 15 extra HP",30),
            new Outfit("Pepper","b5accf","Pounces recharge 25% faster",45),
            new Outfit("Miso","e6aa69","Finds 50% more tickets",65),
            new Outfit("Luna","ac9eff","Pulls in treats from farther away",90),
            new Outfit("Nova","ff9fc3","Toys fire 15% faster",120),
            new Outfit("Ember","ff765c","Burns enemies with every hit",155),
            new Outfit("Regal","ffda5a","Gets one more life per shift",200)
        };
        public static readonly Boost[] Boosts = {
            new Boost("Power Paws","+18% toy damage","perk0"),
            new Boost("Quick Whiskers","+12% toy speed","perk1"),
            new Boost("Big Heart","+12 max HP and heal 12","perk2"),
            new Boost("Zoomies","+12% speed and pounce power","perk3"),
            new Boost("Fish Magnet","+18 pickup range and +5% XP","perk4"),
            new Boost("Thick Fur","More defense and +4 HP","perk5"),
            new Boost("Nine Stars","More critical hits and damage","perk6"),
            new Boost("Milk Break","Heal 1 HP every 5 seconds","perk7"),
            new Boost("Long Reach","+12% reach and effect size","perk8"),
            new Boost("Spring Step","Quicker pounces and +5% speed","perk9"),
            new Boost("Night School","+18% XP and more tickets","perk10"),
            new Boost("Lucky Collar","More bells and rush power","perk11")
        };
        public Catalog(string toys, string spirits)
        {
            var lines = toys.Trim().Split('\n');
            if (lines.Length!=ToyCount) throw new FormatException("Expected 50 toys");
            for (int i=0;i<Toys.Length;i++) Toys[i]=new Toy(lines[i].Trim().Split('|'));
            lines=spirits.Trim().Split('\n');
            if (lines.Length!=SpiritCount) throw new FormatException("Expected 120 spirits");
            for (int i=0;i<Spirits.Length;i++) Spirits[i]=new Spirit(lines[i].Trim().Split('|'));
        }
    }

    [Serializable]
    public sealed class Profile
    {
        public int version=1, outfit, starter, district, bells, bestWave, bestLevel, bestTime, bestScore;
        public int runs, defeats, bosses, totalBells, dashCount, evolutions;
        public int unlocked=15, music=6, effects=8;
        public bool still, simple, quietNumbers;
        public int[] encountered = new int[Catalog.SpiritCount];
        public int[] toyRanks = new int[Catalog.ToyCount];
        public static int[] DefaultButtons() => new[]{0,1,2,9,4,5};
        public int[] buttons = DefaultButtons();
        public bool Owns(int i) => (unlocked & (1<<i))!=0;
        public bool Wear(int i)
        {
            if (i<0 || i>=Catalog.WardrobeCount) return false;
            if (!Owns(i))
            {
                int cost = Catalog.Wardrobe[i].Cost;
                if (bells<cost) return false;
                bells-=cost;
                unlocked|=1<<i;
            }
            outfit=i;
            return true;
        }
        public void Validate()
        {
            unlocked |= 15;
            if (outfit<0 || outfit>=Catalog.WardrobeCount || !Owns(outfit)) outfit=0;
            if (starter<0 || starter>=Catalog.ToyCount) starter=0;
            if (district<0 || district>=Catalog.DistrictCount) district=0;
            if (encountered==null || encountered.Length!=Catalog.SpiritCount) Array.Resize(ref encountered,Catalog.SpiritCount);
            if (toyRanks==null || toyRanks.Length!=Catalog.ToyCount) Array.Resize(ref toyRanks,Catalog.ToyCount);
            if(buttons==null || buttons.Length!=6)buttons=DefaultButtons();
            int assigned=0;
            foreach(int key in buttons)
            {
                if(key<0 || key>19 || (assigned & (1<<key))!=0){buttons=DefaultButtons();break;}
                assigned|=1<<key;
            }
            music=Math.Max(0,Math.Min(10,music));
            effects=Math.Max(0,Math.Min(10,effects));
        }
    }
}
