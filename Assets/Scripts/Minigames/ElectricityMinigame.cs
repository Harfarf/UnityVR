using TMPro;
using UnityEngine;

public class ElectricityMinigame : MonoBehaviour, IMinigame
{
    [SerializeField] GameObject[] allWires;
    [SerializeField] GameObject[] hoopParts;
    [SerializeField] TextMeshPro scoreText;
    [SerializeField] Transform rightController;
    [SerializeField] Transform startZone;
    [SerializeField] Transform endZone;
    [SerializeField] AudioSource sparkSFX;
    [SerializeField] Transform hoop;

    Transform hoopStandParent;
    Vector3 hoopStandPosition;
    Quaternion hoopStandRotation;
    PlayerController player;
    int lives = 3;
    float runTime;
    float nextHitTime;
    bool runStarted;
    bool gameEnded;
    bool isMinigameActive;

    void Start()
    {
        SetupMinigame();
        player = FindFirstObjectByType<PlayerController>();
        hoopStandParent = hoop.parent;
        hoopStandPosition = hoop.localPosition;
        hoopStandRotation = hoop.localRotation;

        foreach (GameObject part in hoopParts)
        {
            part.GetComponent<Collider>().isTrigger = true;
        }
    }

    void Update()
    {
        if (!isMinigameActive || gameEnded) return;

        Vector3 hoopCenter = Vector3.zero;
        foreach (GameObject part in hoopParts)
        {
            hoopCenter += part.transform.position;
        }
        hoopCenter /= hoopParts.Length;

        if (!runStarted)
        {
            scoreText.text = "3 Lives";
            if (Vector3.Distance(hoopCenter, startZone.position) > 0.2f) return;

            runStarted = true;
            lives = 3;
            runTime = 0f;
            nextHitTime = 0f;
            return;
        }

        runTime += Time.deltaTime;
        float distance = CheckDistanceWithWires(hoopCenter);

        if (distance <= 0.001f && Time.time >= nextHitTime)
        {
            lives--;
            nextHitTime = Time.time + 1f;
            InputManager.Instance.LongVibration();
            sparkSFX.Play();
            if (lives <= 0)
            {
                EndGame(false);
                return;
            }
        }
        else if (distance < 0.02f)
        {
            InputManager.Instance.TriggerVibration(0.6f * (1f - distance / 0.02f));
        }

        scoreText.text = lives + " Lives\n" + runTime.ToString("0.0") + "s";

        if (Vector3.Distance(hoopCenter, endZone.position) <= 0.2f) EndGame(true);
    }

    float CheckDistanceWithWires(Vector3 hoopCenter)
    {
        float min = float.MaxValue;
        Collider[] nearby = Physics.OverlapSphere(hoopCenter, 0.1f);

        foreach (GameObject part in hoopParts)
        {
            Collider side = part.GetComponent<Collider>();
            foreach (Collider segment in nearby)
            {
                bool isWire = false;
                foreach (GameObject wire in allWires)
                {
                    if (segment.gameObject == wire) isWire = true;
                }
                if (!isWire) continue;

                //We aproximate distance with ClosestPoint
                Vector3 wirePoint = segment.ClosestPoint(side.transform.position);
                Vector3 sidePoint = side.ClosestPoint(wirePoint);
                wirePoint = segment.ClosestPoint(sidePoint);
                float distance = Vector3.Distance(sidePoint, wirePoint);
                if (distance < min) min = distance;
            }
        }

        return min;
    }

    void EndGame(bool finished)
    {
        gameEnded = true;
        isMinigameActive = false;
        player.OnMinigameFinishedSFX();
        ParentUnparentHoopToHand(false);

        int tickets = finished ? lives : 0;
        if (finished) scoreText.text = "Finish\n" + runTime.ToString("0.0") + " secs\n" + lives + " Lives\n" + tickets + " Tickets";
        else scoreText.text = "Game Over\n0 Tickets";

        if (tickets <= 0) return;

        player.GiveTickets(tickets);
    }

    void ParentUnparentHoopToHand(bool held)
    {
        if (held)
        {
            hoop.SetParent(rightController, false);
            hoop.localPosition = new Vector3(0f, 0f, 0.28f);
            hoop.localRotation = Quaternion.Euler(0f, 180f, 90f);
        }
        else
        {
            hoop.SetParent(hoopStandParent, false);
            hoop.localPosition = hoopStandPosition;
            hoop.localRotation = hoopStandRotation;
        }
    }

    #region IMinigame
    public void SetupMinigame()
    {
        lives = 3;
        runTime = 0f;
        runStarted = false;
        gameEnded = false;
        isMinigameActive = false;
        scoreText.text = "";
    }

    public void ResetMinigame()
    {
        lives = 3;
        runTime = 0f;
        runStarted = false;
        gameEnded = false;
        nextHitTime = 0f;
        isMinigameActive = true;
        ParentUnparentHoopToHand(true);
        scoreText.text = "3 Lives";
    }
    #endregion
}
