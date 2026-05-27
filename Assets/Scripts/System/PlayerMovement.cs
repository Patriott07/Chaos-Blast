using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    List<float> YPos = new List<float> { 2.4f, 1.65f, 0.85f };
    public static PlayerMovement Instance;
    SpriteRenderer sp;
    bool isMove;

    void Awake()
    {
        Instance = this;
        sp = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        // StartMove();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartMove();
        }
    }
    public void StartMove()
    {
        if (isMove) return;
        isMove = true;
        transform.DOKill();
        RandMove();
    }

    void RandMove()
    {
        int rand = Random.Range(1, 100);
        if (rand <= 50)
        {
        AudioManager.Instance.walk.UnPause();
            transform.position = new Vector2(3f, YPos[0]);
            sp.flipX = false;
            transform.DOMoveX(-3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                transform.position = new Vector2(transform.position.x, YPos[1]);
                sp.flipX = true;
                transform.DOMoveX(3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
                {

                    transform.position = new Vector2(transform.position.x, YPos[2]);
                    sp.flipX = false;
                    transform.DOMoveX(-3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
                    {
                        isMove = false;
                        AudioManager.Instance.walk.Pause();

                    }).SetDelay(0.5f);

                }).SetDelay(0.5f);

            }).SetDelay(0.5f);
        }
        else
        {
            AudioManager.Instance.walk.UnPause();
            transform.position = new Vector2(-3f, YPos[0]);
            sp.flipX = true;
            transform.DOMoveX(3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
            {
                transform.position = new Vector2(transform.position.x, YPos[1]);
                sp.flipX = false;
                transform.DOMoveX(-3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
                {

                    transform.position = new Vector2(transform.position.x, YPos[2]);
                    sp.flipX = true;
                    transform.DOMoveX(3f, 2.5f).SetEase(Ease.Linear).OnComplete(() =>
                    {
                        isMove = false;
                        AudioManager.Instance.walk.Pause();

                    }).SetDelay(0.5f);

                }).SetDelay(0.5f);
            }).SetDelay(0.5f);
        }
    }
}
