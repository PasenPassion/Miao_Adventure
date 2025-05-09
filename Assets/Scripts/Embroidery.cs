using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;

public class Embroidery : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public PeddleGame gameController;
    public EmbroideryType type;

    Ease easeType = Ease.Linear;
    float shakeStrength = 0.01f;
    float angle = 60f;
    Tween _tween;

    SpriteRenderer spriteRenderer;
    Color _originalColor;
    float HightLightColor = 0.92f;
    float PressColor = 0.78f;
    public bool isSelected = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        _originalColor = spriteRenderer.color;
    }

    #region 浮动动画
    void StartShake()
    {
        _tween = transform.DOShakePosition(1f, shakeStrength, 1, angle, false, false).SetEase(easeType).SetLoops(-1, LoopType.Yoyo);
    }
    void StopShake()
    {
        if (_tween.IsActive())
        {
            _tween.Kill();//停止动画
            _tween = null;//清空引用
        }
    }
    public void resetParams(float _shakeStrength, float _angle, Ease _easeType)
    {
        easeType = _easeType;
        shakeStrength = _shakeStrength;
        angle = _angle;
    }
    void OnEnable()
    {
        StartShake();
    }
    void OnDisable()
    {
        StopShake();
        DontSelect();
    }
    #endregion
    #region 鼠标交互事件、颜色变化
    public void DontSelect()
    {
        isSelected = false;
        spriteRenderer.DOColor(_originalColor, 0.2f);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        isSelected = true;
        var _Color = _originalColor * PressColor;
        _Color.a = 1;
        spriteRenderer.DOColor(_Color, 0.2f);
        //    .OnComplete(() =>
        //{
        //    spriteRenderer.DOColor(_originalColor, 0.1f);
        //});
        if (gameController != null)
        {
            gameController.clickedEmbroidery(type);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
        {
            var _Color = _originalColor * HightLightColor;
            _Color.a = 1;

            spriteRenderer.DOColor(_Color, 0.2f);
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
            spriteRenderer.DOColor(_originalColor, 0.2f);
    }
    #endregion
    private void OnDestroy()
    {
        DOTween.KillAll();
    }
}
