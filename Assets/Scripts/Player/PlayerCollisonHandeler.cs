
using UnityEngine;

public class PlayerCollisonHandeler : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float collisonCooldown = 1f;
    [SerializeField] float adjustChangeMoveSpeedAmount = -2f;

    const string hitString = "Hit";
    float cooldowntimer = 0f;

    LevelGenerator levelGenerator;

    void Start()
    {
        levelGenerator = FindFirstObjectByType<LevelGenerator>();
    }

    void Update()
    {
        cooldowntimer += Time.deltaTime;
    }

    void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Obstacle")) return;

        if (cooldowntimer < collisonCooldown) return;

        levelGenerator.ChangeChunkMoveSpeed(adjustChangeMoveSpeedAmount);
        animator.SetTrigger(hitString);
        cooldowntimer = 0f;
    }
}
