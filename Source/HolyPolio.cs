using System.Collections.Generic;
using RimWorld;
using Verse;


namespace HolyPolio
{ 
    [StaticConstructorOnStartup]
    public static class HolyPolioStartup
    {
        static HolyPolioStartup()
        {
            Log.Message($"[HolyPolio] Initialize: DLL loaded successfully.");
        }
    } 

    [DefOf]
    public static class HolyPolioDefOf
    {
        public static HediffDef PostPolioLeg;
		public static PreceptDef HolyPolio_Precept; 

        static HolyPolioDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(HolyPolioDefOf));
        }
    }
    public class ThoughtWorker_BeautifulPolioLegs : ThoughtWorker_Precept_Social
    {
        protected override ThoughtState ShouldHaveThought(Pawn p, Pawn otherPawn)
        {
            int polioLegsCnt = 0;
            if (p == null || otherPawn == null || p == otherPawn)
                return ThoughtState.Inactive;
            foreach (Hediff hediff in otherPawn.health.hediffSet.hediffs)
            {
                if (hediff.def  ==  HolyPolioDefOf.PostPolioLeg )
                    polioLegsCnt++;
            }
            if(polioLegsCnt == 2)
            {
                return ThoughtState.ActiveAtStage(1);
            }
            else if (polioLegsCnt == 1)
            {
                return ThoughtState.ActiveAtStage(0);
            }
            else
            {
                return ThoughtState.Inactive;
            }
        }
    }

    public class ThoughtWorker_HolyPolio : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p.Map == null || HolyPolioDefOf.PostPolioLeg == null)
            {
                return ThoughtState.Inactive;
            }
			if (p.Ideo == null || !p.Ideo.HasPrecept(HolyPolioDefOf.HolyPolio_Precept))
			{
				return ThoughtState.Inactive;
			}
            List<Pawn> colonists = p.Map.mapPawns.FreeColonists;
            for (int i = 0; i < colonists.Count; i++)
            {
                Pawn other = colonists[i];
                // Check other colonists on the map (excluding the pawn evaluating the thought)
                if (other != p && other.health?.hediffSet != null && other.health.hediffSet.HasHediff(HolyPolioDefOf.PostPolioLeg))
                {
                    return ThoughtState.ActiveAtStage(0);
                }
            }

            return ThoughtState.Inactive;
        }
    }
}
