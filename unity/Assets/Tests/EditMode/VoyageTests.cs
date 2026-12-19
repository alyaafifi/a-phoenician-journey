using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PhoenicianJourney.Trade;

namespace PhoenicianJourney.Tests
{
    /// <summary>Sprint 4 voyage rules: stow, secure, match, route, sail and return.</summary>
    public sealed class VoyageTests
    {
        private static readonly (CargoPiece Piece, CargoSlot Slot)[] CorrectStowage =
        {
            (CargoPiece.ClothA, CargoSlot.SternLockerFore),
            (CargoPiece.ClothB, CargoSlot.SternLockerAft),
            (CargoPiece.Cedar, CargoSlot.Hatch),
            (CargoPiece.Wine, CargoSlot.ForwardRack),
            (CargoPiece.Oil, CargoSlot.BracedRack),
            (CargoPiece.Beads, CargoSlot.ProtectedChest),
        };

        private static VoyageSession Unlocked()
        {
            var session = new VoyageSession();
            session.UpdateWorkshops(dyeComplete: true, hullRepaired: true);
            return session;
        }

        private static VoyageSession Stowed()
        {
            var session = Unlocked();
            foreach (var (piece, slot) in CorrectStowage)
            {
                Assert.That(session.TryPlace(piece, slot), Is.EqualTo(VoyageFailure.None), $"{piece} → {slot}");
            }

            return session;
        }

        private static VoyageSession Secured()
        {
            var session = Stowed();
            foreach (var good in VoyageOrder.Goods)
            {
                Assert.That(session.TrySecure(new LashingRing(good, false), new LashingRing(good, true)), Is.EqualTo(VoyageFailure.None));
            }

            return session;
        }

