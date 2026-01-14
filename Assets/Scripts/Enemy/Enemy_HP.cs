using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Enemy_HP : MonoBehaviour
{
    [SerializeField]
    int maxHP;
    public int hp;

    [SerializeField]
    GameObject explosionPrefab;

    [SerializeField]
    float explosionTimer;
    [SerializeField]
    bool isExplode = false;

    // Start is called before the first frame update
    void Start()
    {
        if (maxHP <= 0 && hp > 0) maxHP = hp;
    }

    // Update is called once per frame
    void Update()
    {
        if (isExplode)
        {
            explosionTimer -= Time.deltaTime;
            if (explosionTimer <= 0)
            {
                var obj = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                obj.transform.localScale = transform.localScale;
                VibrateGamepad(1, .5f, 1);
                Destroy(gameObject);
            }
        }
    }

    IEnumerator VibrateGamepad(float lowFrequency, float highFrequency, float duration)
    {
        if (Gamepad.current != null)
        {
            Gamepad.current.SetMotorSpeeds(lowFrequency, highFrequency);
            yield return new WaitForSeconds(duration);
            Gamepad.current.SetMotorSpeeds(0, 0); 
        }
    }

    public void Damage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            hp = 0;
            isExplode = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isExplode) return;
        if (collision.CompareTag("Player"))
        {
            if (PlayerStatus.playerAnimStatus != PlayerAnimStatus.Spin)
            {
                PlayerStatus.playerNowHP -= 1;
                collision.GetComponent<PlayerController>().ChangeAnimStatus(PlayerAnimStatus.KnockBack);
                isExplode = true;
            }
            else
            {
                Damage(1);
            }
        }
        else
        {
            HangerCheck hg = collision.GetComponent<HangerCheck>();
            if (hg != null)
            {
                isExplode = true;
            }
        }
    }
}
