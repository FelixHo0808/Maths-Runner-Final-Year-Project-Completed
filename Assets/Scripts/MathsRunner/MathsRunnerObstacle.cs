using UnityEngine;

public class MathsRunnerObstacle : MonoBehaviour
{
    public int Answer { get; private set; }
    public string QuestionText { get; private set; }

    private bool triggered;
    private Collider myCollider;

    private void Awake()
    {
        myCollider = GetComponent<Collider>();
        if (myCollider == null)
        {
            Debug.LogError($"{nameof(MathsRunnerObstacle)} requires a Collider.");
        }
    }

    public void Setup(int answer, string questionText)
    {
        Answer = answer;
        QuestionText = questionText;
        triggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;

        // We only care about the player.
        var player = other.GetComponentInParent<MathsRunnerPlayer>();
        if (player == null) return;

        triggered = true;
        var gm = MathsRunnerGameManager.Instance;
        if (gm != null)
            gm.OnObstacleHit(this);
    }
}

