using UnityEngine;
using UnityEngine.AI;

public class CatController : MonoBehaviour
{
    [Header("NavMesh & Rute Waypoint")]
    public NavMeshAgent agent;
    public Transform[] waypoints;
    [Tooltip("ID animasi tiap titik (0 = Idle biasa, 1 = Animasi 1, 2 = Animasi 2, dst.)")]
    public int[] waypointIdleTypes;
    [Tooltip("Daftar ID animasi idle acak yang diputar terlebih dahulu saat berhenti di titik waypoint sebelum masuk ke Idle Stand utama (kosongkan jika ingin memakai Waypoint Idle Types)")]
    public int[] randomWaypointIdleTypes;
    [Tooltip("Jumlah putaran animasi idle sebelum melanjutkan ke Idle Stand utama")]
    public int randomIdleLoopsBeforeBreathing = 1;
    [Tooltip("Durasi minimal (detik) kucing diam memainkan Idle Stand utama setelah animasi idle selesai")]
    public float minBreathingIdleTime = 1.5f;
    [Tooltip("Centang jika animasi ingin di-loop terus selama Wait Time; kosongkan jika ingin memakai jumlah putaran manual di bawah")]
    public bool[] waypointLoopIdle;
    [Tooltip("Jumlah putaran manual (1 = 1x, 2 = 2x, dst.) jika Waypoint Loop Idle tidak dicentang")]
    public int[] waypointLoopCounts;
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
    [Tooltip("Centang untuk otomatis menutup kelopak mata (blend shape R_blink/L_blink = 100) saat kucing tidur")]
    public bool closeEyesWhenSleeping = true;
    [Tooltip("Kecepatan transisi kelopak mata menutup/membuka (bobot per detik)")]
    public float sleepBlinkSpeed = 400f;

    [Header("Interaksi Bola (Playing Ball)")]
    [Tooltip("Centang jika kucing ini boleh merespons & bermain bola")]
    public bool canPlayWithBall = true;
    [Tooltip("Bola khusus yang dideteksi oleh kucing (jika diisi, bola lain seperti bola anjing akan diabaikan)")]
    public Transform dedicatedBall;
    [Tooltip("Daftar bola tambahan yang dideteksi oleh kucing (mis. kedua Yarn Ball)")]
    public Transform[] dedicatedBalls;
    [Tooltip("Titik tulang kaki/tangan kucing tempat bola menempel saat dimainkan")]
    public Transform pawPoint;
    [Tooltip("Offset posisi lokal bola terhadap pawPoint jika perlu disesuaikan")]
    public Vector3 ballPawOffset = Vector3.zero;
    [Tooltip("Pertahankan bola bergulir di permukaan lantai mengikuti gerakan cakar (tanpa mengecil akibat parent scale)")]
    public bool keepBallOnGroundWhilePlaying = true;
    [Tooltip("ID animasi saat kucing bermain bola (3 = CAT_PLAYINGBALL)")]
    public int playingBallIdleType = 3;
    [Tooltip("Jarak deteksi maksimal (meter) bola yang dilempar ke arah/dekat kucing")]
    public float ballDetectionRadius = 6f;
    [Tooltip("Jarak berhenti kucing di dekat bola untuk memutar animasi playing ball")]
    public float playBallStopDistance = 0.5f;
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
    [Tooltip("Jarak berhenti kucing di titik berdiri depan tempat makan")]
    public float eatStopDistance = 0.16f;
    [Tooltip("Centang jika kucing langsung lapar di awal permainan; matikan untuk memberi jeda awal berbeda tiap kucing")]
    public bool startHungry = true;
    [Tooltip("Waktu jeda awal (detik) sebelum kucing mulai merasa lapar pertama kali")]
    public float initialHungerDelay = 0f;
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

    [Header("Interaksi Tempat Minum (Drink)")]
    public VRFoodBowl waterBowl;
    [Tooltip("Jarak berhenti kucing di titik berdiri depan tempat minum")]
    public float drinkStopDistance = 0.16f;
    [Tooltip("Durasi minimum kucing minum (detik)")]
    public float minDrinkDuration = 4f;
    [Tooltip("Durasi maksimum kucing minum (detik)")]
    public float maxDrinkDuration = 7f;
    [Tooltip("Jeda waktu minimum (detik) sebelum kucing haus kembali")]
    public float minThirstCooldown = 150f;
    [Tooltip("Jeda waktu maksimum (detik) sebelum kucing haus kembali")]
    public float maxThirstCooldown = 240f;

