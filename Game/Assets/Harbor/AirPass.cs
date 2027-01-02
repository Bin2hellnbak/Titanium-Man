using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.Experimental.Rendering;

namespace Titanium.Harbor
{
    // Integrate in half resolution after opaque depth, before jets, rain
    // and visor glass. Blend directly into colour, without a scene copy.
    internal sealed class AirPass : ScriptableRenderPass
    {
        readonly Material material;
        static readonly Vector4 full=new(1,1,0,0);
        sealed class Data { public Material effect; public TextureHandle source; }

        internal AirPass(Texture2D weather)
        {
            material=new Material(Resources.Load<Shader>("Harbor/MarineAir"));
            material.SetTexture("_CloudField",weather);
            renderPassEvent=RenderPassEvent.BeforeRenderingTransparents;
            ConfigureInput(ScriptableRenderPassInput.Depth);
        }

        public override void RecordRenderGraph(RenderGraph graph,ContextContainer frame)
        {
            var res=frame.Get<UniversalResourceData>();
            if(!res.cameraDepthTexture.IsValid())return;
            var desc=graph.GetTextureDesc(res.activeColorTexture);
            desc.width=(desc.width+1)/2;
            desc.height=(desc.height+1)/2;
            desc.msaaSamples=MSAASamples.None;
            desc.bindTextureMS=false;
            desc.colorFormat=GraphicsFormat.R16G16B16A16_SFloat;
            desc.filterMode=FilterMode.Bilinear;
            desc.clearBuffer=false;
            desc.name="Coastal scattering";
            var scatter=graph.CreateTexture(desc);
            using(var pass=graph.AddRasterRenderPass<Data>("Integrate coastal mist",out var data))
            {
                data.effect=material;
                pass.UseTexture(res.cameraDepthTexture);
                if(res.mainShadowsTexture.IsValid())pass.UseTexture(res.mainShadowsTexture);
                pass.SetRenderAttachment(scatter,0,AccessFlags.WriteAll);
                pass.SetRenderFunc(static (Data d,RasterGraphContext ctx)=>
                    Blitter.BlitTexture(ctx.cmd,full,d.effect,0));
            }
            using(var pass=graph.AddRasterRenderPass<Data>("Resolve mist",out var data))
            {
                data.source=scatter;
                data.effect=material;
                pass.UseTexture(scatter);
                pass.UseTexture(res.cameraDepthTexture);
                pass.SetRenderAttachment(res.activeColorTexture,0,AccessFlags.ReadWrite);
                pass.SetRenderFunc(static (Data d,RasterGraphContext ctx)=>
                    Blitter.BlitTexture(ctx.cmd,d.source,full,d.effect,1));
            }
        }

        internal void Release()=>Object.Destroy(material);
    }
}
