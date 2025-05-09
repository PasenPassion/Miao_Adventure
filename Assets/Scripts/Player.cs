using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Daisy.Toolkit.DialogSystem;
public class Player : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;
    Vector3 targetPos;
    bool facingRight = true;
    public GameObject comic;
    void Awake()
    {
        targetPos = transform.position;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !Dialog.Instance.isDialoging && !comic.activeSelf)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Debug.Log(mousePos);
            if (mousePos.x > -9f && mousePos.x < 9f)
            {
                targetPos = new Vector3(mousePos.x, transform.position.y, transform.position.z);

            }

            //transform.DOMove(new Vector3(mousePos.x, transform.position.y, transform.position.z),1f);
        }
        if (targetPos != transform.position)
        {
            Vector3 dir = targetPos - transform.position;
            //左右翻转
            if (dir.x > 0 && facingRight == false)
            {
                GetComponent<SpriteRenderer>().flipX = false;
                facingRight = true;
            }
            else if (dir.x < 0 && facingRight == true)
            {
                GetComponent<SpriteRenderer>().flipX = true;
                facingRight = false;
            }
            transform.position += dir.normalized * speed * Time.deltaTime;
            //自动校正
            if (Mathf.Abs(targetPos.x - transform.position.x) < 0.1f)
            {
                transform.position = targetPos;
            }
        }
    }
}
