using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace QEthics;

public class RecipeWorker_CreateBrainScan : RecipeWorker
{
    public override AcceptanceReport AvailableReport(Thing thing, BodyPartRecord part = null)
    {
        var reason = "";
        if (thing is Pawn pawn && BrainManipUtility.IsValidBrainScanningTarget(pawn, ref reason, true))
        {
            return true;
        }

        return reason;
    }

    public override void ApplyOnPawn(Pawn pawn, BodyPartRecord part, Pawn billDoer, List<Thing> ingredients, Bill bill)
    {
        var props = ingredients?.FirstOrDefault()?.def.GetModExtension<RecipeOutcomeProperties>();
        if (props != null)
        {
            var brainScan = BrainManipUtility.MakeBrainScan(pawn, props.outputThingDef);
            GenPlace.TryPlaceThing(brainScan, billDoer.Position, billDoer.Map, ThingPlaceMode.Near);
        }

        Find.HistoryEventsManager.RecordEvent(new HistoryEvent(QEHistoryDefOf.BrainScan,
            billDoer.Named(HistoryEventArgsNames.Doer)));

        if (QEESettings.instance.lethalBrainScanning)
        {
            destroyBrain(pawn, billDoer);
            return;
        }

        //Give headache
        pawn.health.AddHediff(QEHediffDefOf.QE_Headache, pawn.health.hediffSet.GetBrain());
    }

    private void destroyBrain(Pawn pawn, Pawn billDoer)
    {
        var brain = pawn.health.hediffSet.GetBrain();
        if (brain == null)
        {
            return;
        }

        var isViolation = IsViolationOnPawn(pawn, brain, Faction.OfPlayer);
        pawn.TakeDamage(new DamageInfo(DamageDefOf.SurgicalCut, 99999f, 999f, -1f, null, brain));

        if (!pawn.Dead)
        {
            pawn.Kill(null);
        }

        ThoughtUtility.GiveThoughtsForPawnExecuted(pawn, billDoer, PawnExecutionKind.OrganHarvesting);
        if (isViolation)
        {
            ReportViolation(pawn, billDoer, pawn.HomeFaction, -70);
        }

        Messages.Message("QE_BrainScanLethalMessage".Translate(pawn.Named("PAWN")), new LookTargets(pawn.Corpse),
            MessageTypeDefOf.NegativeEvent);
    }
}