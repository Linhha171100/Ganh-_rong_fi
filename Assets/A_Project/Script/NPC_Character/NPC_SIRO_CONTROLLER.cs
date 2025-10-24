using UnityEngine;

public class NPCAnimationController : MonoBehaviour
{
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void StartTalking()
    {
        animator.SetTrigger("Talk"); // bật Talking
    }

    public void StopTalking()
    {
        animator.ResetTrigger("Talk"); // hủy trigger (quay về Idle nếu có transition)
    }

    public void SetTalking(bool talking)
    {
        animator.SetBool("isTalking", talking); // nếu dùng Bool
    }

    // Khi player va chạm thì NPC chuyển sang trạng thái Talk
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartTalking();
        }
    }

    // Nếu muốn NPC quay về trạng thái Idle khi player rời đi
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StopTalking();
        }
    }
}
