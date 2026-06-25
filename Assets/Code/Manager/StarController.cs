using DG.Tweening;
using UnityEngine;

public class StarController : MonoBehaviour
{
    [Header("Pickup Effect")]
    [SerializeField] private GameObject pickupParticlePrefab; // 준비된 파티클 프리팹
    [SerializeField] private float riseHeight = 3f;   // 위로 올라가는 높이
    [SerializeField] private float duration = 0.7f; // 연출 전체 시간
    [SerializeField] private float spinTurns = 2f;   // 올라가며 도는 바퀴 수
    [SerializeField] private Ease riseEase = Ease.OutCubic;

    private bool _collected;

    public void Collect()
    {
        if (_collected) return;
        _collected = true;

        if (pickupParticlePrefab != null)
            Instantiate(pickupParticlePrefab, transform.position, Quaternion.identity);

        Sequence seq = DOTween.Sequence();
        seq.Join(transform.DOMoveY(transform.position.y + riseHeight, duration).SetEase(riseEase));
        seq.Join(transform.DOLocalRotate(new Vector3(0f, 360f * spinTurns, 0f), duration,
            RotateMode.FastBeyond360).SetEase(Ease.Linear));
        seq.Join(transform.DOScale(0f, duration).SetEase(Ease.InCubic));
        seq.OnComplete(() => Destroy(gameObject));
    }
}