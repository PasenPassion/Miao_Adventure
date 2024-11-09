using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// 对话管理系统
    /// </summary>
    public class Dialog : MonoBehaviour
    {
        public static Dialog Instance;
        public bool isDialoging;
        [SerializeField] private Text dialogueText;
        //[SerializeField]private Text dialogueText;
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private GameObject NextButton;
        [SerializeField] private Image illustration;
        [Header("RoleInfo")]
        [SerializeField] private Image Role;
        [SerializeField] private Text RoleName;
        public DialogRoleData roleData;
        [Header("文本内容")]
        public TextAsset TextContent;
        [Tooltip("插画内容")]
        Sprite[] illustrations;
        private Queue<string> sentences = new Queue<string>();
        [Header("-----------------")]
        int sentenceCount = 0;
        [Header("第几句话")]
        public int index = 0;
        bool isFull = false;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
                Destroy(gameObject);
            dialoguePanel.SetActive(false);
            illustration.gameObject.SetActive(false);
        }
        /// <summary>
        /// 开始对话
        /// </summary>
        public void StartDialogue(TextAsset textAsset, DialogRoleData roleData, Sprite[] _illustrations)
        {
            this.roleData = roleData;
            TextContent = textAsset;
            illustrations = _illustrations;

            dialoguePanel.SetActive(true);
            illustration.gameObject.SetActive(false);
            NextButton.SetActive(false);
            dialogueText.text = "";
            isFull = false;
            sentences.Clear();

            var dialog = TextContent.text.Split('\n');
            foreach (var sentence in dialog)
            {
                sentences.Enqueue(sentence);
            }
            sentenceCount = sentences.Count;
            index = 0;
            if (sentenceCount > 0)
            {
                isDialoging = true;
                DisplayNextSentence();
            }
        }
        /// <summary>
        /// 显示下一句话
        /// </summary>
        public void DisplayNextSentence()
        {
            isFull = false;
            NextButton.SetActive(false);
            if (index == sentenceCount)
            {
                EndDialogue();
                return;
            }

            string sentence = sentences.Dequeue();
            string[] keys = sentence.Split(':');
            //角色信息
            string roleInfo = keys[0];
            if (roleInfo[0] == 'A')
            {
                RoleName.text = roleData.RoleNames[0];
                Role.sprite = roleData.Role1Images[roleInfo[1] - '0'];
            }
            else
            {
                RoleName.text = roleData.RoleNames[1];
                Role.sprite = roleData.Role2Images[roleInfo[1] - '0'];
            }
            //显示插图
            if (keys.Length > 2)
            {
                illustration.gameObject.SetActive(true);
                illustration.sprite = illustrations[keys[2][0] - '0'];
            }
            else
            {
                illustration.gameObject.SetActive(false);
            }
            //对话内容
            string str = keys[1];
            StartCoroutine(TypeText(dialogueText, str, 0.05f));
            index++;
        }
        /// <summary>
        /// 打字机效果
        /// </summary>
        /// <param name="delay">打字间隔</param>
        /// <returns></returns>
        IEnumerator TypeText(Text _text, string str, float delay)
        {
            int i = 0;
            while (i < str.Length)
            {
                if (isFull)
                {
                    _text.text = str;
                    i = str.Length;
                    NextButton.SetActive(true);
                }
                else
                {
                    _text.text = str.Substring(0, ++i);
                    if (i == str.Length)
                    {
                        NextButton.SetActive(true);
                    }
                    yield return new WaitForSeconds(delay);
                }
            }

        }
        /// <summary>
        /// 结束对话
        /// </summary>
        void EndDialogue()
        {
            isDialoging = false;
            dialoguePanel.SetActive(false);
        }
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (!NextButton.activeSelf)
                    isFull = true;
                else
                {
                    DisplayNextSentence();
                }
            }
        }
    }
}

