using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float moveDistance = 2f;
    [SerializeField] private float openSpeed = 2f;

    private Vector3 closedLocalPos;
    private Vector3 targetLocalPos;
    private Coroutine moveRoutine;

    private void Start()
    {
        closedLocalPos = transform.localPosition;
    }

    public void HandleDoorOpen()
    {
        targetLocalPos = closedLocalPos + -(Vector3.forward * moveDistance);

        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
        }

        moveRoutine = StartCoroutine(OpenRoutine(targetLocalPos));
    }

    private IEnumerator OpenRoutine(Vector3 target)
    {
        while (Vector3.Distance(transform.localPosition, target) > 0.01f)
        {
            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                target,
                openSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localPosition = target;
        moveRoutine = null;
    }
}