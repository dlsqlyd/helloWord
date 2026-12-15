using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SP.Base
{
    public class ScreenDistortRenderFeature : ScriptableRendererFeature
    {
        [System.Serializable]
        public class ScreenDistortSettings
        {
            public RenderPassEvent passEvent;
            public Material material;
        }

        public ScreenDistortSettings settings = new ScreenDistortSettings();
        private ScreenDistortRenderPass renderPass;
        
        public override void Create()
        {
            renderPass = new ScreenDistortRenderPass(settings.passEvent, settings.material);
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            // var src = renderer.cameraColorTarget;
            // var dest = RenderTargetHandle.CameraTarget;
            //
            // renderPass.Setup(src, dest);
            // renderer.EnqueuePass(renderPass);
        }

        private class ScreenDistortRenderPass : ScriptableRenderPass
        {
            public Material blitMaterial;
            private RenderTargetIdentifier source;
            private RenderTargetHandle destination;
            private RenderTargetHandle temporaryColorTexture;
            private string profilerTag;

            public ScreenDistortRenderPass(RenderPassEvent renderPassEvent, Material blitMaterial)
            {
                this.renderPassEvent = renderPassEvent;
                this.blitMaterial = blitMaterial;
                profilerTag = "ScreenDistort";
                temporaryColorTexture.Init("_TemporaryColorTexture");
            }

            public void Setup(RenderTargetIdentifier source, RenderTargetHandle destination)
            {
                this.source = source;
                this.destination = destination;
            }

            public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
            {
                var cmd = CommandBufferPool.Get(profilerTag);

                var opaqueDesc = renderingData.cameraData.cameraTargetDescriptor;

                cmd.GetTemporaryRT(temporaryColorTexture.id, opaqueDesc);
                Blit(cmd, source, temporaryColorTexture.Identifier(), blitMaterial);
                Blit(cmd, temporaryColorTexture.Identifier(), source);
                cmd.ReleaseTemporaryRT(temporaryColorTexture.id);

                context.ExecuteCommandBuffer(cmd);
                CommandBufferPool.Release(cmd);
            }
        }
    }
}
