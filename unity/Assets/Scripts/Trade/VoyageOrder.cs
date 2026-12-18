using System.Collections.Generic;

namespace PhoenicianJourney.Trade
{
    // Sprint 4 cargo contract: five goods, six physical pieces, five deliveries, one origin.
    // These IDs are independent of the Sprint 2 demo (ProductId, DestinationId, HoldPositionId),
    // which the 3D harbor still uses. The requests, slots, route and quantities beyond the decoded
    // letter are fictional teaching choices; see CARGO_RESEARCH.md.

    public enum VoyageGood
    {
        Cloth,
        Cedar,
        Wine,
        Oil,
        Beads,
    }

    /// <summary>The value is the port's position along the game's trade corridor, used for route cost.</summary>
    public enum VoyagePort
    {
        Byblos = 0,
        Kition = 1,
        Egypt = 2,
        Carthage = 3,
        Caere = 4,
        Gadir = 5,
    }

    /// <summary>The six things the player carries aboard. Both rolls of cloth are separate pieces.</summary>
    public enum CargoPiece
    {
        ClothA,
        ClothB,
        Cedar,
        Wine,
        Oil,
        Beads,
    }

    /// <summary>Places on the deck of designer page 58 where a piece can be stowed.</summary>
    public enum CargoSlot
    {
        SternLockerFore,
        SternLockerAft,
        Hatch,
        ForwardRack,
        BracedRack,
        ProtectedChest,
    }

    public sealed class VoyageGoodInfo
    {
        public VoyageGoodInfo(
            VoyageGood good,
            string name,
            string loadName,
            string stowClue,
            string wrongSlotHint,
            VoyagePort destination,
            string merchantRequest,
            string receipt,
            CargoSlot[] slots,
            CargoPiece[] pieces,
            int[] letterLines,
            bool fromWorkshop)
        {
            Good = good;
            Name = name;
            LoadName = loadName;
            StowClue = stowClue;
            WrongSlotHint = wrongSlotHint;
            Destination = destination;
            MerchantRequest = merchantRequest;
            Receipt = receipt;
            Slots = slots;
            Pieces = pieces;
            LetterLines = letterLines;
            FromWorkshop = fromWorkshop;
        }

        public VoyageGood Good { get; }

        /// <summary>Short name for icons and the manifest, such as "Purple cloth".</summary>
        public string Name { get; }

        /// <summary>What the player sees on the quay, such as "a roll of purple cloth".</summary>
        public string LoadName { get; }

        /// <summary>Where it belongs, shown when the player selects the piece.</summary>
        public string StowClue { get; }

        /// <summary>Shown after a drop on the wrong place. Points back to the letter or the crew's advice.</summary>
        public string WrongSlotHint { get; }

        public VoyagePort Destination { get; }

        /// <summary>What the merchant at the destination asks for. Fictional dialogue, not a historical claim.</summary>
        public string MerchantRequest { get; }

        public string Receipt { get; }

        public IReadOnlyList<CargoSlot> Slots { get; }

        public IReadOnlyList<CargoPiece> Pieces { get; }

        /// <summary>The decoded letter lines (1-based) that describe this good, if any.</summary>
        public IReadOnlyList<int> LetterLines { get; }

        /// <summary>True for the goods the student makes in the workshops.</summary>
        public bool FromWorkshop { get; }
    }

    public sealed class VoyagePortInfo
    {
        public VoyagePortInfo(VoyagePort port, string name, string region)
        {
            Port = port;
            Name = name;
            Region = region;
        }

        public VoyagePort Port { get; }
        public string Name { get; }
        public string Region { get; }
    }

    public static class VoyageOrder
    {
        public const int PieceCount = 6;
        public const int GoodCount = 5;
        public const int StopCount = 5;

        /// <summary>The designer's preferred order, Byblos → Kition → Egypt → Carthage → Caere → Gadir. Cost 5.</summary>
        public static readonly IReadOnlyList<VoyagePort> PreferredRoute = new[]
        {
            VoyagePort.Kition, VoyagePort.Egypt, VoyagePort.Carthage, VoyagePort.Caere, VoyagePort.Gadir,
        };

        public static readonly IReadOnlyList<VoyageGood> Goods = new[]
        {
            VoyageGood.Cloth, VoyageGood.Cedar, VoyageGood.Wine, VoyageGood.Oil, VoyageGood.Beads,
        };

        public static readonly IReadOnlyList<CargoPiece> Pieces = new[]
        {
            CargoPiece.ClothA, CargoPiece.ClothB, CargoPiece.Cedar, CargoPiece.Wine, CargoPiece.Oil, CargoPiece.Beads,
        };

        public static readonly IReadOnlyList<VoyagePort> Destinations = new[]
        {
            VoyagePort.Kition, VoyagePort.Egypt, VoyagePort.Carthage, VoyagePort.Caere, VoyagePort.Gadir,
        };

