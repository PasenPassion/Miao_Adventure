using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public enum EmbroideryType
{
    Butterfly,
    Flower,
    Dragon,
    Fish,
    Bird,
    Sun,
    Water
}
public enum GameStatus
{
    Start,
    ChooseEmbroidery,
    QTE,
    ChooseDialogue,
    End
}
public class PeddleGame : MonoBehaviour
{
    [Header("已经完成的轮次")]
    [SerializeField] private int round;//根据轮次增加难度
    public Text roundText;
    [Header("需要完成的轮次")]
    public int totalRound = 8;
    [Header("游戏总时长")]
    public float totalDuration = 120f;
    public Text timeText;
    float timer = 0f;
    GameStatus gameStatus = GameStatus.Start;
    [Header("游戏不同阶段界面")]
    public Transform gameCanvas;
    public GameObject StartPanel;
    public GameObject chooseEmbroideryPanel;
    public GameObject QTE_panel;
    public GameObject dialoguePanel;
    public GameObject EndPanel;

    [Header("-------------------------------")]
    #region 绣片相关属性
    [Header("绣片相关设置")]
    public Transform embroideriesParent;
    [Header("正确绣片")]
    public List<SpriteRenderer> properEmbroideries;
    [Tooltip("是否已经生成待选绣片")]
    bool haveEmbroidery = false;
    [Header("是否正在点击某个绣片")]
    public bool isClickEmbroidery = false;
    public bool isIdentifyEmbroidery = false;
    [Header("确认绣片按钮")]
    public Button identifyButton;
    EmbroideryType currentEmbroideryType = EmbroideryType.Butterfly;
    [Header("生成绣片区域的左下、右上边界点")]
    public Transform[] spawnBounds;
    public int minEmbroideryCount = 3;
    public int maxEmbroideryCount = 6;
    [Header("绣片的尺寸范围")]
    public Vector2 minMaxEmbroiderySize = new Vector2(0.5f, 1.5f);
    public Ease easeType = Ease.Linear;
    public float shakeStrength = 0.01f;

    [Header("正确绣片的数量")]
    public int properEmbroideryCount = 2;
    [Header("正确绣片的图案")]
    public List<EmbroideryType> properEmbroideryTypes = new List<EmbroideryType>();
    [Tooltip("所有绣片的编号")]
    List<int> EmbroideryIndexs = new List<int>();
    #endregion

    [Header("-------------------------------")]
    #region QTE相关属性
    [Header("QTE相关设置")]
    public Image QTE_progress_image;
    [Header("QTE进度(1-100)")]
    public float QTE_progress = 0f;
    [Header("每隔 decreaseInterval s降低 decreaseSpeed %的QTE进度")]
    //每隔0.5s降低2%的QTE进度
    public float decreaseSpeed = 2f;
    public float decreaseInterval = 0.5f;
    [Header("判断连点的间隔")]
    public float clickInterval = 0.2f;
    float lastClickTime = 0f;
    [Header("连点成功QTE进度增加 increaseSpeed %")]
    public float increaseSpeed = 1f;
    #endregion

    [Header("-------------------------------")]
    #region 对话相关属性
    [Header("对话相关设置")]
    [Header("对话触发次数")]
    public int TotalDialogCount = 3;
    int currentDialogCount = 0;
    public List<Vector2> trigger_Dialog_progress_range = new List<Vector2>();
    public List<float> trigger_Dialog_progress = new();
    [Tooltip("是否已经确认触发对话的进度")]
    bool haveTriggerDialogProgress = false;
    bool haveDialogue = false;
    public float addQTE_progress = 20f;
    #endregion
    void Start()
    {
        for (int i = 0; i < embroideriesParent.childCount; i++)
        {
            EmbroideryIndexs.Add(i);
            var embroidery = embroideriesParent.GetChild(i).GetComponent<Embroidery>();
            embroidery.gameController = this;
            embroidery.type = (EmbroideryType)i;
        }
        //设定正确绣片的类型
        var tempEmbroideryIndexs = new List<int>(EmbroideryIndexs);
        for (int i = 0; i < properEmbroideryCount; i++)
        {
            int index = Random.Range(0, tempEmbroideryIndexs.Count);
            //正确绣片的编号
            int properEmbroideryIndex = tempEmbroideryIndexs[index];
            var sp = embroideriesParent.GetChild(properEmbroideryIndex).GetComponent<SpriteRenderer>();
            //TODO:这里应该改成正确的图案
            properEmbroideries[i].color = sp.color;
            properEmbroideryTypes.Add((EmbroideryType)properEmbroideryIndex);
            tempEmbroideryIndexs.RemoveAt(index);
        }
        tempEmbroideryIndexs.Clear();
        timeText.gameObject.SetActive(false);
        roundText.gameObject.SetActive(false);

    }

