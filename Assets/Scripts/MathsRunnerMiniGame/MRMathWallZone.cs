using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MRMathWallZone : MonoBehaviour
{
    private MRMathWall wall;
    private bool isCorrectAnswer;

    public void Init(MRMathWall owner, bool isCorrect)
    {
        wall = owner;
        isCorrectAnswer = isCorrect;
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (wall == null) return;
        if (other.GetComponentInParent<MRRunnerPlayer>() == null) return;

        wall.NotifyWallTriggered(isCorrectAnswer);
    }
}