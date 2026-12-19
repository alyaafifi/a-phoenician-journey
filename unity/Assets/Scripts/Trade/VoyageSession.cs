using System;
using System.Collections.Generic;
using System.Linq;

namespace PhoenicianJourney.Trade
{
    public enum VoyagePhase
    {
        /// <summary>The ship can be previewed, but a workshop product is not ready yet.</summary>
        Locked,
        Stow,
        Secure,
        Match,
        Route,
        Sailing,
        Delivered,
        Returning,
    }

    public enum VoyageFailure
    {
        None,
        WrongPhase,
        Unknown,
        AlreadyPlaced,
        SlotTaken,
        WrongSlot,
        NotPlaced,
        NothingToUndo,
        AlreadySecured,
        WrongRing,
        PortTaken,
        NotADestination,
        Incomplete,
        Mismatch,
        RepeatedStop,
        RouteIncomplete,
        NothingLeft,
    }

    /// <summary>One end of a lashing: each cargo group has a near and a far ring.</summary>
    public readonly struct LashingRing : IEquatable<LashingRing>
    {
        public LashingRing(VoyageGood group, bool far)
        {
            Group = group;
            Far = far;
        }

        public VoyageGood Group { get; }
        public bool Far { get; }

        public bool Equals(LashingRing other) => Group == other.Group && Far == other.Far;
        public override bool Equals(object obj) => obj is LashingRing other && Equals(other);
        public override int GetHashCode() => ((int)Group * 2) + (Far ? 1 : 0);
        public override string ToString() => $"{Group}-{(Far ? "far" : "near")}";
    }

    /// <summary>The finished voyage, handed to the ending when the ship heads home.</summary>
    public sealed class VoyageResult
    {
        public VoyageResult(IReadOnlyList<VoyagePort> stops, IReadOnlyList<string> receipts, int stars,
            bool stowStar, bool manifestStar, bool routeStar, int routeCost)
        {
            Stops = stops;
            Receipts = receipts;
            Stars = stars;
            StowStar = stowStar;
            ManifestStar = manifestStar;
            RouteStar = routeStar;
            RouteCost = routeCost;
        }

        public IReadOnlyList<VoyagePort> Stops { get; }
        public IReadOnlyList<string> Receipts { get; }
        public int Stars { get; }
        public bool StowStar { get; }
        public bool ManifestStar { get; }
        public bool RouteStar { get; }
        public int RouteCost { get; }
        public int ExtraSailing => RouteCost - VoyageOrder.BestRouteCost;

        /// <summary>The ship sails home from the last stop.</summary>
        public VoyagePort ReturnOrigin => Stops[Stops.Count - 1];
    }

    /// <summary>
    /// The rules for loading the ship and planning the voyage. Independent of UI Toolkit and frame
    /// timing, so every rule is covered by edit-mode tests. One session per HarborStory lifetime:
    /// progress survives closing and reopening the voyage screen, and a new story start creates a
    /// new session. A failed action leaves the state unchanged, except that a complete manifest
    /// check is recorded even when it finds mistakes.
    /// </summary>
    public sealed class VoyageSession
    {
        private readonly Dictionary<CargoPiece, CargoSlot> placements = new Dictionary<CargoPiece, CargoSlot>();
        private readonly List<CargoPiece> placementOrder = new List<CargoPiece>();
        private readonly HashSet<VoyageGood> secured = new HashSet<VoyageGood>();
        private readonly Dictionary<VoyageGood, VoyagePort> assignments = new Dictionary<VoyageGood, VoyagePort>();
        private readonly List<VoyagePort> route = new List<VoyagePort>();
        private readonly List<VoyagePort> itinerary = new List<VoyagePort>();
        private readonly List<string> receipts = new List<string>();
        private bool manifestVerified;
        private bool returned;

        /// <summary>Raised once, when the player heads home after the last delivery. The ending connects here.</summary>
        public event Action<VoyageResult> ReturnStarted;

        public VoyagePhase Phase { get; private set; } = VoyagePhase.Locked;

        public bool ClothReady { get; private set; }
        public bool CedarReady { get; private set; }

