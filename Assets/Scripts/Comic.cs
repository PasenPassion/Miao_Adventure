using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Comic : MonoBehaviour
{
    public void ClickClose()
    {
        AnimatorStateInfo stateInfo = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime>0.95f && stateInfo.IsName("appear"))
        {
            gameObject.SetActive(false);
        }
    }
}
