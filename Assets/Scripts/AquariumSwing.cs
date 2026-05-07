using UnityEngine;
using DG.Tweening;

public class AquariumSwing : MonoBehaviour
{
    public Transform target; // Аквариум

    [Header("Горизонтальное движение и наклон")]
    public float moveAmount = 0.25f;     // Насколько уходит в сторону
    public float rotateAngle = 25f;      // Угол наклона

    [Header("Вертикальное движение")]
    public float liftAmount = 0.15f;     // Насколько приподнимается вверх в начале

    [Header("Этапы анимации")]
    public float firstMoveDuration = 0.2f;
    public float pauseDuration = 0.1f;
    public float reboundDuration = 0.3f;
    public float settleDuration = 0.5f;

    public void Shake()
    {
        int direction = Random.value < 0.5f ? 1 : -1;

        // Горизонтальные и поворотные позиции
        Vector3 firstPos = new Vector3(moveAmount * direction, liftAmount, 0);
        Vector3 firstRot = new Vector3(0, 0, rotateAngle * direction);

        Vector3 reboundPos = new Vector3(moveAmount * -0.6f * direction, liftAmount * 0.3f, 0);
        Vector3 reboundRot = new Vector3(0, 0, rotateAngle * -0.5f * direction);

        Vector3 settlePos = new Vector3(moveAmount * 0.2f * direction, liftAmount * 0.1f, 0);
        Vector3 settleRot = new Vector3(0, 0, rotateAngle * 0.2f * direction);

        Sequence seq = DOTween.Sequence();

        // Этап 1: рывок в сторону и вверх
        seq.Append(target.DOLocalMove(firstPos, firstMoveDuration).SetEase(Ease.OutQuad));
        seq.Join(target.DOLocalRotate(firstRot, firstMoveDuration).SetEase(Ease.OutQuad));

        // Этап 2: пауза
        seq.AppendInterval(pauseDuration);

        // Этап 3: отскок обратно (уже чуть ниже)
        seq.Append(target.DOLocalMove(reboundPos, reboundDuration).SetEase(Ease.OutSine));
        seq.Join(target.DOLocalRotate(reboundRot, reboundDuration).SetEase(Ease.OutSine));

        // Этап 4: почти остановка
        seq.Append(target.DOLocalMove(settlePos, settleDuration * 0.5f).SetEase(Ease.InOutSine));
        seq.Join(target.DOLocalRotate(settleRot, settleDuration * 0.5f).SetEase(Ease.InOutSine));

        // Этап 5: возврат в центр
        seq.Append(target.DOLocalMove(Vector3.zero, settleDuration * 0.5f).SetEase(Ease.OutSine));
        seq.Join(target.DOLocalRotate(Vector3.zero, settleDuration * 0.5f).SetEase(Ease.OutSine));
    }
}