        /// <summary>True once the briefing has been shown, so later visits can skip it.</summary>
        public bool BriefingSeen { get; set; }

        /// <summary>Null until the first complete manifest check, then whether it was entirely correct.</summary>
        public bool? FirstCheckPerfect { get; private set; }

        public int ManifestChecks { get; private set; }

        public VoyageResult Result { get; private set; }

        public IReadOnlyCollection<VoyageGood> Secured => secured;
        public IReadOnlyList<VoyagePort> Route => route;
        public IReadOnlyList<VoyagePort> Itinerary => itinerary;
        public IReadOnlyList<string> Receipts => receipts;
        public int Delivered => receipts.Count;
        public int PlacedCount => placements.Count;
        public bool ManifestVerified => manifestVerified;
        public int RouteCost => VoyageOrder.RouteCost(route);

        public CargoSlot? SlotOf(CargoPiece piece) => placements.TryGetValue(piece, out var slot) ? slot : (CargoSlot?)null;

        public CargoPiece? PieceIn(CargoSlot slot)
        {
            foreach (var pair in placements)
            {
                if (pair.Value == slot)
                {
                    return pair.Key;
                }
            }

            return null;
        }

        public VoyagePort? AssignmentOf(VoyageGood good) => assignments.TryGetValue(good, out var port) ? port : (VoyagePort?)null;

        public VoyageGood? GoodAssignedTo(VoyagePort port)
        {
            foreach (var pair in assignments)
            {
                if (pair.Value == port)
                {
                    return pair.Key;
                }
            }

            return null;
        }

        public bool IsSecured(VoyageGood good) => secured.Contains(good);

        /// <summary>All pieces of a good are aboard, so its group can be tied down.</summary>
        public bool IsStowed(VoyageGood good) => VoyageOrder.Good(good).Pieces.All(placements.ContainsKey);

        /// <summary>
        /// Reads the workshop results. A finished dye batch releases exactly two rolls, and the repair
        /// releases one cedar bundle, however often the workshops are replayed. Loading opens once both are ready.
        /// </summary>
        public void UpdateWorkshops(bool dyeComplete, bool hullRepaired)
        {
            ClothReady |= dyeComplete;
            CedarReady |= hullRepaired;
            if (Phase == VoyagePhase.Locked && ClothReady && CedarReady)
            {
                Phase = VoyagePhase.Stow;
            }
        }

        // Stow

        public VoyageFailure TryPlace(CargoPiece piece, CargoSlot slot)
        {
            if (!VoyageOrder.IsDefined(piece) || !VoyageOrder.IsDefined(slot)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Stow && Phase != VoyagePhase.Secure) return VoyageFailure.WrongPhase;
            if (placements.ContainsKey(piece)) return VoyageFailure.AlreadyPlaced;
            if (PieceIn(slot) != null) return VoyageFailure.SlotTaken;
            if (!VoyageOrder.Good(VoyageOrder.GoodOf(piece)).Slots.Contains(slot)) return VoyageFailure.WrongSlot;

            placements[piece] = slot;
            placementOrder.Add(piece);
            if (placements.Count == VoyageOrder.PieceCount && Phase == VoyagePhase.Stow)
            {
                Phase = VoyagePhase.Secure;
            }

            return VoyageFailure.None;
        }

        /// <summary>Takes the most recently placed piece back to the quay. Moving cargo undoes its lashing.</summary>
        public VoyageFailure UndoPlacement(out CargoPiece removed)
        {
            removed = default;
            if (Phase != VoyagePhase.Stow && Phase != VoyagePhase.Secure) return VoyageFailure.WrongPhase;
            if (placementOrder.Count == 0) return VoyageFailure.NothingToUndo;
            removed = placementOrder[placementOrder.Count - 1];
            return Remove(removed);
        }

        /// <summary>Takes a placed piece back to the quay.</summary>
        public VoyageFailure Remove(CargoPiece piece)
        {
            if (!VoyageOrder.IsDefined(piece)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Stow && Phase != VoyagePhase.Secure) return VoyageFailure.WrongPhase;
            if (!placements.ContainsKey(piece)) return VoyageFailure.NotPlaced;

            placements.Remove(piece);
            placementOrder.Remove(piece);
            secured.Remove(VoyageOrder.GoodOf(piece));
            Phase = VoyagePhase.Stow;
            return VoyageFailure.None;
        }