        private static readonly Dictionary<VoyageGood, VoyageGoodInfo> GoodTable = new Dictionary<VoyageGood, VoyageGoodInfo>
        {
            [VoyageGood.Cloth] = new VoyageGoodInfo(
                VoyageGood.Cloth,
                "Purple cloth",
                "a roll of purple cloth",
                "The letter says: keep the cloth in the dry locker at the stern.",
                "Spray reaches the bow. Where does the letter say to keep the cloth dry?",
                VoyagePort.Kition,
                "My customers want the rich purple your dyers make.",
                "Kition received both rolls of purple cloth.",
                new[] { CargoSlot.SternLockerFore, CargoSlot.SternLockerAft },
                new[] { CargoPiece.ClothA, CargoPiece.ClothB },
                new[] { 3, 4 },
                fromWorkshop: true),
            [VoyageGood.Cedar] = new VoyageGoodInfo(
                VoyageGood.Cedar,
                "Cedar boards",
                "the tied bundle of cedar boards",
                "The letter says: lash it low in the middle of the hold.",
                "A heavy bundle up there would make the ship roll. Where does the letter say to lash the cedar?",
                VoyagePort.Egypt,
                "Our shipbuilders need long, strong boards.",
                "Egypt received the bundle of cedar boards.",
                new[] { CargoSlot.Hatch },
                new[] { CargoPiece.Cedar },
                new[] { 5, 6 },
                fromWorkshop: true),
            [VoyageGood.Wine] = new VoyageGoodInfo(
                VoyageGood.Wine,
                "Wine",
                "the pair of wine jars",
                "The crew says: wine jars ride in the padded rack, forward of the mast.",
                "Jars need padding so they don't knock together. Look for the padded rack forward of the mast.",
                VoyagePort.Carthage,
                "We have cups for the feast. Bring what the vintners pressed from grapes.",
                "Carthage received the wine.",
                new[] { CargoSlot.ForwardRack },
                new[] { CargoPiece.Wine },
                new int[0],
                fromWorkshop: false),
            [VoyageGood.Oil] = new VoyageGoodInfo(
                VoyageGood.Oil,
                "Olive oil",
                "the crate of oil jars",
                "The crew says: oil goes in its own braced rack, toward the bow.",
                "Oil spoils cloth and makes a deck slippery. The crew wants it braced on its own, toward the bow.",
                VoyagePort.Caere,
                "The lamps are running low. Send us the pressings of the olive harvest.",
                "Caere received the crate of olive oil.",
                new[] { CargoSlot.BracedRack },
                new[] { CargoPiece.Oil },
                new int[0],
                fromWorkshop: false),
            [VoyageGood.Beads] = new VoyageGoodInfo(
                VoyageGood.Beads,
                "Glass beads",
                "the small box of glass beads",
                "The crew says: the beads go in the protected chest, away from the heavy jars.",
                "Glass breaks if a jar rolls into it. Find the protected chest, well away from the jars.",
                VoyagePort.Gadir,
                "Our jewellers want tiny coloured pieces they can thread onto necklaces.",
                "Gadir received the box of glass beads.",
                new[] { CargoSlot.ProtectedChest },
                new[] { CargoPiece.Beads },
                new int[0],
                fromWorkshop: false),
        };

        private static readonly Dictionary<VoyagePort, VoyagePortInfo> PortTable = new Dictionary<VoyagePort, VoyagePortInfo>
        {
            [VoyagePort.Byblos] = new VoyagePortInfo(VoyagePort.Byblos, "Byblos", "Phoenicia"),
            [VoyagePort.Kition] = new VoyagePortInfo(VoyagePort.Kition, "Kition", "Cyprus"),
            [VoyagePort.Egypt] = new VoyagePortInfo(VoyagePort.Egypt, "Egypt", "Nile Delta"),
            [VoyagePort.Carthage] = new VoyagePortInfo(VoyagePort.Carthage, "Carthage", "North Africa"),
            [VoyagePort.Caere] = new VoyagePortInfo(VoyagePort.Caere, "Caere", "Etruria"),
            [VoyagePort.Gadir] = new VoyagePortInfo(VoyagePort.Gadir, "Gadir", "Iberia"),
        };

        public static VoyageGoodInfo Good(VoyageGood good) => GoodTable[good];

        public static VoyagePortInfo Port(VoyagePort port) => PortTable[port];

        public static VoyageGood GoodOf(CargoPiece piece) => piece switch
        {
            CargoPiece.ClothA => VoyageGood.Cloth,
            CargoPiece.ClothB => VoyageGood.Cloth,
            CargoPiece.Cedar => VoyageGood.Cedar,
            CargoPiece.Wine => VoyageGood.Wine,
            CargoPiece.Oil => VoyageGood.Oil,
            _ => VoyageGood.Beads,
        };

        /// <summary>The good whose merchant waits at this port. Byblos has none.</summary>
        public static VoyageGood? GoodFor(VoyagePort port)
        {
            foreach (var good in Goods)
            {
                if (GoodTable[good].Destination == port)
                {
                    return good;
                }
            }

            return null;
        }

        public static bool IsDefined(CargoPiece piece) => piece >= CargoPiece.ClothA && piece <= CargoPiece.Beads;
        public static bool IsDefined(CargoSlot slot) => slot >= CargoSlot.SternLockerFore && slot <= CargoSlot.ProtectedChest;
        public static bool IsDefined(VoyageGood good) => good >= VoyageGood.Cloth && good <= VoyageGood.Beads;
        public static bool IsDefined(VoyagePort port) => port >= VoyagePort.Byblos && port <= VoyagePort.Gadir;

        /// <summary>
        /// Outbound sailing along the game's corridor: the sum of corridor-index steps from Byblos
        /// through every stop. The preferred route costs 5. The return home is not counted. This is a
        /// teaching rule about backtracking, not a distance in nautical miles.
        /// </summary>
        public static int RouteCost(IEnumerable<VoyagePort> stops)
        {
            int cost = 0;
            int previous = (int)VoyagePort.Byblos;
            foreach (var stop in stops)
            {
                int index = (int)stop;
                cost += index > previous ? index - previous : previous - index;
                previous = index;
            }

            return cost;
        }

        public static int BestRouteCost => RouteCost(PreferredRoute);
    }
}
