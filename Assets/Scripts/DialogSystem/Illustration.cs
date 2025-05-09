using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// Image格式的插图
    /// 点击后淡出并显示下一句话
    /// </summary>
    public class Illustration : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            var illu = transform.GetChild(0).GetComponent<Image>();
            illu.DOFade(0, 1f);

            Dialog.Instance.dialoguePanel.GetComponent<Image>().DOFade(1, 0.5f).OnComplete(() =>
            Dialog.Instance.DisplayNextSentence());
        }
    }
}
