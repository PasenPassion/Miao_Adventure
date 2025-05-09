using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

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
        public GameObject dialoguePanel;
        [SerializeField] private GameObject NextButton;
        [SerializeField] private Transform illustrationPanel;
        [Header("RoleInfo")]
        [SerializeField] private Image RoleImage;
        [SerializeField] private Text RoleName;
        [SerializeField] private Transform OptionPanel;
        public DialogRoleData roleData;
        [Header("文本内容")]
        public TextAsset TextContent;
        [Tooltip("插画内容")]
        Sprite[] illustrations;
        private Queue<string> sentences = new Queue<string>();
        string sentence;//当前句子
        [Header("-----------------")]
        int sentenceCount = 0;
        [Header("第几句话")]
        public int index = 0;
        bool isFull = false;
        bool haveOptions = false;

        TriggerEvent triggerEvent;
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
            illustrationPanel.gameObject.SetActive(false);
        }
        private void Init()
        {
            dialoguePanel.SetActive(true);
            //重置角色信息
            RoleName.text = "";
            RoleImage.gameObject.SetActive(false);
            //特殊功能
            illustrationPanel.gameObject.SetActive(false);
            OptionPanel.gameObject.SetActive(false);
            //重置语句进度
            dialogueText.text = "";
            haveOptions = false;
            foreach (Transform child in OptionPanel)
            {
                child.gameObject.SetActive(false);
            }

            isFull = false;
            NextButton.SetActive(false);
        }
        /// <summary>
        /// 开始对话
        /// </summary>
        public void StartDialogue(TextAsset textAsset, DialogRoleData roleData, Sprite[] _illustrations, TriggerEvent _triggerEvent)
        {
            this.roleData = roleData;
            TextContent = textAsset;
            illustrations = _illustrations;
            triggerEvent = _triggerEvent;

            Init();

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
            Init();
            if (index == sentenceCount)
            {
                EndDialogue();
                return;
            }

            sentence = sentences.Dequeue();
            string[] keys = sentence.Split(':');
            //角色信息
            string type = keys[0];
            if (type[0] >= 'A' && type[0] <= 'G')
            {
                RoleName.text = roleData.RoleNames[type[0] - 'A'];
                RoleImage.gameObject.SetActive(true);
                RoleImage.sprite = roleData.Role1Images[type[1] - '0'];
            }
            else if (type[0] == 'P')//旁白
            {

            }
            else if (type[0] == 'I')//插图
            {
                illustrationPanel.gameObject.SetActive(true);

                var illustration = illustrationPanel.GetChild(0).GetComponent<Image>();
                //插画编号
                var id = keys[1][0];
                illustration.sprite = illustrations[id - '0'];
                illustration.color = new Color(1, 1, 1, 0);
                illustration.DOFade(1, 1f);

                dialoguePanel.GetComponent<Image>().DOFade(0, 0.5f).OnComplete(() =>
                {
                    dialoguePanel.SetActive(false);
                });
            }

            if (keys.Length > 2)
            {
                haveOptions = true;
            }

            //对话内容
            if (type[0] != 'I')
            {
                string str = keys[1];
                StartCoroutine(TypeText(dialogueText, str, 0.05f));
            }

            index++;
        }
        /// <summary>
        /// 显示选项
        /// </summary>
        void DisplayOptions()
        {
            //选项
            OptionPanel.gameObject.SetActive(true);
            string[] keys = sentence.Split(':');
            for (int i = 2; i < keys.Length; i++)
            {
                var optionObject = OptionPanel.GetChild(i - 2).gameObject;
                optionObject.SetActive(true);
                var option = optionObject.GetComponent<Button>();
                var optionText = keys[i].Split('|');
                option.GetComponentInChildren<Text>().text = optionText[0];

                option.onClick.AddListener(() =>
                {
                    EndDialogue();
                });

                if (optionText[1][0] >= '0' && optionText[1][0] <= '9')//触发下一段对话
                {
                    var id = optionText[1][0] - '0';
                    option.onClick.AddListener(() =>
                    {
                        triggerEvent.NextDialog(id);
                    });
                }
                else if (optionText[1][0] == 'G')
                {
                    option.onClick.AddListener(() =>
                    {
                        triggerEvent.EnterGame();
                    });
                }
            }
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
                    if (haveOptions)
                    {
                        DisplayOptions();
                    }
                    else
                        NextButton.SetActive(true);
                }
                else
                {
                    _text.text = str.Substring(0, ++i);
                    if (i == str.Length)
                    {
                        if (haveOptions)
                        {
                            DisplayOptions();
                        }
                        else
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

