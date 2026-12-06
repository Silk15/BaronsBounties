using System;
using ThunderRoad;

namespace BaronsBounties
{
    public abstract class SpellModuleBoomstick : SpellModule
    {
        public string spellId;
        public string primedEffectId;
        
        [NonSerialized]
        public EffectData primedEffectData;
        
        public override void OnCatalogRefresh()
        {
            base.OnCatalogRefresh();
            primedEffectData = Catalog.GetData<EffectData>(primedEffectId);
        }

        public virtual void Prime(ItemModuleBoomstick.Boomstick boomstick)
        {
            
        }
        
        public virtual void Detonate(ItemModuleBoomstick.Boomstick boomstick)
        {
            
        }
    }

    public abstract class SpellModuleBoomstick<T> : SpellModuleBoomstick where T : SpellCastCharge
    {
        public T spellCastCharge;

        public override void OnCatalogRefresh()
        {
            base.OnCatalogRefresh();
            spellCastCharge = Catalog.GetData<T>(spellId);
        }
    }
}