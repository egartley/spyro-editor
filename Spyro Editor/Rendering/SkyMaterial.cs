using HelixToolkit.SharpDX.Core;
using HelixToolkit.SharpDX.Core.Model;
using HelixToolkit.WinUI;

namespace Spyro_Editor.Rendering
{
    public class SkyMaterial : Material
    {
        protected override MaterialCore OnCreateCore()
        {
            return new SkyMaterialCore();
        }
    }

    public class SkyMaterialCore : MaterialCore
    {
        public override MaterialVariable CreateMaterialVariables(IEffectsManager manager, IRenderTechnique technique)
        {
            return new PassOnlyMaterialVariable(PS1EffectsManager.SkyPass, technique);
        }
    }
}
