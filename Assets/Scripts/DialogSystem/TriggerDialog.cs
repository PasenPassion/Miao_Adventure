using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// 角色触发对话
    /// </summary>
    public class TriggerDialog : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("第几次点击对话")]
        int currentDialogID = 1;
        int MaxDialogTimes;
        [SerializeField] private DialogRoleData roleData;
        [SerializeField] private TextAsset[] TextContent;
        [SerializeField] private Sprite[] illustrations;
        void Start()
        {
            MaxDialogTimes = TextContent.Length;
        }
        //点击触发
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!Dialog.Instance.isDialoging)
            {
                Dialog.Instance.StartDialogue(TextContent[currentDialogID - 1], roleData, illustrations);
                if (currentDialogID < MaxDialogTimes)
                    currentDialogID++;
                else
                    currentDialogID = MaxDialogTimes;
            }
        }
    }
}

