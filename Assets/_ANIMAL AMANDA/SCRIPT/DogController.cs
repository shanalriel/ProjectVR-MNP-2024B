using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DogController : MonoBehaviour
{
    [Header("NavMesh & Rute Waypoint")]
    public NavMeshAgent agent;
    public Transform[] waypoints;
    [Tooltip("ID animasi tiap titik (0 = Idle biasa, 1 = Animasi 1, 2 = Animasi 2, dst.)")]
    public int[] waypointIdleTypes;
    [Tooltip("Daftar ID animasi idle acak yang diputar terlebih dahulu saat berhenti di titik waypoint sebelum masuk ke Breathing Idle utama (1 = Sit, 2 = Wiggle, 5 = Bark Variation)")]
    public int[] randomWaypointIdleTypes = new int[] { 1, 2, 5 };
    [Tooltip("Jumlah putaran animasi idle acak sebelum melanjutkan ke Breathing Idle utama")]
    public int randomIdleLoopsBeforeBreathing = 1;
    [Tooltip("Durasi minimal (detik) anjing diam memainkan Breathing Idle utama setelah animasi idle acak selesai")]
    public float minBreathingIdleTime = 1.5f;
    [Tooltip("Centang jika animasi ingin di-loop terus selama Wait Time; kosongkan jika ingin memakai jumlah putaran manual di bawah")]
    public bool[] waypointLoopIdle;
    [Tooltip("Jumlah putaran manual (1 = 1x, 2 = 2x, dst.) jika Waypoint Loop Idle tidak dicentang")]
    public int[] waypointLoopCounts;
    [Tooltip("Durasi diam (detik) tiap titik. Jika diisi 0, akan memakai nilai acak Min/Max Wait Time.")]
    public float[] waypointWaitTimes;
    public bool loopRoute = true;

    [Header("Pengaturan Tidur Setelah Loop Waypoint")]
    [Tooltip("Centang jika anjing akan tidur setelah menyelesaikan seluruh putaran waypoint")]
    public bool sleepAfterRouteLoop = true;
    [Tooltip("Berapa kali putaran penuh seluruh waypoint sebelum anjing tidur (1 = tidur setelah 1 putaran penuh)")]
    public int routeLoopsBeforeSleep = 1;
    [Tooltip("Durasi tidur (detik). Isi 0 jika ingin anjing tidur terus sampai dibangunkan (whistle/bola/elus/makan).")]
    public float sleepDuration = 15f;
    [Tooltip("Centang jika anjing pergi ke Litter Box & kencing setelah rute selesai (otomatis jalan tanpa menunggu tidur jika Sleep After Route Loop dimatikan)")]
    public bool peeAfterRouteLoop = true;

    [Header("Interaksi Bola & Player VR")]
    [Tooltip("Bola khusus yang dideteksi oleh anjing (jika diisi, bola lain akan diabaikan)")]
    public Transform dedicatedBall;
    public Transform targetObject;
    [Tooltip("Jarak minimal (meter) bola dari PLAYER agar dikejar; jika bola jatuh dekat player (< nilai ini), anjing tidak mengejar")]
    public float minDistanceFromPlayer = 2.5f;
    [Tooltip("Jarak maksimal (meter) anjing mendeteksi dan mengejar bola yang dilempar")]
    public float detectionRadius = 15f;
    public Transform mouthPoint;
    public Transform vrPlayer;
    [Tooltip("Jarak berhenti anjing di depan player untuk menyerahkan bola")]
    public float dropDistanceFromPlayer = 1.2f;
    [Tooltip("Jarak berhenti anjing di depan player saat player mengangkat bola dari tanah")]
    public float waitDistanceFromPlayer = 1.5f;
    [Tooltip("Jarak maksimal (meter) anjing mau menghampiri player saat bola hanya diangkat/dipegang; jika lebih jauh dari ini anjing tidak mendekat")]
    public float maxHeldBallApproachDistance = 5f;
    [Tooltip("ID animasi saat anjing diam menyerahkan bola di mulutnya (1 = Duduk, 3 = Holding Ball)")]
    public int deliverBallIdleType = 3;
    [Tooltip("ID animasi saat anjing menghampiri & menunggu player yang mengangkat bola (2 = Standing)")]
    public int holdingBallIdleType = 2;
    [Tooltip("ID animasi saat bola yang dilempar terlalu jauh atau tidak ditemukan (8 = Sad Idle)")]
    public int sadIdleType = 8;
    [Tooltip("Durasi animasi Sad Idle (detik) saat bola terlalu jauh atau tidak ditemukan")]
    public float sadIdleDuration = 3.0f;
    [HideInInspector] public bool isHeldByPlayer = false;
    public bool IsCarryingBall => isCarryingBall;

    [Header("Interaksi Tempat Makan & Sistem Lapar")]
    public VRFoodBowl foodBowl;
    [Tooltip("Jarak berhenti anjing di pinggir tempat makan")]
    public float eatStopDistance = 0.85f;
    [Tooltip("Durasi minimum anjing menghabiskan makanan (detik)")]
    public float minEatDuration = 5f;
    [Tooltip("Durasi maksimum anjing menghabiskan makanan (detik)")]
    public float maxEatDuration = 10f;
    [Tooltip("ID animasi saat anjing menunggu bowl diisi penuh (0 = Idle biasa, 1 = Duduk, dst.)")]
    public int waitingFoodIdleType = 0;
    [Tooltip("Durasi jeda diam (detik) setelah selesai makan sebelum berjalan lagi")]
    public float postEatWaitTime = 3f;
    [Tooltip("ID animasi saat anjing diam setelah selesai makan (0 = Idle biasa, 1 = Duduk, 2 = Standing, dst.)")]
    public int postEatIdleType = 0;
    [Tooltip("Jeda waktu minimum (detik) sebelum anjing lapar kembali (180 = 3 menit)")]
    public float minHungerCooldown = 180f;
    [Tooltip("Jeda waktu maksimum (detik) sebelum anjing lapar kembali (200 = ~3 menit)")]
    public float maxHungerCooldown = 200f;
    [Tooltip("ID animasi saat anjing benar-benar lapar dan menghampiri player (7 = Dog Bark Look Up)")]
    public int barkUpLookIdleType = 7;
    [Tooltip("Jarak berhenti anjing di depan player saat meminta makan (lapar)")]
    public float hungryBegStopDistance = 1.6f;

    [Header("Interaksi Elus (Petting)")]
    [Tooltip("ID animasi saat anjing dielus (0 = Idle biasa, 1 = Duduk, 4 = Pet_Idle, dst.)")]
    public int petIdleType = 4;
    [Tooltip("Waktu jeda diam (detik) setelah selesai dielus sebelum berjalan lagi")]
    public float postPetWaitTime = 1.5f;

    [Header("Interaksi Whistle (Panggil Anjing)")]
    [Tooltip("ID animasi alert yang langsung diputar saat peluit/tombol 1 ditekan (6 = Alert Begin -> Alert Loop)")]
    public int whistleAlertIdleType = 6;
    [Tooltip("Durasi animasi alert (detik) sebelum anjing berlari mendekati pemain")]
    public float whistleAlertDuration = 4f;
    [Tooltip("Centang jika setelah animasi alert selesai, anjing akan berlari mendekati pemain")]
    public bool approachPlayerAfterAlert = true;
    [Tooltip("Jarak berhenti anjing di depan pemain saat dipanggil")]
    public float whistleStopDistance = 1.5f;
    [Tooltip("Durasi anjing diam di depan pemain setelah dipanggil (detik)")]
    public float whistleWaitDuration = 5f;
    [Tooltip("ID animasi saat anjing diam di depan pemain setelah mendekat (0 = Breathing, 1 = Duduk, 6 = Alert)")]
    public int whistleIdleType = 1;

    [Header("Pengaturan Kecepatan")]
    public float walkSpeed = 1.5f;
    public float runSpeed = 4.5f;

    [Header("Transisi Bangun Tidur & Kencing (Pee)")]
    [Tooltip("Durasi maksimal animasi bangun tidur (Laydown terbalik) sebelum anjing berjalan atau kencing")]
    public float getupDuration = 4.75f;
    [Tooltip("ID animasi saat anjing kencing (11 = DOG_PEE_FIX)")]
    public int peeIdleType = 11;
    [Tooltip("Centang jika anjing akan kencing secara otomatis setelah bangun tidur")]
    public bool peeAfterWakeUp = true;
    [Tooltip("Centang jika anjing juga kencing secara berkala setelah jeda waktu tertentu")]
    public bool enablePeriodicPee = true;
    [Tooltip("Jeda waktu minimum (detik) antar kencing berkala")]
    public float minPeeInterval = 120f;
    [Tooltip("Jeda waktu maksimum (detik) antar kencing berkala")]
    public float maxPeeInterval = 180f;
    [Tooltip("Durasi animasi kencing (detik)")]
    public float peeDuration = 9.33f;
    [Tooltip("Centang agar anjing berjalan ke atas Litter Box sebelum memutar animasi kencing")]
    public bool peeAtLitterBox = true;
    [Tooltip("Objek Litter Box tempat anjing kencing setelah menyelesaikan rute / bangun tidur")]
    public Transform litterBoxTarget;
    [Tooltip("Jarak berhenti anjing di atas Litter Box sebelum mulai kencing")]
    public float litterBoxStopDistance = 0.08f;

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

    private int completedRouteLoops = 0;
    private bool pendingSleepAfterWait = false;
    private bool pendingPeeAfterWait = false;
    private bool isSleeping = false;
    private float sleepTimer = 0f;
    private bool isWakingUpFromSleep = false;
    private float wakeupTimer = 0f;
    private bool enteredGetupState = false;
    private bool pendingPeeAfterWakeUp = false;
    private bool isApproachingLitterBox = false;
    private bool isPeeing = false;
    private float peeTimer = 0f;
    private float nextPeeTimer = 0f;

    private bool isChasing = false;
    private bool isCarryingBall = false;
    private bool wasApproachingHeldBall = false;
    private Transform carriedBall;
    private XRGrabInteractable carriedBallGrab;
    private float pickupCooldownTimer = 0f;
    private float throwDetectionTimer = 0f;
    private float chaseTimeoutTimer = 0f;
    private bool isSadIdle = false;
    private float sadIdleTimer = 0f;
    private Vector3 sadLookTarget = Vector3.zero;

    private bool isHungry = true;
    private bool isBeggingForFood = false;
    private float hungryBegDelayTimer = 0f;
    private float hungerTimer = 0f;
    private bool isApproachingBowl = false;
    private bool isEating = false;
    private float eatTimer = 0f;
    private float currentEatDuration = 5f;

    private bool isBeingPetted = false;
    private bool wasBeingPetted = false;

    private bool isCalledByWhistle = false;
    private bool isAlertingOnWhistle = false;
    private float whistleAlertTimer = 0f;
    private bool isWaitingAtWhistle = false;
    private float whistleTimer = 0f;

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

        if (vrPlayer == null && Camera.main != null)
            vrPlayer = Camera.main.transform;

        if (foodBowl == null)
            foodBowl = FindFirstObjectByType<VRFoodBowl>();

        isHungry = true;
        isBeggingForFood = false;
        hungryBegDelayTimer = Random.Range(minHungerCooldown, maxHungerCooldown);
        nextPeeTimer = Random.Range(minPeeInterval, maxPeeInterval);

        if (agent != null && agent.isOnNavMesh && waypoints != null && waypoints.Length > 0)
        {
            MoveToCurrentWaypoint();
        }
    }

    public void SetBeingPetted(bool petted)
    {
        isBeingPetted = petted;
        if (petted)
        {
            isSadIdle = false;
            isPlayingRandomWaypointIdle = false;
            WakeUpFromSleep();
        }
    }

    public void OnWhistleCalled()
    {
        if (isCarryingBall || isEating || isHeldByPlayer) return;

        WakeUpFromSleep();
        isSadIdle = false;
        isPlayingRandomWaypointIdle = false;
        isCalledByWhistle = true;
        isAlertingOnWhistle = true;
        whistleAlertTimer = whistleAlertDuration > 0f ? whistleAlertDuration : 3.5f;
        isWaitingAtWhistle = false;
        isWaiting = true;
        isChasing = false;
        currentContinuousLoop = false;
        currentIdleLoopCount = 1;
        currentIdleType = whistleAlertIdleType;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    public void OnBallGrabbedByPlayer(Transform ball = null)
    {
        if (dedicatedBall != null && ball != null && ball != dedicatedBall)
        {
            return;
        }

        if (isCarryingBall)
        {
            isHeldByPlayer = false;
            targetObject = null;
            isChasing = false;
            ReleaseCarriedBallToPlayer();
            return;
        }

        // Tetap tidur jika sedang dalam mode tidur; jangan bangun saat player mengambil bola
        if (isSleeping)
        {
            return;
        }

        isHeldByPlayer = true;
        isChasing = false;
        isSadIdle = false;
        isPlayingRandomWaypointIdle = false;
        isCalledByWhistle = false;
        isAlertingOnWhistle = false;
        isWaitingAtWhistle = false;
        if (ball != null)
        {
            targetObject = ball;
        }
    }

    public void OnBallDropped()
    {
        isHeldByPlayer = false;
        isChasing = false;
        wasApproachingHeldBall = false;
        targetObject = null;
        if (isSleeping) return;

        isWaiting = false;
        isPlayingRandomWaypointIdle = false;
        currentIdleType = 0;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.speed = walkSpeed;
            MoveToCurrentWaypoint();
        }
    }

    public void OnBallLost(Vector3 lastKnownPosition)
    {
        if (targetObject == null)
        {
            OnBallDropped();
            return;
        }
        if (isSleeping || isCarryingBall || isHeldByPlayer || isEating) return;
        TriggerSadIdle(lastKnownPosition);
    }

    public void OnBallThrown(Transform ball)
    {
        if (dedicatedBall != null && ball != dedicatedBall)
        {
            return;
        }

        // Jika tidur memiliki durasi waktu (sleepDuration > 0), tetap tidur sampai waktunya habis
        if (isSleeping && sleepDuration > 0f)
        {
            return;
        }

        WakeUpFromSleep();

        if (isCarryingBall)
        {
            ReleaseCarriedBallToPlayer();
        }
        isHeldByPlayer = false;
        isChasing = false;
        wasApproachingHeldBall = false;
        isSadIdle = false;
        isPlayingRandomWaypointIdle = false;
        targetObject = ball;
        pickupCooldownTimer = 0.8f;
        throwDetectionTimer = 3.5f;
        chaseTimeoutTimer = 10f;
    }

    public void NotifyFoodPouring(Transform bowlTransform, VRFoodBowl bowlScript)
    {
        if (bowlScript != null && !isEating)
            foodBowl = bowlScript;

        if (!isHungry || isCarryingBall || isEating) return;

        WakeUpFromSleep();
        isSadIdle = false;
        isPlayingRandomWaypointIdle = false;
        isBeggingForFood = false;
        isApproachingBowl = true;
    }

    public void NotifyFoodFull()
    {
        if (!isHungry || isCarryingBall || isEating) return;

        WakeUpFromSleep();
        isSadIdle = false;
        isPlayingRandomWaypointIdle = false;
        isBeggingForFood = false;
        isApproachingBowl = true;
    }

    void WakeUpFromSleep()
    {
        isWakingUpFromSleep = false;
        pendingPeeAfterWakeUp = false;
        pendingPeeAfterWait = false;
        isApproachingLitterBox = false;
        isPeeing = false;
        if (agent != null) agent.updateRotation = true;
        if (!isSleeping) return;
        isSleeping = false;
        isWaiting = false;
        currentIdleType = 0;
    }

    void Update()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        if (enablePeriodicPee && !isPeeing && !isApproachingLitterBox && !isSleeping && !isWakingUpFromSleep)
        {
            nextPeeTimer -= Time.deltaTime;
        }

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
                    isBeggingForFood = false;
                }
                else
                {
                    WakeUpFromSleep();
                    isBeggingForFood = true;
                }
            }
        }
        else if (!isBeggingForFood && !isEating && !isApproachingBowl)
        {
            hungryBegDelayTimer -= Time.deltaTime;
            if (hungryBegDelayTimer <= 0f)
            {
                if (foodBowl != null && foodBowl.currentFill > 0f)
                {
                    WakeUpFromSleep();
                    isApproachingBowl = true;
                }
                else
                {
                    WakeUpFromSleep();
                    isBeggingForFood = true;
                }
            }
        }

        // Jika player mengambil bola langsung dari mulut anjing -> langsung kembali ke rute waypoint
        bool grabbedFromMouth = carriedBallGrab != null && carriedBallGrab.isSelected;
        if (isCarryingBall && (carriedBall == null || grabbedFromMouth))
        {
            isHeldByPlayer = false;
            ReleaseCarriedBallToPlayer();
        }

        bool heldBallInRange = false;
        if (targetObject != null && isHeldByPlayer)
        {
            Vector3 lookTarget = vrPlayer != null ? vrPlayer.position : targetObject.position;
            Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatTargetPos = new Vector3(lookTarget.x, 0f, lookTarget.z);
            float flatDistance = Vector3.Distance(flatDogPos, flatTargetPos);
            float allowedDistance = wasApproachingHeldBall ? maxHeldBallApproachDistance + 0.8f : maxHeldBallApproachDistance;
            heldBallInRange = flatDistance <= allowedDistance;
        }

        if (targetObject != null && (!isHeldByPlayer || heldBallInRange))
        {
            WakeUpFromSleep();
            if (isEating) isEating = false;
            isCalledByWhistle = false;
            isAlertingOnWhistle = false;
            isWaitingAtWhistle = false;
        }

        // 1. MODE MEMBAWA BOLA KEMBALI KE PLAYER VR (BISA SEKALIGUS DI-PETTING DI DEPAN PLAYER)
        if (isCarryingBall && carriedBall != null)
        {
            wasApproachingHeldBall = false;
            Transform attachTarget = mouthPoint != null ? mouthPoint : transform;
            if (carriedBall.parent != attachTarget)
            {
                carriedBall.SetParent(attachTarget);
            }
            carriedBall.localPosition = Vector3.zero;

            if (vrPlayer != null)
            {
                Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
                Vector3 flatPlayerPos = new Vector3(vrPlayer.position.x, 0f, vrPlayer.position.z);
                float distToPlayer = Vector3.Distance(flatDogPos, flatPlayerPos);

                if (!isWaiting && distToPlayer > dropDistanceFromPlayer)
                {
                    agent.isStopped = false;
                    isChasing = true;
                    currentIdleType = 0;
                    agent.speed = runSpeed;
                    agent.SetDestination(vrPlayer.position);
                }
                else if (isWaiting && distToPlayer > dropDistanceFromPlayer + 0.6f)
                {
                    isWaiting = false;
                    agent.isStopped = false;
                    isChasing = true;
                    currentIdleType = 0;
                    agent.speed = runSpeed;
                    agent.SetDestination(vrPlayer.position);
                }
                else
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                    isChasing = false;
                    isWaiting = true;
                    FaceTarget(vrPlayer.position);

                    if (isBeingPetted)
                    {
                        currentIdleType = petIdleType;
                        wasBeingPetted = true;
                    }
                    else
                    {
                        wasBeingPetted = false;
                        currentIdleType = deliverBallIdleType;
                    }
                }
            }
            else
            {
                DropBall();
            }

            UpdateAnimation();
            return;
        }

        // 2. MODE SAAT PLAYER MENGANGKAT BOLA DARI TANAH -> ANJING MENGHAMPIRI PLAYER (HANYA JIKA TIDAK TERLALU JAUH)
        if (targetObject != null && isHeldByPlayer)
        {
            if (heldBallInRange)
            {
                wasApproachingHeldBall = true;
                Vector3 lookTarget = vrPlayer != null ? vrPlayer.position : targetObject.position;
                Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
                Vector3 flatTargetPos = new Vector3(lookTarget.x, 0f, lookTarget.z);
                float flatDistance = Vector3.Distance(flatDogPos, flatTargetPos);

                if (flatDistance > waitDistanceFromPlayer)
                {
                    agent.isStopped = false;
                    isWaiting = false;
                    isChasing = true;
                    currentIdleType = 0;
                    agent.speed = runSpeed;
                    agent.SetDestination(lookTarget);
                }
                else
                {
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                    isChasing = false;
                    isWaiting = true;
                    FaceTarget(lookTarget);

                    if (isBeingPetted)
                    {
                        currentIdleType = petIdleType;
                        wasBeingPetted = true;
                    }
                    else
                    {
                        wasBeingPetted = false;
                        currentIdleType = holdingBallIdleType;
                    }
                }

                UpdateAnimation();
                return;
            }
            else if (wasApproachingHeldBall)
            {
                wasApproachingHeldBall = false;
                isWaiting = false;
                isChasing = false;
                currentIdleType = 0;
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.speed = walkSpeed;
                    MoveToCurrentWaypoint();
                }
            }
        }
        else
        {
            wasApproachingHeldBall = false;
        }

        // 3. MODE MENGEJAR BOLA (HANYA JIKA DILEMPAR MENJAUHI PLAYER & MASUK JANGKAUAN ANJING)
        if (pickupCooldownTimer > 0f)
        {
            pickupCooldownTimer -= Time.deltaTime;
        }

        if (targetObject != null && !isHeldByPlayer)
        {
            float distanceDogToBall = Vector3.Distance(transform.position, targetObject.position);
            float distancePlayerToBall = vrPlayer != null
                ? Vector3.Distance(
                    new Vector3(vrPlayer.position.x, 0f, vrPlayer.position.z),
                    new Vector3(targetObject.position.x, 0f, targetObject.position.z))
                : minDistanceFromPlayer;

            bool farEnoughFromPlayer = distancePlayerToBall >= minDistanceFromPlayer;
            bool withinDogDetection = distanceDogToBall <= detectionRadius;

            if (!isChasing && farEnoughFromPlayer && withinDogDetection)
            {
                isChasing = true;
            }
            else if (isChasing && !withinDogDetection)
            {
                TriggerSadIdle(targetObject.position);
                UpdateAnimation();
                return;
            }

            if (isChasing && targetObject != null)
            {
                agent.isStopped = false;
                isWaiting = false;
                currentIdleType = 0;
                agent.speed = runSpeed;
                agent.SetDestination(targetObject.position);

                chaseTimeoutTimer -= Time.deltaTime;
                bool pathUnreachable = chaseTimeoutTimer < 9.5f && !agent.pathPending &&
                    (agent.pathStatus == NavMeshPathStatus.PathInvalid ||
                    (agent.pathStatus == NavMeshPathStatus.PathPartial && agent.remainingDistance <= agent.stoppingDistance + 0.5f));

                if (pathUnreachable || chaseTimeoutTimer <= 0f)
                {
                    TriggerSadIdle(targetObject.position);
                    UpdateAnimation();
                    return;
                }

                if (pickupCooldownTimer <= 0f && distanceDogToBall <= agent.stoppingDistance + 0.5f)
                {
                    PickUpBall(targetObject);
                }

                UpdateAnimation();
                return;
            }
            else if (targetObject != null)
            {
                throwDetectionTimer -= Time.deltaTime;
                if (throwDetectionTimer <= 0f)
                {
                    if (!withinDogDetection)
                    {
                        TriggerSadIdle(targetObject.position);
                        UpdateAnimation();
                        return;
                    }

                    targetObject = null;
                    MoveToCurrentWaypoint();
                }
            }
        }

        // 4. MODE MENUJU TEMPAT MAKAN, MENUNGGU PENUH, & MAKAN (HANYA SAAT LAPAR)
        if (isHungry && foodBowl != null && (isApproachingBowl || isEating || foodBowl.IsFull))
        {
            WakeUpFromSleep();
            isCalledByWhistle = false;
            isAlertingOnWhistle = false;
            isWaitingAtWhistle = false;

            Vector3 bowlStandPos = foodBowl.GetApproachPosition();
            Vector3 bowlLookPos = foodBowl.GetLookPosition();
            Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatBowlPos = new Vector3(bowlStandPos.x, 0f, bowlStandPos.z);
            float distToBowl = Vector3.Distance(flatDogPos, flatBowlPos);
            float stopDist = foodBowl.eatStandPoint != null ? eatStopDistance : Mathf.Max(eatStopDistance, 0.42f);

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
                    isBeggingForFood = false;
                    hungerTimer = Random.Range(minHungerCooldown, maxHungerCooldown);
                    hungryBegDelayTimer = hungerTimer;

                    // Berdiam sejenak dengan animasi idle setelah selesai makan
                    if (postEatWaitTime > 0f)
                    {
                        isWaiting = true;
                        currentContinuousLoop = true;
                        currentIdleType = postEatIdleType;
                        waitTimer = postEatWaitTime;
                    }
                    else
                    {
                        isWaiting = false;
                        currentIdleType = 0;
                        agent.isStopped = false;
                        MoveToCurrentWaypoint();
                    }
                }
            }

            UpdateAnimation();
            return;
        }

        // 5. MODE SEDANG DIELUS (PETTING)
        if (isBeingPetted)
        {
            WakeUpFromSleep();
            isCalledByWhistle = false;
            isAlertingOnWhistle = false;
            isWaitingAtWhistle = false;

            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentContinuousLoop = true;
            currentIdleType = petIdleType;
            wasBeingPetted = true;

            UpdateAnimation();
            return;
        }
        else if (wasBeingPetted)
        {
            wasBeingPetted = false;
            isWaiting = true;
            currentContinuousLoop = false;
            currentIdleType = 0;
            waitTimer = postPetWaitTime;
        }

        // 6. MODE DIPANGGIL WHISTLE (LANGSUNG ALERT DI TEMPAT LALU MENDEKAT KE PEMAIN)
        if (isCalledByWhistle && vrPlayer != null)
        {
            WakeUpFromSleep();
            Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatPlayerPos = new Vector3(vrPlayer.position.x, 0f, vrPlayer.position.z);
            float distToPlayer = Vector3.Distance(flatDogPos, flatPlayerPos);

            if (isAlertingOnWhistle)
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = whistleAlertIdleType;
                FaceTarget(vrPlayer.position);

                whistleAlertTimer -= Time.deltaTime;
                if (whistleAlertTimer <= 0f)
                {
                    isAlertingOnWhistle = false;
                    if (!approachPlayerAfterAlert)
                    {
                        isCalledByWhistle = false;
                        isWaitingAtWhistle = false;
                        isWaiting = false;
                        currentIdleType = 0;
                        agent.isStopped = false;
                        MoveToCurrentWaypoint();
                    }
                    else if (distToPlayer <= whistleStopDistance)
                    {
                        isWaitingAtWhistle = true;
                        whistleTimer = whistleWaitDuration;
                        currentIdleType = whistleIdleType;
                    }
                    else
                    {
                        isWaiting = false;
                        currentIdleType = 0;
                        agent.isStopped = false;
                    }
                }
            }
            else if (!isWaitingAtWhistle)
            {
                if (distToPlayer > whistleStopDistance)
                {
                    agent.isStopped = false;
                    isWaiting = false;
                    isChasing = true;
                    currentIdleType = 0;
                    agent.speed = runSpeed;
                    agent.SetDestination(vrPlayer.position);
                }
                else
                {
                    isWaitingAtWhistle = true;
                    whistleTimer = whistleWaitDuration;
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero;
                    isChasing = false;
                    isWaiting = true;
                    currentIdleType = whistleIdleType;
                    FaceTarget(vrPlayer.position);
                }
            }
            else
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = whistleIdleType;
                FaceTarget(vrPlayer.position);

                whistleTimer -= Time.deltaTime;
                if (whistleTimer <= 0f)
                {
                    isCalledByWhistle = false;
                    isAlertingOnWhistle = false;
                    isWaitingAtWhistle = false;
                    isWaiting = false;
                    currentIdleType = 0;
                    agent.isStopped = false;
                    MoveToCurrentWaypoint();
                }
            }

            UpdateAnimation();
            return;
        }

        // 7. MODE SAD IDLE (SAAT BOLA TERLALU JAUH ATAU TIDAK DITEMUKAN)
        if (isSadIdle)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentIdleType = sadIdleType;
            FaceTarget(sadLookTarget);

            sadIdleTimer -= Time.deltaTime;
            if (sadIdleTimer <= 0f)
            {
                isSadIdle = false;
                isWaiting = false;
                currentIdleType = 0;
                agent.isStopped = false;
                MoveToCurrentWaypoint();
            }

            UpdateAnimation();
            return;
        }

        // 8. MODE LAPAR BERAT -> OTOMATIS MENGHAMPIRI PLAYER DENGAN DOG BARK LOOK UP
        if (isHungry && isBeggingForFood && vrPlayer != null && (foodBowl == null || !foodBowl.IsFull))
        {
            WakeUpFromSleep();
            Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatPlayerPos = new Vector3(vrPlayer.position.x, 0f, vrPlayer.position.z);
            float distToPlayer = Vector3.Distance(flatDogPos, flatPlayerPos);

            if ((!isWaiting && distToPlayer > hungryBegStopDistance) ||
                (isWaiting && distToPlayer > hungryBegStopDistance + 0.8f))
            {
                isWaiting = false;
                agent.isStopped = false;
                bool shouldRun = distToPlayer > 4f;
                isChasing = shouldRun;
                currentIdleType = 0;
                agent.speed = shouldRun ? runSpeed : walkSpeed;
                agent.SetDestination(vrPlayer.position);
            }
            else
            {
                agent.isStopped = true;
                agent.velocity = Vector3.zero;
                isChasing = false;
                isWaiting = true;
                currentIdleType = barkUpLookIdleType;
                FaceTarget(vrPlayer.position);
            }

            UpdateAnimation();
            return;
        }

        // 9. MODE TIDUR SETELAH SELESAI LOOP SELURUH WAYPOINT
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
                    isWakingUpFromSleep = true;
                    wakeupTimer = getupDuration > 0f ? getupDuration : 4.75f;
                    enteredGetupState = false;
                    pendingPeeAfterWakeUp = peeAfterWakeUp;
                }
            }

            UpdateAnimation();
            return;
        }

        // 9b. MODE BANGUN TIDUR (TRANSISI LAYDOWN TERBALIK KE IDLE)
        if (isWakingUpFromSleep)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentIdleType = 0;

            wakeupTimer -= Time.deltaTime;
            bool finishedGetup = wakeupTimer <= 0f;
            if (animator != null)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (!animator.IsInTransition(0) && stateInfo.IsName("DOG_GETUP_FIX"))
                {
                    enteredGetupState = true;
                }
                if (enteredGetupState && stateInfo.IsName("DOG_GETUP_FIX") && stateInfo.normalizedTime >= 0.92f)
                {
                    finishedGetup = true;
                }
            }

            if (finishedGetup)
            {
                isWakingUpFromSleep = false;
                enteredGetupState = false;

                if (pendingPeeAfterWakeUp)
                {
                    pendingPeeAfterWakeUp = false;
                    StartPee();
                }
                else
                {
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

        // 9c. MODE MENUJU LITTER BOX & KENCING (PEE)
        if (isApproachingLitterBox)
        {
            if (litterBoxTarget == null)
            {
                isApproachingLitterBox = false;
                BeginPeeAnimation();
                UpdateAnimation();
                return;
            }

            Vector3 targetPos = litterBoxTarget.position;
            Vector3 flatDogPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatBoxPos = new Vector3(targetPos.x, 0f, targetPos.z);
            float distToBox = Vector3.Distance(flatDogPos, flatBoxPos);

            if (distToBox > litterBoxStopDistance && !(agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 0.05f) && !agent.pathPending && distToBox <= 0.25f))
            {
                agent.isStopped = false;
                isWaiting = false;
                isChasing = false;
                currentIdleType = 0;
                agent.speed = walkSpeed;
                agent.SetDestination(targetPos);
            }
            else
            {
                isApproachingLitterBox = false;
                BeginPeeAnimation();
            }

            UpdateAnimation();
            return;
        }

        if (isPeeing)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            isChasing = false;
            isWaiting = true;
            currentIdleType = peeIdleType;

            if (peeAtLitterBox && litterBoxTarget != null)
            {
                agent.updateRotation = false;
                Vector3 targetFwd = new Vector3(litterBoxTarget.forward.x, 0f, litterBoxTarget.forward.z);
                if (targetFwd.sqrMagnitude > 0.001f)
                {
                    targetFwd.Normalize();
                    Quaternion targetRot = Quaternion.LookRotation(targetFwd);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 8f);
                }
                else
                {
                    targetFwd = transform.forward;
                }

                Vector3 centerTarget = litterBoxTarget.position - targetFwd * 0.04f;
                Vector3 pos = transform.position;
                pos.x = Mathf.Lerp(pos.x, centerTarget.x, Time.deltaTime * 8f);
                pos.z = Mathf.Lerp(pos.z, centerTarget.z, Time.deltaTime * 8f);
                transform.position = pos;
            }

            peeTimer -= Time.deltaTime;
            if (peeTimer <= 0f)
            {
                isPeeing = false;
                isWaiting = false;
                currentIdleType = 0;
                nextPeeTimer = Random.Range(minPeeInterval, maxPeeInterval);
                agent.updateRotation = true;
                agent.isStopped = false;
                if (loopRoute)
                {
                    MoveToCurrentWaypoint();
                }
            }

            UpdateAnimation();
            return;
        }

        // 10. MODE PATROLI RUTE WAYPOINT
        if (enablePeriodicPee && nextPeeTimer <= 0f && !isWaiting && !pendingSleepAfterWait && !pendingPeeAfterWait)
        {
            StartPee();
            UpdateAnimation();
            return;
        }

        agent.isStopped = false;
        isChasing = false;
        agent.speed = walkSpeed;

        if (isWaiting)
        {
            if (isPlayingRandomWaypointIdle && currentIdleType > 0 && animator != null)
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
                else if (pendingPeeAfterWait)
                {
                    pendingPeeAfterWait = false;
                    StartPee();
                }
                else
                {
                    MoveToCurrentWaypoint();
                }
            }
            UpdateAnimation();
            return;
        }

        if (waypoints == null || waypoints.Length == 0)
        {
            UpdateAnimation();
            return;
        }

        if (!agent.pathPending && agent.hasPath)
        {
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                isWaiting = true;
                isPlayingRandomWaypointIdle = true;
                waitTimer = GetWaitTimeForWaypoint(currentWaypointIndex);
                currentIdleType = PickRandomWaypointIdleType(currentWaypointIndex);
                currentContinuousLoop = false;
                currentIdleLoopCount = randomIdleLoopsBeforeBreathing > 0 ? randomIdleLoopsBeforeBreathing : 1;

                enteredIdleAnimState = false;
                idleAnimSafetyTimer = currentIdleLoopCount * 6f;
                AdvanceWaypointIndex();
            }
        }

        UpdateAnimation();
    }

    void StartPee()
    {
        if (peeAtLitterBox && litterBoxTarget != null)
        {
            isApproachingLitterBox = true;
            isPeeing = false;
            isWaiting = false;
            isPlayingRandomWaypointIdle = false;
            isChasing = false;
            currentIdleType = 0;
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.speed = walkSpeed;
                agent.SetDestination(litterBoxTarget.position);
            }
            return;
        }

        BeginPeeAnimation();
    }

    void BeginPeeAnimation()
    {
        isApproachingLitterBox = false;
        isPeeing = true;
        isWaiting = true;
        isPlayingRandomWaypointIdle = false;
        isChasing = false;
        peeTimer = peeDuration > 0f ? peeDuration : 9.33f;
        currentIdleType = peeIdleType;
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    void TriggerSadIdle(Vector3 lookAtPosition)
    {
        isChasing = false;
        targetObject = null;
        isWaiting = true;
        isPlayingRandomWaypointIdle = false;
        isSadIdle = true;
        sadIdleTimer = sadIdleDuration > 0f ? sadIdleDuration : 3f;
        sadLookTarget = lookAtPosition;
        currentIdleType = sadIdleType;
        currentContinuousLoop = false;
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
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

    bool IsMatchingIdleState(AnimatorStateInfo stateInfo, int idleType)
    {
        switch (idleType)
        {
            case 1: return stateInfo.IsName("SIT_IDLE_FIX") || stateInfo.IsName("SIT_IDLE_1");
            case 2: return stateInfo.IsName("WIGGLE_IDLE_FIX") || stateInfo.IsName("Wiggle_Idle");
            case 3: return stateInfo.IsName("HOLD_BALL_FIX");
            case 4: return stateInfo.IsName("DOG_PET_FIX");
            case 5: return stateInfo.IsName("BARK_IDLE_FIX") || stateInfo.IsName("STAND_IDLE_BARK_VARIATION");
            case 6: return stateInfo.IsName("ALERT_FIX") || stateInfo.IsName("ALERT_IDLE_FIX") || stateInfo.IsName("STAND_IDLE_ALERT_BEGIN") || stateInfo.IsName("STAND_IDLE_ALERT_LOOP");
            case 7: return stateInfo.IsName("BARK_UP_FIX") || stateInfo.IsName("STAND_IDLE_BARK_UP_LOOK");
            case 8: return stateInfo.IsName("SAD_IDLE_FIX") || stateInfo.IsName("STAND_IDLE_SAD");
            case 9: return stateInfo.IsName("DOG_PEE_FIX") || stateInfo.IsName("DOG_SIT_BREATH") || stateInfo.IsName("DOG_HOWLING");
            case 11: return stateInfo.IsName("DOG_PEE_FIX");
            default: return false;
        }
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

    void PickUpBall(Transform ball)
    {
        carriedBall = ball;
        carriedBallGrab = carriedBall.GetComponent<XRGrabInteractable>();
        targetObject = null;
        isChasing = false;
        isCarryingBall = true;
        currentIdleType = 0;

        Rigidbody ballRb = carriedBall.GetComponent<Rigidbody>();
        if (ballRb != null)
        {
            ballRb.linearVelocity = Vector3.zero;
            ballRb.angularVelocity = Vector3.zero;
            ballRb.isKinematic = true;
            ballRb.useGravity = false;
        }

        Collider ballCol = carriedBall.GetComponent<Collider>();
        if (ballCol != null)
        {
            ballCol.isTrigger = false;
            SetIgnoreBallCollision(ballCol, true);
        }

        Transform attachTarget = mouthPoint != null ? mouthPoint : transform;
        carriedBall.SetParent(attachTarget);
        carriedBall.localPosition = Vector3.zero;
        carriedBall.localRotation = Quaternion.identity;
    }

    void ReleaseCarriedBallToPlayer()
    {
        if (carriedBall != null)
        {
            if (carriedBall.parent == mouthPoint || carriedBall.parent == transform)
            {
                carriedBall.SetParent(null);
            }

            Collider ballCol = carriedBall.GetComponent<Collider>();
            if (ballCol != null)
            {
                ballCol.isTrigger = false;
                SetIgnoreBallCollision(ballCol, false);
            }

            Rigidbody ballRb = carriedBall.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                ballRb.isKinematic = false;
                ballRb.useGravity = true;
            }

            carriedBall = null;
        }

        carriedBallGrab = null;
        targetObject = null;
        isCarryingBall = false;
        isChasing = false;
        isWaiting = false;
        wasBeingPetted = false;
        currentIdleType = 0;
        agent.speed = walkSpeed;
        MoveToCurrentWaypoint();
    }

    void SetIgnoreBallCollision(Collider ballCol, bool ignore)
    {
        if (ballCol == null) return;

        Collider[] dogColliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in dogColliders)
        {
            if (col != null && col != ballCol)
            {
                Physics.IgnoreCollision(ballCol, col, ignore);
            }
        }
    }

    void DropBall()
    {
        if (carriedBall != null)
        {
            carriedBall.SetParent(null);
            carriedBall.position = transform.position + transform.forward * 0.6f + Vector3.up * 0.25f;

            Collider ballCol = carriedBall.GetComponent<Collider>();
            if (ballCol != null)
            {
                ballCol.isTrigger = false;
                ballCol.material = null;
                SetIgnoreBallCollision(ballCol, false);
            }

            Rigidbody ballRb = carriedBall.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                ballRb.isKinematic = false;
                ballRb.useGravity = true;
                ballRb.linearVelocity = Vector3.zero;
                ballRb.angularVelocity = Vector3.zero;
            }

            carriedBall = null;
        }

        carriedBallGrab = null;
        isCarryingBall = false;
        isHeldByPlayer = false;
        agent.speed = walkSpeed;

        isWaiting = true;
        currentIdleType = 0;
        waitTimer = Random.Range(minWaitTime, maxWaitTime);
    }

    void MoveToCurrentWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0 || waypoints[currentWaypointIndex] == null) return;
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
            else if (peeAfterRouteLoop && completedRouteLoops >= targetLoops)
            {
                pendingPeeAfterWait = true;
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
        animator.SetBool("IsCarryingBall", isCarryingBall);

        float currentSpeed = agent.velocity.magnitude;
        bool isMoving = !isSleeping && !isWaiting && currentSpeed >= 0.1f;

        animator.SetBool("IsMoving", isMoving);

        if (!isMoving)
        {
            animator.SetFloat("Vert", 0f, 0.1f, Time.deltaTime);
            animator.SetFloat("State", 0f, 0.1f, Time.deltaTime);
            animator.SetInteger("IdleType", (isWaiting && !isEating && !isSleeping) ? currentIdleType : 0);
        }
        else
        {
            animator.SetInteger("IdleType", 0);
            animator.SetFloat("Vert", 1f, 0.1f, Time.deltaTime);
            bool isRunning = isChasing || isCarryingBall;
            animator.SetFloat("State", isRunning ? 1f : 0f, 0.15f, Time.deltaTime);
        }
    }

    public void ResetDogToStart()
    {
        // Release the ball if the dog is carrying it.
        if (carriedBall != null)
        {
            carriedBall.SetParent(null);

            Collider ballCol = carriedBall.GetComponent<Collider>();
            if (ballCol != null)
            {
                ballCol.isTrigger = false;
                SetIgnoreBallCollision(ballCol, false);
            }

            Rigidbody ballRb = carriedBall.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                ballRb.linearVelocity = Vector3.zero;
                ballRb.angularVelocity = Vector3.zero;
                ballRb.isKinematic = false;
                ballRb.useGravity = true;
            }
        }

        carriedBall = null;
        carriedBallGrab = null;
        targetObject = null;

        // Reset waypoint and patrol state.
        currentWaypointIndex = 0;
        completedRouteLoops = 0;
        currentIdleType = 0;
        waitTimer = 0f;
        isWaiting = false;
        isPlayingRandomWaypointIdle = false;
        lastRandomIdleType = -1;
        currentContinuousLoop = false;
        currentIdleLoopCount = 1;
        enteredIdleAnimState = false;
        idleAnimSafetyTimer = 0f;

        // Reset sleep and toilet states.
        pendingSleepAfterWait = false;
        pendingPeeAfterWait = false;
        isSleeping = false;
        sleepTimer = 0f;
        isWakingUpFromSleep = false;
        wakeupTimer = 0f;
        enteredGetupState = false;
        pendingPeeAfterWakeUp = false;
        isApproachingLitterBox = false;
        isPeeing = false;
        peeTimer = 0f;
        nextPeeTimer = Random.Range(minPeeInterval, maxPeeInterval);

        // Reset ball interaction states.
        isChasing = false;
        isCarryingBall = false;
        isHeldByPlayer = false;
        wasApproachingHeldBall = false;
        pickupCooldownTimer = 0f;
        throwDetectionTimer = 0f;
        chaseTimeoutTimer = 0f;
        isSadIdle = false;
        sadIdleTimer = 0f;
        sadLookTarget = Vector3.zero;

        // Reset hunger and eating.
        isHungry = true;
        isBeggingForFood = false;
        hungryBegDelayTimer = Random.Range(minHungerCooldown, maxHungerCooldown);
        hungerTimer = 0f;
        isApproachingBowl = false;
        isEating = false;
        eatTimer = 0f;
        currentEatDuration = minEatDuration;

        // Reset petting and whistle states.
        isBeingPetted = false;
        wasBeingPetted = false;
        isCalledByWhistle = false;
        isAlertingOnWhistle = false;
        whistleAlertTimer = 0f;
        isWaitingAtWhistle = false;
        whistleTimer = 0f;

        // Restore the dog's original position.
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.Warp(initialPosition);
            agent.velocity = Vector3.zero;
            agent.speed = walkSpeed;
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
            animator.SetBool("IsSleeping", false);
            animator.SetBool("IsCarryingBall", false);
            animator.SetBool("IsMoving", false);
            animator.SetInteger("IdleType", 0);
            animator.SetFloat("Vert", 0f);
            animator.SetFloat("State", 0f);
        }

        // Start the patrol again from the first waypoint.
        if (agent != null && agent.isOnNavMesh &&
            waypoints != null && waypoints.Length > 0 &&
            waypoints[0] != null)
        {
            MoveToCurrentWaypoint();
        }

        Debug.Log($"{gameObject.name} has been reset.");
    }
}