using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EdgeLine : MonoBehaviour
{
    public bool stay = true; //動いていない状態か
    public bool punch = false;
    public bool reflectCheck = false;
    public GameObject StartPos; //伸びはじめの起点の位置
    public float speed = 4.0f; //伸びていくスピード（使わないかも？）
    public float backSpeed = 20.0f; //戻るスピード（使わないかも？）
    private float intervalTime = 0.3f;
    private float intervalTimeCounter = 0.0f;
    public float arriveThreshold = 0.1f; // 誤差吸収用。元の位置との距離がこの値以下になれば、戻ったことにする。
    Rigidbody2D rbody;

    // Start is called before the first frame update
    void Start()
    {
        rbody = this.GetComponent<Rigidbody2D>();
        reflectCheck = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (stay)
        {
            this.transform.position = StartPos.transform.position;
            rbody.velocity = Vector2.zero;
            // マウスの方向へ向きを追随させる
            //var pos = Camera.main.WorldToScreenPoint(this.transform.localPosition);
            //var rotation = Quaternion.LookRotation(Vector3.forward, Input.mousePosition - pos);
            //transform.localRotation = rotation;
            transform.localRotation = StartPos.transform.rotation;
        }
        else if(punch)
        {
            rbody.velocity = transform.up * speed; //移動の反映
        }
        else
        {
            rbody.velocity = -transform.up * backSpeed;
        }

        if (intervalTimeCounter > 0)
        {
            intervalTimeCounter -= Time.deltaTime;
        }
        //キー入力による状態の反映
        //if (Input.GetMouseButtonDown(0))
        //{
        //    tongueFlag = true;
        //    backFlag = false;
        //}
        //else if (Input.GetMouseButtonUp(0))
        //{
        //    tongueFlag = false;
        //    backFlag = true;
        //}


    }

    public void MovePunch(bool forward)
    {
        if (forward) //伸ばしていいく場合
        {
            stay = false;
            punch = true;
        }
        else //縮める場合
        {
            punch = false;
            stay = false;
        }
            
    }


    //起点へ縮み切っているとき、伸ばしていないときに呼び出す初期化関数
    public void ResetState()
    {
        stay = true;
        //Debug.Log("定位置へ");
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("なんか感知！");
        if (collision.gameObject.tag == "Wall" && punch)
        {
            Debug.Log("壁感知！");
            transform.up = Vector2.Reflect(transform.up, collision.contacts[0].normal).normalized;
            intervalTimeCounter = intervalTime;
            reflectCheck = true;
        }
    }

}
