using UnityEngine;
using UnityEngine.EventSystems;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// 角色触发对话
    /// 第一次对话完后面互动都是固定对话
    /// </summary>
    public class TriggerDialog : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("第几次点击对话")]
        int currentDialogID = 1;
        int MaxDialogTimes;
        [SerializeField] private DialogRoleData roleData;
        TriggerEvent triggerEvent;
        void Start()
        {
            MaxDialogTimes = roleData.TextContent.Length;
            if (GetComponent<TriggerEvent>() != null)
                triggerEvent = GetComponent<TriggerEvent>();
        }
        //点击触发
        public void OnPointerClick(PointerEventData eventData)
        {
            if (!Dialog.Instance.isDialoging)
            {
                Dialog.Instance.StartDialogue(roleData.TextContent[currentDialogID - 1], roleData, roleData.illustrations, triggerEvent);
                if (currentDialogID < MaxDialogTimes)
                    currentDialogID++;
                else
                    currentDialogID = MaxDialogTimes;
            }
        }
    }
}

