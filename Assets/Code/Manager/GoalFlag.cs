using DG.Tweening;
using UnityEngine;

public class GoalFlag : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 0.4f;
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"); // URP
    private bool _removed;

    public void FadeOut()
    {
        if (_removed) return;
        _removed = true;

        var renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) { Destroy(gameObject); return; }

        var mpb = new MaterialPropertyBlock();
        var startColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            startColors[i] = renderers[i].sharedMaterial != null
                ? renderers[i].sharedMaterial.GetColor(BaseColorId)
                : Color.white;

        DOTween.To(() => 1f, a =>
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                Color c = startColors[i];
                c.a = startColors[i].a * a;   // 1 → 0
                renderers[i].GetPropertyBlock(mpb);
                mpb.SetColor(BaseColorId, c);
                renderers[i].SetPropertyBlock(mpb);
            }
        }, 0f, fadeDuration).SetEase(Ease.Linear)
        .OnComplete(() => Destroy(gameObject));
    }
}