    [Header("Interaksi Elus (Petting)")]
    [Tooltip("ID animasi saat kucing dielus (0 = Idle biasa, 1 = Duduk, dst.)")]
    public int petIdleType = 0;
    [Tooltip("Centang jika kucing tetap dalam animasi tidur saat dielus ketika sedang tidur")]
    public bool keepSleepingWhenPetted = true;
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

    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private int currentWaypointIndex = 0;
    private int currentIdleType = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool isPlayingRandomWaypointIdle = false;
    private int lastRandomIdleType = -1;
    private bool currentContinuousLoop = false;
    private int currentIdleLoopCount = 1;
    private bool enteredIdleAnimState = false;
    private float idleAnimSafetyTimer = 0f;
    private bool isChasing = false;

    private int completedRouteLoops = 0;
    private bool pendingSleepAfterWait = false;
    private bool isSleeping = false;
    private float sleepTimer = 0f;

    private Transform thrownBall;
    private Transform attachedBall;
    private float playBallGroundY = 0f;
    private float playBallRadius = 0.028f;
    private Vector3 lastBallFollowPos = Vector3.zero;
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

    private bool isThirsty = true;
    private float thirstTimer = 0f;
    private bool isApproachingWater = false;
    private bool isDrinking = false;
    private float drinkTimer = 0f;
    private float currentDrinkDuration = 4f;
    private bool hasIsDrinkingParam = false;

    private bool isBeingPetted = false;
    private bool wasBeingPetted = false;

    private SkinnedMeshRenderer eyelidSmr;
    private int rightBlinkIndex = -1;
    private int leftBlinkIndex = -1;
    private float currentBlinkWeight = 0f;