    void Update()
    {
        timeText.text = "剩余时间：" + (totalDuration - timer).ToString("F0") + "s";
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    spawnRandomEmbroideries();
        //}
        //时间到则游戏结束
        if (gameStatus != GameStatus.End)
        {
            timer += Time.deltaTime;
            if (timer >= totalDuration)
            {
                gameStatus = GameStatus.End;
                changeStatus(EndPanel);
            }
        }
        //多阶段切换
        if (gameStatus == GameStatus.ChooseEmbroidery)
        {
            if (!isClickEmbroidery)
                identifyButton.interactable = false;
            else
                identifyButton.interactable = true;

            if (!haveEmbroidery)
                spawnRandomEmbroideries();

            else if (isClickEmbroidery && isIdentifyEmbroidery)
            {
                if (properEmbroideryTypes.Contains(currentEmbroideryType))
                {
                    QTE_progress = 0f;
                    haveTriggerDialogProgress = false;
                    currentDialogCount = 0;
                    gameStatus = GameStatus.QTE;
                    changeStatus(QTE_panel);
                }
                else
                {
                    //选择错误绣片，重置开始下一轮
                    resetEmbroidery();
                }
            }
        }
        else if (gameStatus == GameStatus.QTE)
        {
            //确认触发对话的进度
            if (!haveTriggerDialogProgress)
            {
                haveTriggerDialogProgress = true;
                trigger_Dialog_progress.Clear();
                for (int i = 0; i < TotalDialogCount; i++)
                {
                    float trigger_progress = Random.Range(trigger_Dialog_progress_range[i].x, trigger_Dialog_progress_range[i].y);
                    trigger_Dialog_progress.Add(trigger_progress);
                }
            }

            //连点成功QTE进度增加
            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (Time.time - lastClickTime <= clickInterval)
                {
                    QTE_progress += increaseSpeed;
                    Debug.Log("连点成功QTE进度增加");
                }
                lastClickTime = Time.time;
            }
            //QTE进度随时间减少
            QTE_progress -= Time.deltaTime / decreaseInterval * decreaseSpeed;

            //触发对话
            for (int i = 0; i < TotalDialogCount; i++)
            {
                if (QTE_progress >= trigger_Dialog_progress[i] && currentDialogCount == i)
                {
                    currentDialogCount++;
                    haveDialogue = false;
                    gameStatus = GameStatus.ChooseDialogue;
                    changeStatus(dialoguePanel);
                }
            }
            if (QTE_progress < 0f)
                QTE_progress = 0f;
            else if (QTE_progress >= 100f)
            {
                round++;
                roundText.text = "已完成轮次：" + round.ToString() + "/" + totalRound.ToString();
                if (round >= totalRound)
                {
                    //完成目标游戏结束
                    gameStatus = GameStatus.End;
                    changeStatus(EndPanel);
                }
                else
                {
                    QTE_progress = 0f;
                    resetEmbroidery();
                    gameStatus = GameStatus.ChooseEmbroidery;
                    changeStatus(chooseEmbroideryPanel);

                }
            }
            QTE_progress_image.fillAmount = QTE_progress / 100f;

        }
        else if (gameStatus == GameStatus.ChooseDialogue)
        {
            if (!haveDialogue)
            {
                haveDialogue = true;
                int ran = Random.Range(1, 3);
                var textContent = Resources.Load("Dialog/QTE_Options/" + ran.ToString()) as TextAsset;
                var options = dialoguePanel.GetComponent<DialogOptions>();
                options.gameController = this;
                options.setContent(textContent);
            }
        }
    }
    void resetEmbroidery()
    {
        haveEmbroidery = false;
        isClickEmbroidery = false;
        isIdentifyEmbroidery = false;
    }
    //生成随机绣片
    void spawnRandomEmbroideries()
    {
        haveEmbroidery = true;
        //先隐藏所有绣片
        foreach (Transform child in embroideriesParent)
        {
            child.gameObject.SetActive(false);

        }

        //需生成的绣片数量
        int count = Random.Range(minEmbroideryCount, maxEmbroideryCount + 1);
        //所有绣片的编号
        var tempEmbroideryIndexs = new List<int>(EmbroideryIndexs);

        //获取子区域的行列数和区域大小
        //CeilToInt()函数返回大于或等于指定数字的最小整数，即向上取整
        //FloorToInt()函数返回小于或等于指定数字的最大整数，即向下取整
        int rows = Mathf.CeilToInt(Mathf.Sqrt(count));
        int cols = Mathf.CeilToInt((float)count / rows);

        float subAreaWidth = (spawnBounds[1].position.x - spawnBounds[0].position.x) / cols;
        float subAreaHeight = (spawnBounds[1].position.y - spawnBounds[0].position.y) / rows;

        //随机获取一个正确绣片的编号
        int properEmbroideryIndex = (int)properEmbroideryTypes[Random.Range(0, properEmbroideryTypes.Count)];
        //正确绣片是界面里第几个绣片
        int properPos = Random.Range(0, count);
        //提前将所有正确绣片的编号从List中移除，避免重复
        foreach (int index in properEmbroideryTypes)
        {
            tempEmbroideryIndexs.Remove(index);
        }

        //生成绣片
        for (int i = 0; i < count; i++)
        {
            Transform embroidery = null;
            int index = 0;
            if (i == properPos)
            {
                embroidery = embroideriesParent.GetChild(properEmbroideryIndex);
            }
            else
            {
                //随机选择List中的一个索引位置
                index = Random.Range(0, tempEmbroideryIndexs.Count);
                //根据该索引对应的编号选定绣片
                embroidery = embroideriesParent.GetChild(tempEmbroideryIndexs[index]);
            }
            int col = i % cols;
            int row = i / cols;
            //在子区域内随机生成位置
            Vector2 subAreaMin = new Vector2(spawnBounds[0].position.x + col * subAreaWidth, spawnBounds[0].position.y + row * subAreaHeight);
            Vector2 subAreaMax = new Vector2(subAreaMin.x + subAreaWidth, subAreaMin.y + subAreaHeight);
            Vector2 pos = new Vector2(Random.Range(subAreaMin.x, subAreaMax.x), Random.Range(subAreaMin.y, subAreaMax.y));
            //根据子区域大小适当调整绣片的大小
            float scaleFactor = Mathf.Min(subAreaWidth, subAreaHeight) * 0.5f;//比例因子
            float currentScale = Random.Range(minMaxEmbroiderySize.x, minMaxEmbroiderySize.y) * scaleFactor;
            embroidery.localScale = new Vector3(currentScale, currentScale, 1);

            float angle = Random.Range(60f, 90f);
            embroidery.GetComponent<Embroidery>().resetParams(shakeStrength, angle, easeType);
            embroidery.gameObject.SetActive(true);

            //继续排列其他绣片
            if (i != properPos)
                tempEmbroideryIndexs.RemoveAt(index);
        }
        tempEmbroideryIndexs.Clear();
    }
    //点击某个绣片后
    public void clickedEmbroidery(EmbroideryType type)
    {
        isClickEmbroidery = true;
        currentEmbroideryType = type;
        for (int i = 0; i < embroideriesParent.childCount; i++)
        {
            var embroidery = embroideriesParent.GetChild(i).GetComponent<Embroidery>();
            if (embroidery.type != type)
            {
                embroidery.DontSelect();
            }
        }
    }
    //从开始界面进入游戏
    public void EnterChooseEmbroidery()
    {
        gameStatus = GameStatus.ChooseEmbroidery;
        changeStatus(chooseEmbroideryPanel);
        roundText.text = "已完成轮次：" + round.ToString() + "/" + totalRound.ToString();
        timeText.gameObject.SetActive(true);
        roundText.gameObject.SetActive(true);
    }
    /// <summary>
    /// 确认选择的绣片
    /// </summary>
    public void idetifyEmbroidery()
    {
        isIdentifyEmbroidery = true;
    }
    void changeStatus(GameObject status)
    {
        foreach (Transform child in gameCanvas)
        {
            child.gameObject.SetActive(false);
        }
        status.SetActive(true);
    }
    /// <summary>
    /// 做出对话选择
    /// </summary>
    /// <param name="isTrue"></param>
    public void makeChoice(bool isTrue)
    {
        if (isTrue)
        {
            QTE_progress += addQTE_progress;
        }
        gameStatus = GameStatus.QTE;
        changeStatus(QTE_panel);
    }
}