        // Secure

        public VoyageFailure TrySecure(LashingRing start, LashingRing end)
        {
            if (!VoyageOrder.IsDefined(start.Group) || !VoyageOrder.IsDefined(end.Group)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Secure) return VoyageFailure.WrongPhase;
            if (start.Group != end.Group || start.Far == end.Far) return VoyageFailure.WrongRing;
            if (!IsStowed(start.Group)) return VoyageFailure.NotPlaced;
            if (secured.Contains(start.Group)) return VoyageFailure.AlreadySecured;

            secured.Add(start.Group);
            if (secured.Count == VoyageOrder.GoodCount)
            {
                Phase = VoyagePhase.Match;
            }

            return VoyageFailure.None;
        }

        // Match

        /// <summary>
        /// Assigns a good to a port. A good already assigned elsewhere moves. A port already holding
        /// another good is refused with PortTaken, so reassignment is always an explicit choice.
        /// </summary>
        public VoyageFailure TryAssign(VoyageGood good, VoyagePort port)
        {
            if (!VoyageOrder.IsDefined(good) || !VoyageOrder.IsDefined(port)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Match) return VoyageFailure.WrongPhase;
            if (port == VoyagePort.Byblos) return VoyageFailure.NotADestination;
            var holder = GoodAssignedTo(port);
            if (holder != null && holder != good) return VoyageFailure.PortTaken;

            assignments[good] = port;
            manifestVerified = false;
            return VoyageFailure.None;
        }

        /// <summary>
        /// Sends <paramref name="good"/> to <paramref name="port"/> even when another good is already
        /// there. The displaced good takes this good's old port, or goes back to the tray when this
        /// good had none. Returns the displaced good, if any.
        /// </summary>
        public VoyageFailure Reassign(VoyageGood good, VoyagePort port, out VoyageGood? displaced)
        {
            displaced = null;
            var result = TryAssign(good, port);
            if (result != VoyageFailure.PortTaken)
            {
                return result;
            }

            var holder = GoodAssignedTo(port).Value;
            var previous = AssignmentOf(good);
            assignments[good] = port;
            if (previous != null)
            {
                assignments[holder] = previous.Value;
            }
            else
            {
                assignments.Remove(holder);
            }

            manifestVerified = false;
            displaced = holder;
            return VoyageFailure.None;
        }

        public VoyageFailure Unassign(VoyageGood good)
        {
            if (!VoyageOrder.IsDefined(good)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Match) return VoyageFailure.WrongPhase;
            if (!assignments.Remove(good)) return VoyageFailure.NothingToUndo;
            manifestVerified = false;
            return VoyageFailure.None;
        }

        /// <summary>
        /// Checks a complete manifest. Returns the goods sent to the wrong merchant, without revealing
        /// the right one. Only complete checks count toward the first-check star.
        /// </summary>
        public VoyageFailure CheckManifest(out IReadOnlyList<VoyageGood> mismatched)
        {
            mismatched = Array.Empty<VoyageGood>();
            if (Phase != VoyagePhase.Match) return VoyageFailure.WrongPhase;
            if (assignments.Count < VoyageOrder.GoodCount) return VoyageFailure.Incomplete;

            mismatched = VoyageOrder.Goods.Where(g => assignments[g] != VoyageOrder.Good(g).Destination).ToArray();
            ManifestChecks++;
            FirstCheckPerfect ??= mismatched.Count == 0;
            if (mismatched.Count > 0) return VoyageFailure.Mismatch;

            manifestVerified = true;
            Phase = VoyagePhase.Route;
            return VoyageFailure.None;
        }

        /// <summary>Goes back from planning the route to the manifest, keeping valid matches.</summary>
        public VoyageFailure ReviewManifest()
        {
            if (Phase != VoyagePhase.Route) return VoyageFailure.WrongPhase;
            Phase = VoyagePhase.Match;
            route.Clear();
            return VoyageFailure.None;
        }

