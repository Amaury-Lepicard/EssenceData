namespace EssenceData.code
{
    /// <summary>
    /// NO-OP CardTrait used as a marker for determining if a unit has a fusion already.
    /// </summary>
    public class CardTraitFused : CardTraitState
    {
        public override PropDescriptions CreateEditorInspectorDescriptions()
        {
            return [];
        }
    }
}
