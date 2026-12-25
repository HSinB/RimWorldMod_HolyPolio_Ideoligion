using RimWorld;
using Verse;

namespace HolyPolio
{
    public class RoleRequirement_Hediff : RoleRequirement
    {
        public HediffDef hediff;
        public MemeDef requiredMeme;

        public override string GetLabel(Precept_Role role)
        {
            if (hediff == null)
            {
                return string.Empty;
            }
            return labelKey.Translate(hediff.LabelCap);
        }

        public override bool Met(Pawn p, Precept_Role role)
        {
            if (requiredMeme != null && (role?.ideo == null || !role.ideo.HasMeme(requiredMeme)))
            {
                return true;
            }

            if (p?.health?.hediffSet == null || hediff == null)
            {
                return false;
            }

            return p.health.hediffSet.HasHediff(hediff);
        }
    }
}