        // Route

        public VoyageFailure AppendStop(VoyagePort port)
        {
            if (!VoyageOrder.IsDefined(port)) return VoyageFailure.Unknown;
            if (Phase != VoyagePhase.Route) return VoyageFailure.WrongPhase;
            if (port == VoyagePort.Byblos) return VoyageFailure.NotADestination;
            if (route.Contains(port)) return VoyageFailure.RepeatedStop;
            route.Add(port);
            return VoyageFailure.None;
        }

        public VoyageFailure UndoStop()
        {
            if (Phase != VoyagePhase.Route) return VoyageFailure.WrongPhase;
            if (route.Count == 0) return VoyageFailure.NothingToUndo;
            route.RemoveAt(route.Count - 1);
            return VoyageFailure.None;
        }

        public VoyageFailure ClearRoute()
        {
            if (Phase != VoyagePhase.Route) return VoyageFailure.WrongPhase;
            route.Clear();
            return VoyageFailure.None;
        }

        /// <summary>
        /// Confirms departure. Every rule is checked again here, even if the UI already disabled the
        /// button. Freezes the itinerary and the score.
        /// </summary>
        public VoyageFailure TryDispatch()
        {
            if (Phase != VoyagePhase.Route) return VoyageFailure.WrongPhase;
            bool stowed = VoyageOrder.Pieces.All(p => placements.TryGetValue(p, out var slot)
                && VoyageOrder.Good(VoyageOrder.GoodOf(p)).Slots.Contains(slot));
            bool tied = VoyageOrder.Goods.All(secured.Contains);
            bool matched = manifestVerified && VoyageOrder.Goods.All(g =>
                assignments.TryGetValue(g, out var port) && port == VoyageOrder.Good(g).Destination);
            if (!stowed || !tied || !matched) return VoyageFailure.Incomplete;
            if (route.Count != VoyageOrder.StopCount || route.Distinct().Count() != VoyageOrder.StopCount
                || route.Contains(VoyagePort.Byblos))
            {
                return VoyageFailure.RouteIncomplete;
            }

            itinerary.Clear();
            itinerary.AddRange(route);
            Phase = VoyagePhase.Sailing;
            return VoyageFailure.None;
        }

        // Sailing

        /// <summary>The next stop to sail to, or null when every delivery is made.</summary>
        public VoyagePort? NextStop => Phase == VoyagePhase.Sailing && Delivered < itinerary.Count
            ? itinerary[Delivered]
            : (VoyagePort?)null;

        /// <summary>Arrives at the next stop and delivers its cargo once. Skipping the voyage calls this for each leg.</summary>
        public VoyageFailure CompleteLeg(out string receipt)
        {
            receipt = null;
            if (Phase != VoyagePhase.Sailing) return VoyageFailure.WrongPhase;
            if (Delivered >= itinerary.Count) return VoyageFailure.NothingLeft;

            var port = itinerary[Delivered];
            receipt = VoyageOrder.Good(VoyageOrder.GoodFor(port).Value).Receipt;
            receipts.Add(receipt);
            if (receipts.Count == itinerary.Count)
            {
                bool manifestStar = FirstCheckPerfect == true;
                int cost = VoyageOrder.RouteCost(itinerary);
                bool routeStar = cost == VoyageOrder.BestRouteCost;
                int stars = 1 + (manifestStar ? 1 : 0) + (routeStar ? 1 : 0);
                Result = new VoyageResult(itinerary.ToArray(), receipts.ToArray(), stars, true, manifestStar, routeStar, cost);
                Phase = VoyagePhase.Delivered;
            }

            return VoyageFailure.None;
        }

        /// <summary>Turns the ship for home. Raises ReturnStarted exactly once.</summary>
        public VoyageFailure StartReturn()
        {
            if (Phase != VoyagePhase.Delivered || returned) return VoyageFailure.WrongPhase;
            returned = true;
            Phase = VoyagePhase.Returning;
            ReturnStarted?.Invoke(Result);
            return VoyageFailure.None;
        }
    }
}
