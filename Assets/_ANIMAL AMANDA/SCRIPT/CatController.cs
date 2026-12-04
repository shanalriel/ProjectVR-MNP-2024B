using UnityEngine;
using UnityEngine.AI;

public class CatController : MonoBehaviour
{
    [Header("NavMesh & Rute Waypoint")]
    public NavMeshAgent agent;
    public Transform[] waypoints;
    [Tooltip("ID animasi tiap titik (0 = Idle biasa, 1 = Animasi 1, 2 = Animasi 2, dst.)")]
    public int[] waypointIdleTypes;
    [Tooltip("Durasi diam (detik) tiap titik. Jika diisi 0, akan memakai nilai acak Min/Max Wait Time.")]
    public float[] waypointWaitTimes;
    public bool loopRoute = true;

    [Header("Pengaturan Tidur Setelah Loop Waypoint")]
    [Tooltip("Centang jika kucing akan tidur setelah menyelesaikan seluruh putaran waypoint")]
    public bool sleepAfterRouteLoop = true;
    [Tooltip("Berapa kali putaran penuh seluruh waypoint sebelum kucing tidur (1 = tidur setelah 1 putaran penuh)")]
    public int routeLoopsBeforeSleep = 1;
    [Tooltip("Durasi tidur (detik). Isi 0 jika ingin kucing tidur terus sampai dibangunkan (elus/makan/bola).")]
    public float sleepDuration = 15f;

    [Header("Interaksi Bola (Playing Ball)")]
    [Tooltip("Bola khusus yang dideteksi oleh kucing (jika diisi, bola lain seperti bola anjing akan diabaikan)")]
    public Transform dedicatedBall;
    [Tooltip("ID animasi saat kucing bermain bola (3 = CAT_PLAYINGBALL)")]
    public int playingBallIdleType = 3;
    [Tooltip("Jarak deteksi maksimal (meter) bola yang dilempar ke arah/dekat kucing")]
    public float ballDetectionRadius = 6f;
    [Tooltip("Jarak berhenti kucing di dekat bola untuk memutar animasi playing ball")]
    public float playBallStopDistance = 1.1f;
    [Tooltip("Durasi kucing bermain bola (detik)")]
    public float playBallDuration = 4.5f;
    [Tooltip("Batas waktu pengecekan bola setelah dilempar (detik)")]
    public float ballThrowDetectionWindow = 3f;

    [Header("Interaksi Cat Tree (Jump)")]
    [Tooltip("Tag collider Cat Tree yang memicu animasi jump saat kucing naik")]
    public string catTreeTag = "CatTree";
    [Tooltip("Opsional: titik waypoint yang berada di atas Cat Tree untuk memicu animasi jump")]
    public Transform[] catTreePoints;
    [Tooltip("Durasi animasi jump (detik) saat naik ke Cat Tree")]
    public float jumpDuration = 1.2f;
    [Tooltip("Otomatis putar animasi jump saat melewati NavMesh OffMeshLink / NavMeshLink ke Cat Tree")]
    public bool jumpOnOffMeshLink = true;

    [Header("Interaksi Tempat Makan & Sistem Lapar")]
    public VRFoodBowl foodBowl;
    [Tooltip("Jarak berhenti kucing di pinggir tempat makan")]
    public float eatStopDistance = 0.85f;
    [Tooltip("Durasi minimum kucing menghabiskan makanan (detik)")]
    public float minEatDuration = 5f;
    [Tooltip("Durasi maksimum kucing menghabiskan makanan (detik)")]
    public float maxEatDuration = 10f;
    [Tooltip("ID animasi saat kucing menunggu bowl diisi penuh (0 = Idle biasa, 1 = Duduk, dst.)")]
    public int waitingFoodIdleType = 0;
    [Tooltip("Jeda waktu minimum (detik) sebelum kucing lapar kembali (180 = 3 menit)")]
    public float minHungerCooldown = 180f;
    [Tooltip("Jeda waktu maksimum (detik) sebelum kucing lapar kembali (300 = 5 menit)")]
    public float maxHungerCooldown = 300f;

    [Header("Interaksi Elus (Petting)")]
    [Tooltip("ID animasi saat kucing dielus (0 = Idle biasa, 1 = Duduk, dst.)")]
    public int petIdleType = 0;
    [Tooltip("Waktu jeda diam (detik) setelah selesai dielus sebelum berjalan lagi")]
    public float postPetWaitTime = 1.5f;

    [Header("Pengaturan Kecepatan")]
    public float walkSpeed = 1.5f;
    public float runSpeed = 4.5f;

    [Header("Pengaturan Delay Cadangan (Jika Wait Time Titik = 0)")]
    public float minWaitTime = 2f;
    public float maxWaitTime = 4f;

