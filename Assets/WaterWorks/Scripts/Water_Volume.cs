
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Water_Volume : ScriptableRendererFeature
{
    class CustomRenderPass : ScriptableRenderPass
    {
        private RTHandle source;
        private RTHandle tempRenderTarget;
        private Material _material;

        public CustomRenderPass(Material mat)
        {
            _material = mat;
        }

        public void SetTarget(RTHandle target)
        {
            source = target;
        }

        public override void OnCameraSetup(
            CommandBuffer cmd,
            ref RenderingData renderingData)
        {
            RenderTextureDescriptor descriptor =
                renderingData.cameraData.cameraTargetDescriptor;

            descriptor.depthBufferBits = 0;

            RenderingUtils.ReAllocateIfNeeded(
                ref tempRenderTarget,
                descriptor,
                FilterMode.Bilinear,
                TextureWrapMode.Clamp,
                name: "_TemporaryColourTexture"
            );
        }

        public override void Execute(
            ScriptableRenderContext context,
            ref RenderingData renderingData)
        {
            if (renderingData.cameraData.cameraType == CameraType.Reflection)
                return;

            if (_material == null || source == null || tempRenderTarget == null)
                return;

            CommandBuffer cmd = CommandBufferPool.Get("Water Volume");

            Blitter.BlitCameraTexture(
                cmd,
                source,
                tempRenderTarget,
                _material,
                0
            );

            Blitter.BlitCameraTexture(
                cmd,
                tempRenderTarget,
                source
            );

            context.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }

        public void Dispose()
        {
            tempRenderTarget?.Release();
            tempRenderTarget = null;
        }
    }

    [System.Serializable]
    public class _Settings
    {
        public Material material = null;
        public RenderPassEvent renderPass =
            RenderPassEvent.AfterRenderingSkybox;
    }

    public _Settings settings = new _Settings();

    CustomRenderPass m_ScriptablePass;

    public override void Create()
    {
        if (settings.material == null)
        {
            settings.material =
                Resources.Load<Material>("Water_Volume");
        }

        if (settings.material == null)
        {
            Debug.LogError(
                "Water_Volume material was not found."
            );
            return;
        }

        m_ScriptablePass = new CustomRenderPass(settings.material);
        m_ScriptablePass.renderPassEvent = settings.renderPass;
    }

    public override void SetupRenderPasses(
        ScriptableRenderer renderer,
        in RenderingData renderingData)
    {
        if (m_ScriptablePass != null)
        {
            m_ScriptablePass.SetTarget(
                renderer.cameraColorTargetHandle
            );
        }
    }

    public override void AddRenderPasses(
        ScriptableRenderer renderer,
        ref RenderingData renderingData)
    {
        if (m_ScriptablePass != null)
        {
            renderer.EnqueuePass(m_ScriptablePass);
        }
    }

    protected override void Dispose(bool disposing)
    {
        m_ScriptablePass?.Dispose();
    }
}
