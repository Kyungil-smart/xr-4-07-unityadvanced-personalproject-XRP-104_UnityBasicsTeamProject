using System;
using System.Collections;
using UnityEngine;

public class Monster : MonoBehaviour,IDamagable
{
    [SerializeField] private float _mobMoveSpeed;
    [SerializeField] private float _monsterDamage;
    [SerializeField] private float _detectRange;
    [SerializeField] private GameObject _player;
    [SerializeField] private float _hp;
    private BaseRoom _room;
    private Rigidbody2D _rb;
    private MonsterManager _monsterManager;
    private bool isGetDamage;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _monsterManager = FindFirstObjectByType<MonsterManager>();
        _player = GameObject.FindGameObjectWithTag("Player");
    }

    private void FixedUpdate()
    {
        if (_player == null) return;
        
        float distance = Vector2.Distance(transform.position, _player.transform.position);

        if (distance <= _detectRange)
        {
            Vector2 direction = (_player.transform.position - transform.position).normalized;

            RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, distance, LayerMask.GetMask("Wall"));

            if (hit.collider == null)
            {
                _rb.linearVelocity = direction * _mobMoveSpeed;
            }

            else
            {
                Debug.Log("벽 감지");
            }
        }
        else _rb.linearVelocity = Vector2.zero;
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isGetDamage)
        {
            StartCoroutine(DamageCoroutine(other));
        }

    }

    public void SetRoom(BaseRoom room)
    {
        _room = room;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _detectRange);
    }

    public void TakeDamage(float damage)
    {
        _hp -= damage;
        Die();
    }

    void Die()
    {
        if (_hp <= 0)
        {
            MonsterManager.Instance.CheckLeftMonster(_room, gameObject);
            gameObject.SetActive(false);
        }
        else return;
    }

    IEnumerator DamageCoroutine(Collider2D player)
    {
        isGetDamage = true;
        IDamagable damagable = player.gameObject.GetComponent<IDamagable>();
        if(damagable != null) damagable.TakeDamage(_monsterDamage);
        yield return new WaitForSeconds(1.5f);
        isGetDamage = false;
    }
}
