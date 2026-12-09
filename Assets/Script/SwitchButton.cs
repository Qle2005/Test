
using System.Collections;
using UnityEngine;

public class SwitchButton : MonoBehaviour
{
    [SerializeField] float moveDistance = 2f;
    [SerializeField] float defaultMoveDuration = 1.5f;
    [SerializeField] float[] moveDurations; // Thời gian di chuyển riêng cho từng platform (giây)
    [SerializeField] GameObject[] platforms;

    private Vector3[] startPlatformPos;
    private Vector3[] targetPlatformPos;
    private Coroutine moveRoutine;

    void Start()
    {
        if (platforms == null || platforms.Length == 0) return;

        startPlatformPos = new Vector3[platforms.Length];
        targetPlatformPos = new Vector3[platforms.Length];

        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] == null) continue;

            startPlatformPos[i] = platforms[i].transform.localPosition;
            // Di chuyển dọc theo trục Z đúng bằng moveDistance
            targetPlatformPos[i] = startPlatformPos[i] + new Vector3(0f, 0f, moveDistance);
        }
    }

    public void HandleMovePlatform()
    {
        if (platforms == null || platforms.Length == 0) return;

        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
        }

        moveRoutine = StartCoroutine(MoveAllPlatformsRoutine());
    }

    private IEnumerator MoveAllPlatformsRoutine()
    {
        int activeCount = 0;

        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] == null) continue;

            float duration = GetDurationForIndex(i);
            StartCoroutine(MoveSinglePlatform(platforms[i].transform, startPlatformPos[i], targetPlatformPos[i], duration));
            activeCount++;
        }

        // Chờ đến khi platform chạy lâu nhất hoàn tất
        float maxDuration = 0f;
        for (int i = 0; i < platforms.Length; i++)
        {
            if (platforms[i] == null) continue;
            maxDuration = Mathf.Max(maxDuration, GetDurationForIndex(i));
        }

        if (activeCount > 0 && maxDuration > 0f)
        {
            yield return new WaitForSeconds(maxDuration);
        }

        moveRoutine = null;
    }

    private float GetDurationForIndex(int index)
    {
        if (moveDurations != null && index < moveDurations.Length && moveDurations[index] > 0f)
        {
            return moveDurations[index];
        }

        // Nếu không cấu hình riêng trong Inspector, tạo thời gian lệch nhau dựa theo index
        return Mathf.Max(0.1f, defaultMoveDuration + index * 0.5f);
    }

    private IEnumerator MoveSinglePlatform(Transform target, Vector3 fromPos, Vector3 toPos, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Dùng SmoothStep cho chuyển động mượt hơn; đổi thành t nếu muốn tốc độ tuyến tính đều
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            target.localPosition = Vector3.Lerp(fromPos, toPos, smoothT);
            yield return null;
        }

        // Đảm bảo chốt chính xác vị trí đích (cách vị trí đầu đúng moveDistance)
        target.localPosition = toPos;
    }
}