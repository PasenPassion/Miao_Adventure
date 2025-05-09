using UnityEngine;
using EasyTransition;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// 选项触发的事件
    /// </summary>
    public class TriggerEvent : MonoBehaviour
    {
        [SerializeField] private DialogRoleData[] roleDatas;
        public int sceneIndex;
        public void NextDialog(int id)
        {
            Dialog.Instance.StartDialogue(roleDatas[id].TextContent[0], roleDatas[id], roleDatas[id].illustrations, this);
        }
        public void EnterGame()
        {
            Debug.Log("Enter Game");
            TransitionManager.Instance.LoadScene(sceneIndex, "RectangleWipe", 0);
        }
    }
}
