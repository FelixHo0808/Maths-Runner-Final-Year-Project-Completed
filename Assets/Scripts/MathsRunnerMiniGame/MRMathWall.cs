using UnityEngine;
using TMPro;

public class MRMathWall : MonoBehaviour
{
    private bool consumed;

    public void BuildWall(float laneWidth, int laneCount, float zPos, int[] answers, int correctValue)
    {
        consumed = false;
        transform.position = new Vector3(0f, 0f, zPos);
        float half = (laneCount - 1) * 0.5f;

        bool[] isHighWall = new bool[laneCount];
        int numHighWalls = Random.Range(1, laneCount);

        for (int i = 0; i < laneCount; i++) isHighWall[i] = (i < numHighWalls);

        for (int i = 0; i < laneCount; i++)
        {
            int r = Random.Range(i, laneCount);
            bool temp = isHighWall[i];
            isHighWall[i] = isHighWall[r];
            isHighWall[r] = temp;
        }

        for (int i = 0; i < laneCount; i++)
        {
            float x = (i - half) * laneWidth;
            bool isCorrectGate = (answers[i] == correctValue);
            bool high = isHighWall[i];

            // 1. Create the Solid Obstacle
            var solidObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            solidObj.name = "SolidWall_Lane" + i;
            solidObj.transform.SetParent(transform, false);
            solidObj.AddComponent<MRObstacle>();

            if (high)
            {
                solidObj.transform.localPosition = new Vector3(x, 2.2f, 0f);
                solidObj.transform.localScale = new Vector3(laneWidth * 0.95f, 1.2f, 0.5f);
            }
            else
            {
                solidObj.transform.localPosition = new Vector3(x, 0.5f, 0f);
                solidObj.transform.localScale = new Vector3(laneWidth * 0.95f, 1.0f, 0.5f);
            }

            // 2. Create the Success Trigger BEHIND the wall
            var triggerObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            triggerObj.name = "Trigger_Lane" + i;
            triggerObj.transform.SetParent(transform, false);
            triggerObj.transform.localPosition = new Vector3(x, 1.5f, 0.5f);
            triggerObj.transform.localScale = new Vector3(laneWidth * 0.95f, 4.0f, 1.0f);
            var col = triggerObj.GetComponent<Collider>();
            col.isTrigger = true;
            triggerObj.GetComponent<Renderer>().enabled = false;

            var zone = triggerObj.AddComponent<MRMathWallZone>();
            zone.Init(this, isCorrectGate);

            // 3. Create 3D Text
            var textObj = new GameObject("MathText_" + answers[i]);
            textObj.transform.SetParent(transform, false);
            textObj.transform.localPosition = solidObj.transform.localPosition + new Vector3(0, 0, -0.26f);

            var tm = textObj.AddComponent<TextMeshPro>();
            tm.text = answers[i].ToString();
            tm.fontSize = 15;
            tm.alignment = TextAlignmentOptions.Center;
            tm.fontStyle = FontStyles.Bold;
            // FIXED: Set text to solid Black so it is perfectly readable!
            tm.color = Color.black;
            tm.rectTransform.sizeDelta = new Vector2(4, 2);
        }
    }

    public void NotifyWallTriggered(bool isCorrect)
    {
        if (consumed) return;
        consumed = true;
        MRMiniGameManager.Instance?.OnPassedGate(isCorrect);
        Destroy(gameObject);
    }
}