    private void Awake()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }
    void Start()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponent<Animator>();
      
        if (animator != null)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == "IsDrinking")
                {
                    hasIsDrinkingParam = true;
                    break;
                }
            }
        }

        if (foodBowl == null)
            foodBowl = FindFirstObjectByType<VRFoodBowl>();

        if (pawPoint == null)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "LittleKitty:R Hand" || t.name == "R Hand")
                {
                    pawPoint = t;
                    break;
                }
            }
        }

        if (startHungry)
        {
            isHungry = true;
            hungerTimer = 0f;
        }
        else
        {
            isHungry = false;
            hungerTimer = initialHungerDelay > 0f
                ? initialHungerDelay
                : Random.Range(minHungerCooldown, maxHungerCooldown);
        }
        isThirsty = waterBowl != null && waterBowl.isWaterBowl;

        CacheEyelidBlendShapes();

        if (agent != null && agent.isOnNavMesh && waypoints.Length > 0)
        {
            MoveToCurrentWaypoint();
        }
    }

    public void SetBeingPetted(bool petted)
    {
        isBeingPetted = petted;
        if (petted && isSleeping && !keepSleepingWhenPetted)
        {
            WakeUpFromSleep();
        }
    }

    public bool HasDedicatedBalls()
    {
        if (dedicatedBall != null) return true;
        if (dedicatedBalls != null)
        {
            for (int i = 0; i < dedicatedBalls.Length; i++)
            {
                if (dedicatedBalls[i] != null) return true;
            }
        }
        return false;
    }

    public bool MatchesDedicatedBall(Transform ball)
    {
        if (ball == null) return false;
        if (dedicatedBall == ball) return true;
        if (dedicatedBalls != null)
        {
            for (int i = 0; i < dedicatedBalls.Length; i++)
            {
                if (dedicatedBalls[i] == ball) return true;
            }
        }
        return false;
    }

    public void OnBallGrabbedByPlayer(Transform ball = null)
    {
        if (!canPlayWithBall || (ball != null && HasDedicatedBalls() && !MatchesDedicatedBall(ball)))
        {
            return;
        }

        DetachBallFromPaw(false);
        thrownBall = null;
        ballTrackTimer = 0f;
        if (isApproachingBall || isPlayingBall)
        {
            isApproachingBall = false;
            isPlayingBall = false;
            isWaiting = false;
            isChasing = false;
            currentIdleType = 0;
            if (agent != null)
            {
                agent.updateRotation = true;
            }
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
        if (!canPlayWithBall || ball == null || isEating || (HasDedicatedBalls() && !MatchesDedicatedBall(ball))) return;

        DetachBallFromPaw();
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

    public bool CanRespondToBowl(VRFoodBowl bowlScript)
    {
        if (bowlScript == null) return false;
        return bowlScript.isWaterBowl ? (isThirsty && !isDrinking && !isEating) : (isHungry && !isEating && !isDrinking);
    }

    public bool IsUsingBowl(VRFoodBowl bowlScript)
    {
        if (bowlScript == null) return false;
        if (bowlScript.isWaterBowl)
            return waterBowl == bowlScript && (isApproachingWater || isDrinking);
        return foodBowl == bowlScript && (isApproachingBowl || isEating);
    }

    public void NotifyFoodPouring(Transform bowlTransform, VRFoodBowl bowlScript)
    {
        if (bowlScript != null && bowlScript.isWaterBowl) return;
        if (bowlScript != null && !isEating)
            foodBowl = bowlScript;

        if (!isHungry || isEating || isDrinking) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingBowl = true;
    }

    public void NotifyFoodFull()
    {
        if (!isHungry || isEating || isDrinking) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingBowl = true;
    }

    public void NotifyWaterPouring(Transform bowlTransform, VRFoodBowl bowlScript)
    {
        if (bowlScript != null && !bowlScript.isWaterBowl) return;
        if (bowlScript != null && !isDrinking)
            waterBowl = bowlScript;

        if (!isThirsty || isDrinking || isEating) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingWater = true;
    }

    public void NotifyWaterFull()
    {
        if (!isThirsty || isDrinking || isEating) return;

        WakeUpFromSleep();
        CancelBallPlay();
        isApproachingWater = true;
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
        DetachBallFromPaw(true);
        thrownBall = null;
        ballTrackTimer = 0f;
        isApproachingBall = false;
        isPlayingBall = false;
        if (agent != null)
        {
            agent.updateRotation = true;
        }
    }

    void AttachBallToPaw(Transform ball)
    {
        if (ball == null) return;

        if (pawPoint == null)
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "LittleKitty:R Hand" || t.name == "R Hand")
                {
                    pawPoint = t;
                    break;
                }
            }
        }

        VRBallTarget ballTarget = ball.GetComponent<VRBallTarget>();
        if (ballTarget != null && !ballTarget.TryClaimByCat(this))
        {
            return;
        }

        attachedBall = ball;
        playBallGroundY = ball.position.y;
        lastBallFollowPos = ball.position;

        float maxScale = Mathf.Max(attachedBall.lossyScale.x, attachedBall.lossyScale.y, attachedBall.lossyScale.z);
        playBallRadius = Mathf.Max(0.02f, Mathf.Min(0.15f, 0.5f * maxScale));

        Rigidbody ballRb = attachedBall.GetComponent<Rigidbody>();
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector3.zero;
            ballRb.angularVelocity = Vector3.zero;
            ballRb.isKinematic = true;
            ballRb.useGravity = false;
        }

        Collider ballCol = attachedBall.GetComponent<Collider>();
        if (ballCol != null)
        {
            SetIgnoreBallCollision(ballCol, true);
        }

        if (!keepBallOnGroundWhilePlaying && pawPoint != null)
        {
            attachedBall.SetParent(pawPoint);
            attachedBall.localPosition = ballPawOffset;
            attachedBall.localRotation = Quaternion.identity;
        }
        else if (attachedBall.parent != null)
        {
            attachedBall.SetParent(null);
        }
    }

    void DetachBallFromPaw(bool restorePhysics = true)
    {
        if (attachedBall == null) return;

        VRBallTarget ballTarget = attachedBall.GetComponent<VRBallTarget>();
        if (ballTarget != null)
        {
            ballTarget.ReleaseCatClaim(this);
        }

        if (pawPoint != null && attachedBall.parent == pawPoint)
        {
            attachedBall.SetParent(null);
        }

        Collider ballCol = attachedBall.GetComponent<Collider>();
        if (ballCol != null)
        {
            SetIgnoreBallCollision(ballCol, false);
        }

        if (restorePhysics && attachedBall.parent == null)
        {
            Rigidbody ballRb = attachedBall.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                ballRb.isKinematic = false;
                ballRb.useGravity = true;
            }
        }

        attachedBall = null;
    }

    void SetIgnoreBallCollision(Collider ballCol, bool ignore)
    {
        if (ballCol == null) return;

        Collider[] catColliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in catColliders)
        {
            if (col != null && col != ballCol)
            {
                Physics.IgnoreCollision(ballCol, col, ignore);
            }
        }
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

        if (!isThirsty)
        {
            thirstTimer -= Time.deltaTime;
            if (thirstTimer <= 0f)
            {
                isThirsty = true;

                if (waterBowl != null && waterBowl.currentFill > 0f)
                {
                    WakeUpFromSleep();
                    isApproachingWater = true;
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
        if (isHungry && foodBowl != null && !foodBowl.isWaterBowl && (isApproachingBowl || isEating || foodBowl.IsFull))
        {
            Vector3 bowlStandPos = foodBowl.GetApproachPosition();
            Vector3 bowlLookPos = foodBowl.GetLookPosition();
            Vector3 flatCatPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatBowlPos = new Vector3(bowlStandPos.x, 0f, bowlStandPos.z);
            float distToBowl = Vector3.Distance(flatCatPos, flatBowlPos);
            float stopDist = foodBowl.eatStandPoint != null ? eatStopDistance : Mathf.Max(eatStopDistance, 0.38f);

            if (!isEating && distToBowl > stopDist)
            {
                agent.isStopped = false;
                isWaiting = false;
                isChasing = true;
                currentIdleType = 0;
                agent.speed = runSpeed;
                agent.SetDestination(bowlStandPos);
            }
            else if (!isEating && !foodBowl.IsFull)
            {
                if (foodBowl.currentFill <= 0.005f)
                {
                    isApproachingBowl = false;
                    isWaiting = false;
                    agent.isStopped = false;
                    MoveToCurrentWaypoint();
                    UpdateAnimation();
                    return;
                }
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = waitingFoodIdleType;
                FaceTarget(bowlLookPos);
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
                FaceTarget(bowlLookPos);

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

        // 1b. MODE MENUJU TEMPAT MINUM, MENUNGGU PENUH, & MINUM (HANYA SAAT HAUS)
        if (isThirsty && waterBowl != null && waterBowl.isWaterBowl && (isApproachingWater || isDrinking || waterBowl.IsFull))
        {
            Vector3 waterStandPos = waterBowl.GetApproachPosition();
            Vector3 waterLookPos = waterBowl.GetLookPosition();
            Vector3 flatCatPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatWaterPos = new Vector3(waterStandPos.x, 0f, waterStandPos.z);
            float distToWater = Vector3.Distance(flatCatPos, flatWaterPos);
            float stopDist = waterBowl.eatStandPoint != null ? drinkStopDistance : Mathf.Max(drinkStopDistance, 0.38f);

            if (!isDrinking && distToWater > stopDist)
            {
                agent.isStopped = false;
                isWaiting = false;
                isChasing = true;
                currentIdleType = 0;
                agent.speed = runSpeed;
                agent.SetDestination(waterStandPos);
            }
            else if (!isDrinking && !waterBowl.IsFull)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = waitingFoodIdleType;
                FaceTarget(waterLookPos);
            }
            else
            {
                if (!isDrinking)
                {
                    isDrinking = true;
                    isApproachingWater = false;
                    currentDrinkDuration = Random.Range(minDrinkDuration, maxDrinkDuration);
                    drinkTimer = currentDrinkDuration;
                }

                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                FaceTarget(waterLookPos);

                drinkTimer -= Time.deltaTime;
                if (currentDrinkDuration > 0f)
                {
                    waterBowl.SetFillLevel(drinkTimer / currentDrinkDuration);
                }

                if (drinkTimer <= 0f)
                {
                    waterBowl.SetFillLevel(0f);
                    isDrinking = false;
                    isApproachingWater = false;
                    isThirsty = false;
                    thirstTimer = Random.Range(minThirstCooldown, maxThirstCooldown);

                    isWaiting = false;
                    agent.isStopped = false;
                    MoveToCurrentWaypoint();
                }
            }

            UpdateAnimation();
            return;
        }

        // 2. MODE SEDANG DIELUS (PETTING)
        if (isBeingPetted && !(isSleeping && keepSleepingWhenPetted))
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
            if (!isSleeping)
            {
                isWaiting = true;
                waitTimer = postPetWaitTime;
            }
        }

        // 3. MODE BERMAIN BOLA (KETIKA BOLA DILEMPAR KE ARAH/DEKAT KUCING)
        if (thrownBall != null)
        {
            VRBallTarget ballTarget = thrownBall.GetComponent<VRBallTarget>();
            bool claimedByOther = ballTarget != null && ballTarget.IsClaimedByOtherCat(this);

            if ((thrownBall.parent != null && thrownBall.parent != pawPoint) || claimedByOther)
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
                        agent.updateRotation = false;
                        isChasing = false;
                        isWaiting = true;
                        currentIdleType = playingBallIdleType;

                        Vector3 faceDir = thrownBall.position - transform.position;
                        faceDir.y = 0f;
                        if (faceDir.sqrMagnitude > 0.001f)
                        {
                            transform.rotation = Quaternion.LookRotation(faceDir);
                        }

                        AttachBallToPaw(thrownBall);
                    }

                    UpdateAnimation();
                    return;
                }

                if (isPlayingBall)
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                    agent.updateRotation = false;
                    isChasing = false;
                    isWaiting = true;
                    currentIdleType = playingBallIdleType;

                    if (attachedBall != null && pawPoint != null && !keepBallOnGroundWhilePlaying)
                    {
                        if (attachedBall.parent != pawPoint)
                            attachedBall.SetParent(pawPoint);
                        attachedBall.localPosition = ballPawOffset;
                    }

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
            if (isPlayingRandomWaypointIdle && currentIdleType > 0 && !currentContinuousLoop && animator != null)
            {
                idleAnimSafetyTimer -= Time.deltaTime;
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

                if (!animator.IsInTransition(0) && IsMatchingIdleState(stateInfo, currentIdleType))
                {
                    enteredIdleAnimState = true;
                }

                float targetNormalizedTime = currentIdleLoopCount - 0.05f;
                if ((enteredIdleAnimState && stateInfo.normalizedTime >= targetNormalizedTime) || idleAnimSafetyTimer <= 0f)
                {
                    isPlayingRandomWaypointIdle = false;
                    currentIdleType = 0;
                    enteredIdleAnimState = false;
                    waitTimer = Mathf.Max(waitTimer, minBreathingIdleTime);
                }

                UpdateAnimation();
                return;
            }

            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                isPlayingRandomWaypointIdle = false;
                currentIdleType = 0;
                currentContinuousLoop = false;
                currentIdleLoopCount = 1;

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
                currentIdleType = PickRandomWaypointIdleType(currentWaypointIndex);
                currentContinuousLoop = GetContinuousLoopForWaypoint(currentWaypointIndex);

                int manualCount = GetIdleLoopCountForWaypoint(currentWaypointIndex);
                currentIdleLoopCount = manualCount > 0 ? manualCount : (randomIdleLoopsBeforeBreathing > 0 ? randomIdleLoopsBeforeBreathing : 1);
                isPlayingRandomWaypointIdle = currentIdleType > 0 && !currentContinuousLoop;

                enteredIdleAnimState = false;
                idleAnimSafetyTimer = Mathf.Max(currentIdleLoopCount * 22f, 10f);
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

    int PickRandomWaypointIdleType(int waypointIndex)
    {
        if (randomWaypointIdleTypes != null && randomWaypointIdleTypes.Length > 0)
        {
            if (randomWaypointIdleTypes.Length == 1)
            {
                lastRandomIdleType = randomWaypointIdleTypes[0];
                return lastRandomIdleType;
            }

            int chosen = randomWaypointIdleTypes[Random.Range(0, randomWaypointIdleTypes.Length)];
            if (chosen == lastRandomIdleType)
            {
                int attempts = 0;
                while (chosen == lastRandomIdleType && attempts < 5)
                {
                    chosen = randomWaypointIdleTypes[Random.Range(0, randomWaypointIdleTypes.Length)];
                    attempts++;
                }
            }
            lastRandomIdleType = chosen;
            return chosen;
        }

        return GetIdleTypeForWaypoint(waypointIndex);
    }

    bool GetContinuousLoopForWaypoint(int index)
    {
        if (waypointLoopIdle != null && index >= 0 && index < waypointLoopIdle.Length)
        {
            return waypointLoopIdle[index];
        }
        return false;
    }

    int GetIdleLoopCountForWaypoint(int index)
    {
        if (waypointLoopCounts != null && index >= 0 && index < waypointLoopCounts.Length)
        {
            return waypointLoopCounts[index];
        }
        return 1;
    }

    bool IsMatchingIdleState(AnimatorStateInfo stateInfo, int idleType)
    {
        switch (idleType)
        {
            case 1: return stateInfo.IsName("CAT_IDLE_SIT");
            case 2: return stateInfo.IsName("CAT_SIT") || stateInfo.IsName("CAT_STRETCHING");
            case 3: return stateInfo.IsName("CAT_PLAYINGBALL");
            case 4: return stateInfo.IsName("CAT_JUMP");
            case 5: return stateInfo.IsName("CAT_SLEEP");
            case 6: return stateInfo.IsName("CAT_DRINK");
            case 7: return stateInfo.IsName("CAT_SHADOWBOX");
            default:
                return !stateInfo.IsName("CAT_IDLE_STAND") && !stateInfo.IsName("CAT_WALK") && !stateInfo.IsName("CAT_RUN");
        }
    }

    public void ResetCatToStart()
    {
        // Stop playing with any ball and release it.
        CancelBallPlay();

        thrownBall = null;
        attachedBall = null;
        ballTrackTimer = 0f;
        playBallTimer = 0f;

        // Reset waypoint and idle states.
        currentWaypointIndex = 0;
        currentIdleType = 0;
        waitTimer = 0f;
        isWaiting = false;
        isPlayingRandomWaypointIdle = false;
        lastRandomIdleType = -1;
        currentContinuousLoop = false;
        currentIdleLoopCount = 1;
        enteredIdleAnimState = false;
        idleAnimSafetyTimer = 0f;
        completedRouteLoops = 0;
        pendingSleepAfterWait = false;

        // Reset sleep and jumping.
        isSleeping = false;
        sleepTimer = 0f;
        isJumping = false;
        jumpTimer = 0f;
        wasOnOffMeshLink = false;

        // Reset food and hunger.
        isHungry = startHungry;
        hungerTimer = startHungry
            ? 0f
            : (initialHungerDelay > 0f
                ? initialHungerDelay
                : Random.Range(minHungerCooldown, maxHungerCooldown));

        isApproachingBowl = false;
        isEating = false;
        eatTimer = 0f;
        currentEatDuration = minEatDuration;

        // Reset water and thirst.
        isThirsty = waterBowl != null && waterBowl.isWaterBowl;
        thirstTimer = 0f;
        isApproachingWater = false;
        isDrinking = false;
        drinkTimer = 0f;
        currentDrinkDuration = minDrinkDuration;

        // Reset petting and movement.
        isBeingPetted = false;
        wasBeingPetted = false;
        isChasing = false;

        // Restore the original position and rotation.
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.Warp(initialPosition);
            agent.velocity = Vector3.zero;
            agent.speed = walkSpeed;
            agent.updateRotation = true;
            agent.isStopped = false;
        }
        else
        {
            transform.position = initialPosition;
        }

        transform.rotation = initialRotation;

        // Restore the normal animation.
        if (animator != null)
        {
            animator.SetBool("IsEating", false);
            animator.SetBool("IsDrinking", false);

            animator.SetBool("IsSleeping", false);
            animator.SetBool("IsJumping", false);
            animator.SetFloat("Vert", 0f);
            animator.SetFloat("State", 0f);
            animator.SetInteger("IdleType", 0);
        }

        // Open the eyes again.
        currentBlinkWeight = 0f;

        if (eyelidSmr != null)
        {
            if (rightBlinkIndex >= 0)
                eyelidSmr.SetBlendShapeWeight(rightBlinkIndex, 0f);

            if (leftBlinkIndex >= 0)
                eyelidSmr.SetBlendShapeWeight(leftBlinkIndex, 0f);
        }

        // Start walking from the first waypoint again.
        if (agent != null && agent.isOnNavMesh &&
            waypoints != null && waypoints.Length > 0 &&
            waypoints[0] != null)
        {
            MoveToCurrentWaypoint();
        }

        Debug.Log($"{gameObject.name} has been reset to its starting position.");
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

    void LateUpdate()

    {
        UpdateSleepEyelids();

        if (!isPlayingBall || !keepBallOnGroundWhilePlaying || attachedBall == null || pawPoint == null)
            return;

        if (attachedBall.parent != null)
        {
            CancelBallPlay();
            return;
        }

        Vector3 pawPos = pawPoint.position;
        Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z);
        if (flatForward.sqrMagnitude > 0.0001f)
            flatForward.Normalize();
        else
            flatForward = Vector3.forward;

        Vector3 targetPos = new Vector3(pawPos.x, playBallGroundY, pawPos.z)
            + flatForward * (playBallRadius * 1.1f)
            + transform.TransformDirection(ballPawOffset);

        float pawLift = Mathf.Max(0f, pawPos.y - (transform.position.y + playBallRadius * 2.5f));
        targetPos.y = playBallGroundY + Mathf.Clamp(pawLift * 0.4f, 0f, playBallRadius * 1.6f);

        Vector3 nextPos = Vector3.Lerp(attachedBall.position, targetPos, Time.deltaTime * 16f);
        Vector3 flatDelta = new Vector3(nextPos.x - lastBallFollowPos.x, 0f, nextPos.z - lastBallFollowPos.z);
        attachedBall.position = nextPos;

        float dist = flatDelta.magnitude;
        if (dist > 0.0001f && playBallRadius > 0.001f)
        {
            Vector3 rollAxis = Vector3.Cross(Vector3.up, flatDelta.normalized);
            float angleDeg = (dist / playBallRadius) * Mathf.Rad2Deg;
            attachedBall.Rotate(rollAxis, angleDeg, Space.World);
        }

        lastBallFollowPos = nextPos;
    }

    void CacheEyelidBlendShapes()
    {
        eyelidSmr = null;
        rightBlinkIndex = -1;
        leftBlinkIndex = -1;

        foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr == null || smr.sharedMesh == null || smr.sharedMesh.blendShapeCount == 0) continue;

            int rIdx = -1;
            int lIdx = -1;
            Mesh mesh = smr.sharedMesh;
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string shapeName = mesh.GetBlendShapeName(i);
                if (shapeName.EndsWith("R_blink", System.StringComparison.OrdinalIgnoreCase))
                    rIdx = i;
                else if (shapeName.EndsWith("L_blink", System.StringComparison.OrdinalIgnoreCase))
                    lIdx = i;
            }

            if (rIdx >= 0 || lIdx >= 0)
            {
                eyelidSmr = smr;
                rightBlinkIndex = rIdx;
                leftBlinkIndex = lIdx;
                if (smr.gameObject.activeInHierarchy) break;
            }
        }
    }

    void UpdateSleepEyelids()
    {
        if (!closeEyesWhenSleeping || eyelidSmr == null) return;

        bool eyesShouldClose = isSleeping || currentIdleType == 5;
        if (!eyesShouldClose && animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("CAT_SLEEP"))
                eyesShouldClose = true;
        }

        float targetWeight = eyesShouldClose ? 100f : 0f;
        currentBlinkWeight = Mathf.MoveTowards(currentBlinkWeight, targetWeight, sleepBlinkSpeed * Time.deltaTime);

        if (rightBlinkIndex >= 0)
            eyelidSmr.SetBlendShapeWeight(rightBlinkIndex, currentBlinkWeight);
        if (leftBlinkIndex >= 0)
            eyelidSmr.SetBlendShapeWeight(leftBlinkIndex, currentBlinkWeight);
    }

    void UpdateAnimation()
    {
        if (animator == null || agent == null) return;

        animator.SetBool("IsEating", isEating);
        if (hasIsDrinkingParam)
            animator.SetBool("IsDrinking", isDrinking);
        animator.SetBool("IsSleeping", isSleeping);
        animator.SetBool("IsJumping", isJumping);

        float currentSpeed = agent.velocity.magnitude;

        if (isSleeping || isWaiting || currentSpeed < 0.1f)
        {
            animator.SetFloat("Vert", 0f, 0.1f, Time.deltaTime);
            animator.SetFloat("State", 0f, 0.1f, Time.deltaTime);
            animator.SetInteger("IdleType", (isWaiting && !isEating && !isDrinking && !isSleeping) ? currentIdleType : 0);
        }
        else
        {
            animator.SetInteger("IdleType", 0);
            animator.SetFloat("Vert", 1f, 0.1f, Time.deltaTime);
            animator.SetFloat("State", isChasing ? 1f : 0f, 0.15f, Time.deltaTime);
        }
    }
}