using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DollMover : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float arriveDistance = 0.1f;

    private Coroutine moveCo;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void MoveTo(Transform target, System.Action onArrived = null)
    {
        if (moveCo != null)
            StopCoroutine(moveCo);

        moveCo = StartCoroutine(MoveRoutine(target, onArrived));
    }

    private IEnumerator MoveRoutine(Transform target, System.Action onArrived)
    {
        SetRun(true);

        while (target != null &&
               Vector3.Distance(transform.position, target.position) > arriveDistance)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;
            transform.rotation = Quaternion.identity;
            yield return null;
        }

        if (target != null)
            transform.position = target.position;

        SetRun(false);

        onArrived?.Invoke();
    }

    private void SetRun(bool value)
    {
        if (animator != null)
            animator.SetBool("isRun", value);
    }


}