        private static VoyageSession Matched()
        {
            var session = Secured();
            foreach (var good in VoyageOrder.Goods)
            {
                Assert.That(session.TryAssign(good, VoyageOrder.Good(good).Destination), Is.EqualTo(VoyageFailure.None));
            }

            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.None));
            return session;
        }

        private static void Plan(VoyageSession session, IEnumerable<VoyagePort> stops)
        {
            foreach (var stop in stops)
            {
                Assert.That(session.AppendStop(stop), Is.EqualTo(VoyageFailure.None));
            }
        }

        private static void SailAll(VoyageSession session)
        {
            while (session.Phase == VoyagePhase.Sailing)
            {
                Assert.That(session.CompleteLeg(out _), Is.EqualTo(VoyageFailure.None));
            }
        }

        [Test]
        public void OrderTableHasSixPiecesFiveGoodsAndFiveDistinctDestinations()
        {
            Assert.That(VoyageOrder.Pieces.Count, Is.EqualTo(6));
            Assert.That(VoyageOrder.Goods.Count, Is.EqualTo(5));
            Assert.That(VoyageOrder.Goods.Select(g => VoyageOrder.Good(g).Destination).Distinct().Count(), Is.EqualTo(5));
            Assert.That(VoyageOrder.Goods.Select(g => VoyageOrder.Good(g).Destination), Has.None.EqualTo(VoyagePort.Byblos));
            Assert.That(VoyageOrder.Good(VoyageGood.Cloth).Pieces.Count, Is.EqualTo(2));
            Assert.That(VoyageOrder.Good(VoyageGood.Cloth).Destination, Is.EqualTo(VoyagePort.Kition));
            Assert.That(VoyageOrder.Good(VoyageGood.Cedar).Destination, Is.EqualTo(VoyagePort.Egypt));
            Assert.That(VoyageOrder.Good(VoyageGood.Cloth).LetterLines, Is.EqualTo(new[] { 3, 4 }));
            Assert.That(VoyageOrder.Good(VoyageGood.Cedar).LetterLines, Is.EqualTo(new[] { 5, 6 }));
            var slots = VoyageOrder.Goods.SelectMany(g => VoyageOrder.Good(g).Slots).ToList();
            Assert.That(slots.Distinct().Count(), Is.EqualTo(slots.Count), "each slot belongs to one good");
        }

        [Test]
        public void LoadingOpensOnlyAfterBothWorkshopsInEitherOrder()
        {
            var dyeFirst = new VoyageSession();
            Assert.That(dyeFirst.TryPlace(CargoPiece.Wine, CargoSlot.ForwardRack), Is.EqualTo(VoyageFailure.WrongPhase));
            dyeFirst.UpdateWorkshops(true, false);
            Assert.That(dyeFirst.Phase, Is.EqualTo(VoyagePhase.Locked));
            dyeFirst.UpdateWorkshops(true, true);
            Assert.That(dyeFirst.Phase, Is.EqualTo(VoyagePhase.Stow));

            var repairFirst = new VoyageSession();
            repairFirst.UpdateWorkshops(false, true);
            Assert.That(repairFirst.Phase, Is.EqualTo(VoyagePhase.Locked));
            repairFirst.UpdateWorkshops(true, false);
            Assert.That(repairFirst.Phase, Is.EqualTo(VoyagePhase.Stow), "readiness is remembered between visits");
        }

        [Test]
        public void RepeatedWorkshopCompletionsNeverAddStock()
        {
            var session = Unlocked();
            session.UpdateWorkshops(true, true);
            session.UpdateWorkshops(true, true);
            Assert.That(VoyageOrder.Pieces.Count(p => VoyageOrder.GoodOf(p) == VoyageGood.Cloth), Is.EqualTo(2));
            foreach (var (piece, slot) in CorrectStowage)
            {
                session.TryPlace(piece, slot);
            }

            Assert.That(session.PlacedCount, Is.EqualTo(6));
            Assert.That(session.TryPlace(CargoPiece.ClothA, CargoSlot.SternLockerAft), Is.EqualTo(VoyageFailure.AlreadyPlaced));
        }

        [Test]
        public void SixUniquePlacementsInEitherClothOrder()
        {
            var forward = Stowed();
            Assert.That(forward.Phase, Is.EqualTo(VoyagePhase.Secure));

            var swapped = Unlocked();
            Assert.That(swapped.TryPlace(CargoPiece.ClothB, CargoSlot.SternLockerFore), Is.EqualTo(VoyageFailure.None));
            Assert.That(swapped.TryPlace(CargoPiece.ClothA, CargoSlot.SternLockerAft), Is.EqualTo(VoyageFailure.None));
            foreach (var (piece, slot) in CorrectStowage.Skip(2))
            {
                Assert.That(swapped.TryPlace(piece, slot), Is.EqualTo(VoyageFailure.None));
            }

            Assert.That(swapped.PlacedCount, Is.EqualTo(6));
            Assert.That(swapped.Phase, Is.EqualTo(VoyagePhase.Secure));
        }

        [Test]
        public void InvalidDropsLeaveCountsIntact()
        {
            var session = Unlocked();
            Assert.That(session.TryPlace(CargoPiece.ClothA, CargoSlot.Hatch), Is.EqualTo(VoyageFailure.WrongSlot));
            Assert.That(session.TryPlace(CargoPiece.Beads, CargoSlot.ForwardRack), Is.EqualTo(VoyageFailure.WrongSlot));
            Assert.That(session.PlacedCount, Is.Zero);

            Assert.That(session.TryPlace(CargoPiece.ClothA, CargoSlot.SternLockerFore), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.TryPlace(CargoPiece.ClothB, CargoSlot.SternLockerFore), Is.EqualTo(VoyageFailure.SlotTaken));
            Assert.That(session.TryPlace(CargoPiece.ClothA, CargoSlot.SternLockerAft), Is.EqualTo(VoyageFailure.AlreadyPlaced));
            Assert.That(session.TryPlace((CargoPiece)99, CargoSlot.Hatch), Is.EqualTo(VoyageFailure.Unknown));
            Assert.That(session.TryPlace(CargoPiece.Cedar, (CargoSlot)99), Is.EqualTo(VoyageFailure.Unknown));
            Assert.That(session.PlacedCount, Is.EqualTo(1));
            Assert.That(session.SlotOf(CargoPiece.ClothA), Is.EqualTo(CargoSlot.SternLockerFore));
        }

        [Test]
        public void UndoReturnsTheLastPieceAndUnlocksItsTie()
        {
            var session = Secured();
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Match));

            var stowing = Stowed();
            stowing.TrySecure(new LashingRing(VoyageGood.Beads, true), new LashingRing(VoyageGood.Beads, false));
            Assert.That(stowing.IsSecured(VoyageGood.Beads), Is.True);
            Assert.That(stowing.UndoPlacement(out var removed), Is.EqualTo(VoyageFailure.None));
            Assert.That(removed, Is.EqualTo(CargoPiece.Beads));
            Assert.That(stowing.IsSecured(VoyageGood.Beads), Is.False, "moving a parcel invalidates its tie");
            Assert.That(stowing.Phase, Is.EqualTo(VoyagePhase.Stow));
            Assert.That(stowing.PlacedCount, Is.EqualTo(5));
            Assert.That(stowing.TryPlace(CargoPiece.Beads, CargoSlot.ProtectedChest), Is.EqualTo(VoyageFailure.None));
            Assert.That(stowing.Phase, Is.EqualTo(VoyagePhase.Secure));

            var empty = Unlocked();
            Assert.That(empty.UndoPlacement(out _), Is.EqualTo(VoyageFailure.NothingToUndo));
        }

        [Test]
        public void FiveTiesWithWrongRingsAndDuplicatesRefused()
        {
            var session = Stowed();
            Assert.That(session.TrySecure(new LashingRing(VoyageGood.Wine, false), new LashingRing(VoyageGood.Oil, true)), Is.EqualTo(VoyageFailure.WrongRing));
            Assert.That(session.TrySecure(new LashingRing(VoyageGood.Wine, false), new LashingRing(VoyageGood.Wine, false)), Is.EqualTo(VoyageFailure.WrongRing));
            Assert.That(session.Secured.Count, Is.Zero);
            Assert.That(session.TrySecure(new LashingRing(VoyageGood.Cloth, false), new LashingRing(VoyageGood.Cloth, true)), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.TrySecure(new LashingRing(VoyageGood.Cloth, true), new LashingRing(VoyageGood.Cloth, false)), Is.EqualTo(VoyageFailure.AlreadySecured));
            Assert.That(session.Secured.Count, Is.EqualTo(1), "both rolls share one lashing");
            foreach (var good in VoyageOrder.Goods.Skip(1))
            {
                Assert.That(session.TrySecure(new LashingRing(good, true), new LashingRing(good, false)), Is.EqualTo(VoyageFailure.None));
            }

            Assert.That(session.Secured.Count, Is.EqualTo(5));
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Match));
        }

        [Test]
        public void TyingBeforeEverythingIsStowedIsRefused()
        {
            var session = Unlocked();
            session.TryPlace(CargoPiece.Wine, CargoSlot.ForwardRack);
            Assert.That(session.TrySecure(new LashingRing(VoyageGood.Wine, false), new LashingRing(VoyageGood.Wine, true)), Is.EqualTo(VoyageFailure.WrongPhase));
        }

        [Test]
        public void FiveUniqueAssignmentsWithConflictsExplained()
        {
            var session = Secured();
            Assert.That(session.TryAssign(VoyageGood.Wine, VoyagePort.Byblos), Is.EqualTo(VoyageFailure.NotADestination));
            Assert.That(session.TryAssign(VoyageGood.Wine, VoyagePort.Caere), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.TryAssign(VoyageGood.Oil, VoyagePort.Caere), Is.EqualTo(VoyageFailure.PortTaken), "reassignment is explicit");
            Assert.That(session.AssignmentOf(VoyageGood.Oil), Is.Null);
            Assert.That(session.TryAssign(VoyageGood.Wine, VoyagePort.Carthage), Is.EqualTo(VoyageFailure.None), "a good can move to a free port");
            Assert.That(session.GoodAssignedTo(VoyagePort.Caere), Is.Null);
            Assert.That(session.Unassign(VoyageGood.Wine), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.Unassign(VoyageGood.Wine), Is.EqualTo(VoyageFailure.NothingToUndo));
        }

        [Test]
        public void ReassigningToATakenPortSwapsOrReturnsTheOtherCargo()
        {
            var session = Secured();
            session.TryAssign(VoyageGood.Wine, VoyagePort.Caere);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Carthage);
            Assert.That(session.Reassign(VoyageGood.Oil, VoyagePort.Caere, out var displaced), Is.EqualTo(VoyageFailure.None));
            Assert.That(displaced, Is.EqualTo(VoyageGood.Wine));
            Assert.That(session.AssignmentOf(VoyageGood.Oil), Is.EqualTo(VoyagePort.Caere));
            Assert.That(session.AssignmentOf(VoyageGood.Wine), Is.EqualTo(VoyagePort.Carthage), "the two cargoes swap");

            Assert.That(session.Reassign(VoyageGood.Beads, VoyagePort.Caere, out displaced), Is.EqualTo(VoyageFailure.None));
            Assert.That(displaced, Is.EqualTo(VoyageGood.Oil));
            Assert.That(session.AssignmentOf(VoyageGood.Oil), Is.Null, "a cargo with no port of its own goes back to the tray");
            Assert.That(session.Reassign(VoyageGood.Beads, VoyagePort.Byblos, out displaced), Is.EqualTo(VoyageFailure.NotADestination));
            Assert.That(displaced, Is.Null);
        }

        [Test]
        public void IncompleteChecksDoNotCountAndMistakesCanBeFixed()
        {
            var session = Secured();
            session.TryAssign(VoyageGood.Cloth, VoyagePort.Kition);
            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.Incomplete));
            Assert.That(session.ManifestChecks, Is.Zero);
            Assert.That(session.FirstCheckPerfect, Is.Null);

            session.TryAssign(VoyageGood.Cedar, VoyagePort.Egypt);
            session.TryAssign(VoyageGood.Wine, VoyagePort.Caere);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Carthage);
            session.TryAssign(VoyageGood.Beads, VoyagePort.Gadir);
            Assert.That(session.CheckManifest(out var wrong), Is.EqualTo(VoyageFailure.Mismatch));
            Assert.That(wrong, Is.EquivalentTo(new[] { VoyageGood.Wine, VoyageGood.Oil }));
            Assert.That(session.FirstCheckPerfect, Is.False);
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Match));
            Assert.That(session.AssignmentOf(VoyageGood.Cloth), Is.EqualTo(VoyagePort.Kition), "valid matches are kept");

            session.Unassign(VoyageGood.Wine);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Caere);
            session.TryAssign(VoyageGood.Wine, VoyagePort.Carthage);
            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.FirstCheckPerfect, Is.False, "the first check decides the star");
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Route));
        }

        [Test]
        public void AllRouteOrdersAreScoredAndTheCorridorIsBest()
        {
            Assert.That(VoyageOrder.RouteCost(VoyageOrder.PreferredRoute), Is.EqualTo(5));
            Assert.That(VoyageOrder.RouteCost(new[] { VoyagePort.Carthage, VoyagePort.Kition, VoyagePort.Egypt, VoyagePort.Caere, VoyagePort.Gadir }), Is.EqualTo(9));

            var permutations = Permute(VoyageOrder.Destinations.ToList()).ToList();
            Assert.That(permutations.Count, Is.EqualTo(120));
            var best = permutations.Min(VoyageOrder.RouteCost);
            Assert.That(best, Is.EqualTo(5));
            Assert.That(permutations.Count(p => VoyageOrder.RouteCost(p) == 5), Is.EqualTo(1), "only the corridor order scores 5");
            foreach (var permutation in permutations)
            {
                var session = Matched();
                Plan(session, permutation);
                Assert.That(session.RouteCost, Is.EqualTo(VoyageOrder.RouteCost(permutation)));
                Assert.That(session.TryDispatch(), Is.EqualTo(VoyageFailure.None));
            }
        }

        [Test]
        public void PartialRepeatedAndOriginRoutesAreRejected()
        {
            var session = Matched();
            Assert.That(session.AppendStop(VoyagePort.Byblos), Is.EqualTo(VoyageFailure.NotADestination));
            Assert.That(session.AppendStop(VoyagePort.Kition), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.AppendStop(VoyagePort.Kition), Is.EqualTo(VoyageFailure.RepeatedStop));
            Assert.That(session.TryDispatch(), Is.EqualTo(VoyageFailure.RouteIncomplete));
            Assert.That(session.UndoStop(), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.UndoStop(), Is.EqualTo(VoyageFailure.NothingToUndo));
            Plan(session, new[] { VoyagePort.Egypt, VoyagePort.Kition });
            Assert.That(session.ClearRoute(), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.Route, Is.Empty);
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Route));
        }

        [Test]
        public void DispatchIsRefusedBeforeEveryStepIsDone()
        {
            Assert.That(new VoyageSession().TryDispatch(), Is.EqualTo(VoyageFailure.WrongPhase));
            Assert.That(Stowed().TryDispatch(), Is.EqualTo(VoyageFailure.WrongPhase));
            Assert.That(Secured().TryDispatch(), Is.EqualTo(VoyageFailure.WrongPhase));
        }

        [Test]
        public void PerfectPlayEarnsThreeStarsFiveReceiptsAndOneReturn()
        {
            var session = Matched();
            Plan(session, VoyageOrder.PreferredRoute);
            Assert.That(session.TryDispatch(), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.TryDispatch(), Is.EqualTo(VoyageFailure.WrongPhase), "dispatch happens once");
            Assert.That(session.AppendStop(VoyagePort.Kition), Is.EqualTo(VoyageFailure.WrongPhase), "the route is frozen");
            Assert.That(session.NextStop, Is.EqualTo(VoyagePort.Kition));

            SailAll(session);
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Delivered));
            Assert.That(session.Receipts.Count, Is.EqualTo(5));
            Assert.That(session.Receipts[0], Does.Contain("Kition received both rolls"));
            Assert.That(session.CompleteLeg(out _), Is.EqualTo(VoyageFailure.WrongPhase), "deliveries never repeat");
            Assert.That(session.Result.Stars, Is.EqualTo(3));
            Assert.That(session.Result.ExtraSailing, Is.Zero);

            int returns = 0;
            VoyageResult received = null;
            session.ReturnStarted += r => { returns++; received = r; };
            Assert.That(session.StartReturn(), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.StartReturn(), Is.EqualTo(VoyageFailure.WrongPhase));
            Assert.That(returns, Is.EqualTo(1));
            Assert.That(received.ReturnOrigin, Is.EqualTo(VoyagePort.Gadir));
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Returning));
        }

        [Test]
        public void MistakesCostStarsButNeverStrandThePlayer()
        {
            var session = Secured();
            session.TryAssign(VoyageGood.Cloth, VoyagePort.Kition);
            session.TryAssign(VoyageGood.Cedar, VoyagePort.Egypt);
            session.TryAssign(VoyageGood.Wine, VoyagePort.Caere);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Carthage);
            session.TryAssign(VoyageGood.Beads, VoyagePort.Gadir);
            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.Mismatch));
            session.Unassign(VoyageGood.Wine);
            session.TryAssign(VoyageGood.Oil, VoyagePort.Caere);
            session.TryAssign(VoyageGood.Wine, VoyagePort.Carthage);
            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.None));

            Plan(session, new[] { VoyagePort.Carthage, VoyagePort.Kition, VoyagePort.Egypt, VoyagePort.Caere, VoyagePort.Gadir });
            Assert.That(session.TryDispatch(), Is.EqualTo(VoyageFailure.None));
            SailAll(session);
            Assert.That(session.Result.Stars, Is.EqualTo(1));
            Assert.That(session.Result.StowStar, Is.True);
            Assert.That(session.Result.ManifestStar, Is.False);
            Assert.That(session.Result.RouteStar, Is.False);
            Assert.That(session.Result.ExtraSailing, Is.EqualTo(4));
            Assert.That(session.Receipts[0], Does.Contain("Carthage"));
        }

        [Test]
        public void ReviewingTheManifestKeepsMatchesAndClearsTheRoute()
        {
            var session = Matched();
            Plan(session, new[] { VoyagePort.Kition, VoyagePort.Egypt });
            Assert.That(session.ReviewManifest(), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.Phase, Is.EqualTo(VoyagePhase.Match));
            Assert.That(session.Route, Is.Empty);
            Assert.That(session.AssignmentOf(VoyageGood.Beads), Is.EqualTo(VoyagePort.Gadir));
            Assert.That(session.ManifestVerified, Is.True);
            Assert.That(session.CheckManifest(out _), Is.EqualTo(VoyageFailure.None));
            Assert.That(session.FirstCheckPerfect, Is.True);
        }

        private static IEnumerable<VoyagePort[]> Permute(List<VoyagePort> items)
        {
            if (items.Count <= 1)
            {
                yield return items.ToArray();
                yield break;
            }

            for (int i = 0; i < items.Count; i++)
            {
                var rest = new List<VoyagePort>(items);
                rest.RemoveAt(i);
                foreach (var tail in Permute(rest))
                {
                    yield return new[] { items[i] }.Concat(tail).ToArray();
                }
            }
        }
    }
}