    [Header("Komponen Animasi")]
    public Animator animator;

    private int currentWaypointIndex = 0;
    private int currentIdleType = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool isChasing = false;

    private int completedRouteLoops = 0;
    private bool pendingSleepAfterWait = false;
    private bool isSleeping = false;
    private float sleepTimer = 0f;

    private Transform thrownBall;
    private float ballTrackTimer = 0f;
    private bool isApproachingBall = false;
    private bool isPlayingBall = false;
    private float playBallTimer = 0f;

    private bool isJumping = false;
    private float jumpTimer = 0f;
    private bool wasOnOffMeshLink = false;

    private bool isHungry = true;
    private float hungerTimer = 0f;
    private bool isApproachingBowl = false;
    private bool isEating = false;
    private float eatTimer = 0f;
    private float currentEatDuration = 5f;

    private bool isBeingPetted = false;
    private bool wasBeingPetted = false;

    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (foodBowl == null)
            foodBowl = FindFirstObjectByType<VRFoodBowl>();

        isHungry = true;

        if (agent != null && agent.isOnNavMesh && waypoints.Length > 0)
        {
            MoveToCurrentWaypoint();
        }
    }

    public void SetBeingPetted(bool petted)
    {
        isBeingPetted = petted;
        if (petted && isSleeping)
        {
            WakeUpFromSleep();
        }
    }

    public void OnBallGrabbedByPlayer(Transform ball = null)
    {
        if (dedicatedBall != null && ball != null && ball != dedicatedBall)
        {
            return;
        }

        thrownBall = null;
        ballTrackTimer = 0f;
        if (isApproachingBall || isPlayingBall)
        {
            isApproachingBall = false;
            isPlayingBall = false;
            isWaiting = false;
            isChasing = false;
            currentIdleType = 0;
            if (agent != null && agent.isOnNavMesh && !isSleeping)
            {
                agent.isStopped = false;
                agent.speed = walkSpeed;
                MoveToCurrentWaypoint();
            }
        }
    }

    public void OnBallLost()
    {
        OnBallGrabbedByPlayer();
    }

    public void OnBallThrown(Transform ball)
    {
        if (ball == null || isEating || (dedicatedBall != null && ball != dedicatedBall)) return;

        thrownBall = ball;
        ballTrackTimer = ballThrowDetectionWindow;
        isApproachingBall = false;
        isPlayingBall = false;
    }

    public void TriggerJump(float customDuration = -1f)
    {
        WakeUpFromSleep();
        isJumping = true;
        jumpTimer = customDuration > 0f ? customDuration : jumpDuration;
    }

    public void NotifyFoodPouring(Transform bowlTransform, VRFoodBowl bowlScript)
    {
        if (foodBowl == null && bowlScript != null)
            foodBowl = bowlScript;

        if (!isHungry || isEating) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingBowl = true;
    }

    public void NotifyFoodFull()
    {
        if (!isHungry || isEating) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingBowl = true;
    }

    void WakeUpFromSleep()
    {
        if (!isSleeping) return;
        isSleeping = false;
        isWaiting = false;
        currentIdleType = 0;
    }

    void CancelBallPlay()
    {
        thrownBall = null;
        ballTrackTimer = 0f;
        isApproachingBall = false;
        isPlayingBall = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        bool isCatTree = (!string.IsNullOrEmpty(catTreeTag) && other.gameObject.tag == catTreeTag)
            || other.gameObject.name.IndexOf("CatTree", System.StringComparison.OrdinalIgnoreCase) >= 0
            || other.gameObject.name.IndexOf("Cat Tree", System.StringComparison.OrdinalIgnoreCase) >= 0;

        if (isCatTree)
        {
            TriggerJump();
        }
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        // Hitung mundur jeda lapar (3-5 menit setelah selesai makan)
        if (!isHungry)
        {
            hungerTimer -= Time.deltaTime;
            if (hungerTimer <= 0f)
            {
                isHungry = true;

                if (foodBowl != null && foodBowl.currentFill > 0f)
                {
                    WakeUpFromSleep();
                    isApproachingBowl = true;
                }
            }
        }

        // Cek apakah kucing sedang naik ke Cat Tree via OffMeshLink / NavMeshLink
        if (jumpOnOffMeshLink)
        {
            if (agent.isOnOffMeshLink && !wasOnOffMeshLink)
            {
                wasOnOffMeshLink = true;
                TriggerJump();
            }
            else if (!agent.isOnOffMeshLink)
            {
                wasOnOffMeshLink = false;
            }
        }

        if (isJumping)
        {
            jumpTimer -= Time.deltaTime;
            if (jumpTimer <= 0f && !agent.isOnOffMeshLink)
            {
                isJumping = false;
            }
        }

        // 1. MODE MENUJU TEMPAT MAKAN, MENUNGGU PENUH, & MAKAN (HANYA SAAT LAPAR)
        if (isHungry && foodBowl != null && (isApproachingBowl || isEating || foodBowl.IsFull))
        {
            Vector3 bowlPos = foodBowl.transform.position;
            Vector3 flatCatPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatBowlPos = new Vector3(bowlPos.x, 0f, bowlPos.z);
            float distToBowl = Vector3.Distance(flatCatPos, flatBowlPos);

            if (!isEating && distToBowl > eatStopDistance)
            {
                agent.isStopped = false;
                isWaiting = false;
                isChasing = true;
                currentIdleType = 0;
                agent.speed = runSpeed;
                agent.SetDestination(bowlPos);
            }
            else if (!isEating && !foodBowl.IsFull)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = waitingFoodIdleType;
                FaceTarget(bowlPos);
            }
            else
            {
                if (!isEating)
                {
                    isEating = true;
                    isApproachingBowl = false;
                    currentEatDuration = Random.Range(minEatDuration, maxEatDuration);
                    eatTimer = currentEatDuration;
                }

                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                FaceTarget(bowlPos);

                eatTimer -= Time.deltaTime;
                if (currentEatDuration > 0f)
                {
                    foodBowl.SetFillLevel(eatTimer / currentEatDuration);
                }

                if (eatTimer <= 0f)
                {
                    foodBowl.SetFillLevel(0f);
                    isEating = false;
                    isApproachingBowl = false;
                    isHungry = false;
                    hungerTimer = Random.Range(minHungerCooldown, maxHungerCooldown);

                    isWaiting = false;
                    agent.isStopped = false;
                    MoveToCurrentWaypoint();
                }
            }

            UpdateAnimation();
            return;
        }

        // 2. MODE SEDANG DIELUS (PETTING)
        if (isBeingPetted)
        {
            WakeUpFromSleep();
            CancelBallPlay();

            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentIdleType = petIdleType;
            wasBeingPetted = true;

            UpdateAnimation();
            return;
        }
        else if (wasBeingPetted)
        {
            wasBeingPetted = false;
            isWaiting = true;
            waitTimer = postPetWaitTime;
        }

        // 3. MODE BERMAIN BOLA (KETIKA BOLA DILEMPAR KE ARAH/DEKAT KUCING)
        if (thrownBall != null)
        {
            if (thrownBall.parent != null)
            {
                CancelBallPlay();
                if (!isSleeping) MoveToCurrentWaypoint();
            }
            else
            {
                Vector3 flatCatPos = new Vector3(transform.position.x, 0f, transform.position.z);
                Vector3 flatBallPos = new Vector3(thrownBall.position.x, 0f, thrownBall.position.z);
                float distToBall = Vector3.Distance(flatCatPos, flatBallPos);

                if (!isApproachingBall && !isPlayingBall)
                {
                    bool ballMovingTowardCat = false;
                    Rigidbody ballRb = thrownBall.GetComponent<Rigidbody>();
                    if (ballRb != null && ballRb.linearVelocity.sqrMagnitude > 0.25f)
                    {
                        Vector3 flatVel = new Vector3(ballRb.linearVelocity.x, 0f, ballRb.linearVelocity.z).normalized;
                        Vector3 dirToCat = (flatCatPos - flatBallPos).normalized;
                        ballMovingTowardCat = Vector3.Dot(flatVel, dirToCat) >= 0.4f && distToBall <= ballDetectionRadius * 1.5f;
                    }

                    if (distToBall <= ballDetectionRadius || ballMovingTowardCat)
                    {
                        WakeUpFromSleep();
                        isApproachingBall = true;
                    }
                    else
                    {
                        ballTrackTimer -= Time.deltaTime;
                        if (ballTrackTimer <= 0f)
                        {
                            thrownBall = null;
                        }
                    }
                }

                if (isApproachingBall && !isPlayingBall)
                {
                    if (distToBall > playBallStopDistance)
                    {
                        agent.isStopped = false;
                        isWaiting = false;
                        isChasing = true;
                        currentIdleType = 0;
                        agent.speed = runSpeed;
                        agent.SetDestination(thrownBall.position);

                        ballTrackTimer -= Time.deltaTime;
                        if (ballTrackTimer <= -5f)
                        {
                            CancelBallPlay();
                            MoveToCurrentWaypoint();
                        }
                    }
                    else
                    {
                        isPlayingBall = true;
                        isApproachingBall = false;
                        playBallTimer = playBallDuration > 0f ? playBallDuration : 4f;
                        agent.isStopped = true;
                        agent.velocity = Vector3.zero;
                        isChasing = false;
                        isWaiting = true;
                        currentIdleType = playingBallIdleType;
                        FaceTarget(thrownBall.position);
                    }

                    UpdateAnimation();
                    return;
                }

                if (isPlayingBall)
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                    isChasing = false;
                    isWaiting = true;
                    currentIdleType = playingBallIdleType;
                    FaceTarget(thrownBall.position);

                    playBallTimer -= Time.deltaTime;
                    if (playBallTimer <= 0f)
                    {
                        CancelBallPlay();
                        isWaiting = false;
                        currentIdleType = 0;
                        agent.isStopped = false;
                        MoveToCurrentWaypoint();
                    }

                    UpdateAnimation();
                    return;
                }
            }
        }

        // 4. MODE TIDUR SETELAH SELESAI LOOP SELURUH WAYPOINT
        if (isSleeping)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentIdleType = 0;

            if (sleepDuration > 0f)
            {
                sleepTimer -= Time.deltaTime;
                if (sleepTimer <= 0f)
                {
                    isSleeping = false;
                    isWaiting = false;
                    if (loopRoute)
                    {
                        MoveToCurrentWaypoint();
                    }
                }
            }

            UpdateAnimation();
            return;
        }

        // 5. MODE PATROLI RUTE WAYPOINT
        agent.isStopped = false;
        isChasing = false;
        agent.speed = walkSpeed;

        if (waypoints == null || waypoints.Length == 0)
        {
            UpdateAnimation();
            return;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                currentIdleType = 0;

                if (pendingSleepAfterWait)
                {
                    pendingSleepAfterWait = false;
                    isSleeping = true;
                    sleepTimer = sleepDuration;
                }
                else
                {
                    MoveToCurrentWaypoint();
                }
            }
            UpdateAnimation();
            return;
        }

        if (!agent.pathPending && agent.hasPath)
        {
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                if (IsCatTreeWaypoint(waypoints[currentWaypointIndex]))
                {
                    TriggerJump();
                }

                isWaiting = true;
                waitTimer = GetWaitTimeForWaypoint(currentWaypointIndex);
                currentIdleType = GetIdleTypeForWaypoint(currentWaypointIndex);
                AdvanceWaypointIndex();
            }
        }

        UpdateAnimation();
    }

    bool IsCatTreeWaypoint(Transform waypoint)
    {
        if (waypoint == null || catTreePoints == null) return false;
        for (int i = 0; i < catTreePoints.Length; i++)
        {
            if (catTreePoints[i] == waypoint) return true;
        }
        return false;
    }

    void FaceTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position);
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 6f);
        }
    }

    float GetWaitTimeForWaypoint(int index)
    {
        if (waypointWaitTimes != null && index >= 0 && index < waypointWaitTimes.Length && waypointWaitTimes[index] > 0f)
        {
            return waypointWaitTimes[index];
        }
        return Random.Range(minWaitTime, maxWaitTime);
    }

    int GetIdleTypeForWaypoint(int index)
    {
        if (waypointIdleTypes != null && index >= 0 && index < waypointIdleTypes.Length)
        {
            return waypointIdleTypes[index];
        }
        return 0;
    }

    void MoveToCurrentWaypoint()
    {
        if (waypoints.Length == 0 || waypoints[currentWaypointIndex] == null) return;
        agent.isStopped = false;
        agent.SetDestination(waypoints[currentWaypointIndex].position);
    }

    void AdvanceWaypointIndex()
    {
        currentWaypointIndex++;
        if (currentWaypointIndex >= waypoints.Length)
        {
            completedRouteLoops++;
            int targetLoops = routeLoopsBeforeSleep > 0 ? routeLoopsBeforeSleep : 1;

            if (sleepAfterRouteLoop && completedRouteLoops >= targetLoops)
            {
                pendingSleepAfterWait = true;
                completedRouteLoops = 0;
            }

            currentWaypointIndex = loopRoute ? 0 : waypoints.Length - 1;
        }
    }

    void UpdateAnimation()
    {
        if (animator == null || agent == null) return;

        animator.SetBool("IsEating", isEating);
        animator.SetBool("IsSleeping", isSleeping);
        animator.SetBool("IsJumping", isJumping);

        float currentSpeed = agent.velocity.magnitude;

        if (isSleeping || isWaiting || currentSpeed < 0.1f)
        {
            animator.SetFloat("Vert", 0f, 0.1f, Time.deltaTime);
            animator.SetFloat("State", 0f, 0.1f, Time.deltaTime);
            animator.SetInteger("IdleType", (isWaiting && !isEating && !isSleeping) ? currentIdleType : 0);
        }
        else
        {
            animator.SetInteger("IdleType", 0);
            animator.SetFloat("Vert", 1f, 0.1f, Time.deltaTime);
            animator.SetFloat("State", isChasing ? 1f : 0f, 0.15f, Time.deltaTime);
        }
    }
}
