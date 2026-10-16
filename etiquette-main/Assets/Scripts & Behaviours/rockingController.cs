using System.Collections;
using UnityEngine;

// Runs before cameraControl so last frame's camera kick can be removed
// before cameraControl reads/sets the camera rotation.
[DefaultExecutionOrder(-100)]
public class rockingController : MonoBehaviour
{
    [Header("Speed-Based Swaying Motion")]
    [SerializeField] private float baseSwayAmount = 2f;      // Max degrees of Z-axis rotation at full speed
    [SerializeField] private float minSwayAmount = 0.2f;     // Min degrees when stationary/slow
    [SerializeField] private float baseSwaySpeed = 0.8f;     // Speed of swaying motion at full speed
    [SerializeField] private float minSwaySpeed = 0.1f;      // Min sway speed when stationary/slow
    [SerializeField] private bool enableSway = true;

    [Header("Speed-Based Ambient Random Jolts")]
    [SerializeField] private bool enableAmbientJolts = true;
    [SerializeField] private float baseJoltMinInterval = 1f;     // Minimum time between jolts at full speed
    [SerializeField] private float baseJoltMaxInterval = 4f;     // Maximum time between jolts at full speed
    [SerializeField] private float slowJoltMinInterval = 8f;     // Minimum time between jolts when slow
    [SerializeField] private float slowJoltMaxInterval = 20f;    // Maximum time between jolts when slow

    [Header("Ambient Jolt Strength")]
    [SerializeField] private Vector2 baseForwardBackwardRange = new Vector2(-0.4f, 0.3f);  // X-axis movement at full speed
    [SerializeField] private Vector2 baseUpDownRange = new Vector2(-0.2f, 0.5f);           // Y-axis movement at full speed
    [SerializeField] private Vector2 baseLeftRightRange = new Vector2(-0.3f, 0.3f);        // Z-axis movement at full speed
    [SerializeField] private float minJoltMultiplier = 0.1f;                                // Minimum jolt strength when slow

    [Header("Ambient Jolt Timing")]
    [SerializeField] private float ambientJoltDuration = 0.3f;
    [SerializeField] private AnimationCurve ambientJoltCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Sudden Jolt")]
    [SerializeField] private float suddenJoltDuration = 0.3f;
    [SerializeField] private Vector2 suddenJoltForwardBackward = new Vector2(-0.5f, 0.5f);
    [SerializeField] private Vector2 suddenJoltUpDown = new Vector2(-0.3f, 0.6f);
    [SerializeField] private Vector2 suddenJoltLeftRight = new Vector2(-0.4f, 0.4f);
    [SerializeField] public float suddenJoltStrength = 1f;
    [SerializeField] private AnimationCurve suddenJoltCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private float suddenJoltJiggleFrequency = 8f;   // How fast it oscillates
    [SerializeField] private float suddenJoltJiggleDamping = 4f;     // How quickly it dies out
    [SerializeField] private float suddenJoltJiggleDuration = 0.8f;

    [Header("Random Sudden Jolt Timer")]
    [SerializeField] private float suddenJoltMinInterval = 5f;
    [SerializeField] private float suddenJoltMaxInterval = 40f;

    [Header("References")]
    public GameObject tcObj;
    public GameObject cameraObj;

    [Header("Camera Counter-Motion (position)")]
    [SerializeField] private bool enableCameraCounterMotion = true;
    [Tooltip("Empty parent of the camera that nothing else moves. Required for the position effect.")]
    [SerializeField] private Transform cameraRockTarget;
    [SerializeField] private float cameraCounterMultiplier = 0.5f;   // 1 = exact opposite of the carriage jolt
    [SerializeField] private float cameraSuddenJoltBoost = 1f;       // Extra scaling for sudden jolts only

    [Header("Camera Rotational Kick")]
    [SerializeField] private bool enableCameraRotationKick = true;
    [SerializeField] private float kickPitchPerUnit = 4f;    // Degrees of pitch per unit of jolt (up/down + forward/back)
    [SerializeField] private float kickRollPerUnit = 6f;     // Degrees of roll per unit of sideways jolt
    [SerializeField] private float kickYawPerUnit = 1.5f;    // Degrees of yaw per unit of sideways jolt
    [SerializeField] private float maxKickDegrees = 4f;      // Safety clamp on each axis
    [Tooltip("Flip these to -1 if the kick tilts the wrong way.")]
    [SerializeField] private Vector3 kickAxisSigns = new Vector3(1f, 1f, 1f); // pitch, yaw, roll

    private TrainControl tc;
    private cameraControl cc;

    // Original transform state
    private Vector3 originalPosition;
    private Vector3 originalRotation;
    private float swayOffset;

    // Cached speed data
    private float currentSpeedPercentage;
    private float currentSwayAmount;
    private float currentSwaySpeed;

    // Ambient jolt state
    private float nextAmbientJoltTime;
    private bool isAmbientJolting = false;
    private float ambientJoltStartTime;
    private Vector3 ambientJoltTargetOffset;
    private Vector3 currentAmbientJoltOffset;

    // Sudden jolt state
    private Vector3 suddenJoltTargetOffset;
    private Vector3 currentSuddenJoltOffset;
    private Coroutine suddenJoltCoroutine;

    private float jolttimer = 10f;

    // Camera effect state
    private Vector3 pivotOriginalLocalPos;
    private bool pivotCached;
    private Quaternion lastCameraKick = Quaternion.identity;

    private void Start()
    {
        if (cameraObj != null) cc = cameraObj.GetComponent<cameraControl>();
        if (tcObj != null) tc = tcObj.GetComponent<TrainControl>();

        originalPosition = transform.localPosition;
        originalRotation = transform.localEulerAngles;

        // Randomize sway phase so multiple carriages don't sync
        swayOffset = Random.Range(0f, Mathf.PI * 2f);

        if (cameraRockTarget != null)
        {
            pivotOriginalLocalPos = cameraRockTarget.localPosition;
            pivotCached = true;
        }

        UpdateSpeedPercentage();
        ScheduleNextAmbientJolt();
    }

    private void Update()
    {
        // Remove last frame's rotational kick BEFORE cameraControl runs,
        // so it never feeds back into the camera's own rotation logic.
        RemoveCameraKick();

        // Randomised sudden jolting
        if (tc != null && tc.trainCurrentSpeed > 0)
        {
            if (jolttimer > 0f)
            {
                jolttimer -= Time.deltaTime;
            }
            else
            {
                SuddenJolt();
                jolttimer = Random.Range(suddenJoltMinInterval, suddenJoltMaxInterval);
            }
        }

        UpdateSpeedPercentage();

        bool allowAmbientMotion = cc != null && cc.outAmount > 0f;
        bool trainMovingEnoughForAmbient = tc != null && tc.trainCurrentSpeed > 2f;

        // SWAY: only when outAmount > 0 and train is moving enough
        if (enableSway && allowAmbientMotion && trainMovingEnoughForAmbient)
        {
            UpdateSway();
        }
        else
        {
            ResetRotation();
        }

        // AMBIENT RANDOM JOLTS: only when outAmount > 0 and train is moving enough
        if (enableAmbientJolts && allowAmbientMotion && trainMovingEnoughForAmbient)
        {
            UpdateAmbientJoltTrigger();
            UpdateAmbientJoltPlayback();
        }
        else
        {
            StopAmbientJolt();
        }

        // Sudden jolts are driven by their coroutine and always run.

        ApplyMotion();
    }

    // Runs after cameraControl has finished positioning/rotating the camera.
    private void LateUpdate()
    {
        Vector3 joltLocal = currentAmbientJoltOffset + (currentSuddenJoltOffset * cameraSuddenJoltBoost);

        // Jolt offsets live in this object's parent space; convert to world space once
        Vector3 joltWorld = transform.parent != null
            ? transform.parent.TransformVector(joltLocal)
            : joltLocal;

        ApplyCameraCounterMotion(joltWorld);
        ApplyCameraKick(joltWorld);
    }

    // ---------------------------------------------------------------
    // Camera effects
    // ---------------------------------------------------------------

    private void ApplyCameraCounterMotion(Vector3 joltWorld)
    {
        if (cameraRockTarget == null) return;

        if (!pivotCached)
        {
            pivotOriginalLocalPos = cameraRockTarget.localPosition;
            pivotCached = true;
        }

        Vector3 offsetLocal = Vector3.zero;

        if (enableCameraCounterMotion)
        {
            Vector3 counterWorld = -joltWorld * cameraCounterMultiplier;

            offsetLocal = cameraRockTarget.parent != null
                ? cameraRockTarget.parent.InverseTransformVector(counterWorld)
                : counterWorld;
        }

        cameraRockTarget.localPosition = pivotOriginalLocalPos + offsetLocal;
    }

    private void ApplyCameraKick(Vector3 joltWorld)
    {
        if (cameraObj == null) return;

        if (!enableCameraRotationKick)
        {
            lastCameraKick = Quaternion.identity;
            return;
        }

        Transform cam = cameraObj.transform;

        // Express the jolt in camera space so "forward", "up" and "right" match what the player sees
        Vector3 local = cam.InverseTransformVector(joltWorld);

        float pitch = (local.y * kickPitchPerUnit + local.z * kickPitchPerUnit * 0.5f) * kickAxisSigns.x;
        float yaw   = local.x * kickYawPerUnit * kickAxisSigns.y;
        float roll  = -local.x * kickRollPerUnit * kickAxisSigns.z;

        pitch = Mathf.Clamp(pitch, -maxKickDegrees, maxKickDegrees);
        yaw   = Mathf.Clamp(yaw, -maxKickDegrees, maxKickDegrees);
        roll  = Mathf.Clamp(roll, -maxKickDegrees, maxKickDegrees);

        lastCameraKick = Quaternion.Euler(pitch, yaw, roll);
        cam.rotation = cam.rotation * lastCameraKick;
    }

    private void RemoveCameraKick()
    {
        if (cameraObj == null || lastCameraKick == Quaternion.identity) return;

        cameraObj.transform.rotation = cameraObj.transform.rotation * Quaternion.Inverse(lastCameraKick);
        lastCameraKick = Quaternion.identity;
    }

    private void OnDisable()
    {
        RemoveCameraKick();
    }

    // ---------------------------------------------------------------
    // Speed / sway
    // ---------------------------------------------------------------

    private void UpdateSpeedPercentage()
    {
        if (tc != null && tc.trainTopSpeed > 0f)
        {
            currentSpeedPercentage = Mathf.Clamp01(tc.trainCurrentSpeed / tc.trainTopSpeed);
        }
        else
        {
            currentSpeedPercentage = 0.5f;
        }

        currentSwayAmount = Mathf.Lerp(minSwayAmount, baseSwayAmount, currentSpeedPercentage);
        currentSwaySpeed = Mathf.Lerp(minSwaySpeed, baseSwaySpeed, currentSpeedPercentage);
    }

    private void UpdateSway()
    {
        float primarySway = Mathf.Sin((Time.time + swayOffset) * currentSwaySpeed) * currentSwayAmount;
        float secondarySway = Mathf.Sin((Time.time + swayOffset) * currentSwaySpeed * 1.7f) * (currentSwayAmount * 0.3f);
        float totalSway = primarySway + secondarySway;

        transform.localRotation = Quaternion.Euler(
            originalRotation.x,
            originalRotation.y,
            originalRotation.z + totalSway
        );
    }

    private void ResetRotation()
    {
        transform.localRotation = Quaternion.Euler(originalRotation);
    }

    // ---------------------------------------------------------------
    // Ambient jolts
    // ---------------------------------------------------------------

    private void UpdateAmbientJoltTrigger()
    {
        if (!isAmbientJolting && Time.time >= nextAmbientJoltTime)
        {
            StartAmbientJolt();
        }
    }

    private void StartAmbientJolt()
    {
        isAmbientJolting = true;
        ambientJoltStartTime = Time.time;

        float joltMultiplier = Mathf.Lerp(minJoltMultiplier, 1f, currentSpeedPercentage);

        ambientJoltTargetOffset = new Vector3(
            Random.Range(baseForwardBackwardRange.x, baseForwardBackwardRange.y) * joltMultiplier,
            Random.Range(baseUpDownRange.x, baseUpDownRange.y) * joltMultiplier,
            Random.Range(baseLeftRightRange.x, baseLeftRightRange.y) * joltMultiplier
        );
    }

    private void UpdateAmbientJoltPlayback()
    {
        if (!isAmbientJolting)
        {
            currentAmbientJoltOffset = Vector3.zero;
            return;
        }

        float progress = (Time.time - ambientJoltStartTime) / Mathf.Max(0.0001f, ambientJoltDuration);

        if (progress >= 1f)
        {
            isAmbientJolting = false;
            currentAmbientJoltOffset = Vector3.zero;
            ScheduleNextAmbientJolt();
            return;
        }

        currentAmbientJoltOffset = EvaluatePingPongJolt(
            ambientJoltTargetOffset,
            progress,
            ambientJoltCurve
        );
    }

    private void StopAmbientJolt()
    {
        isAmbientJolting = false;
        currentAmbientJoltOffset = Vector3.zero;
    }

    private void ScheduleNextAmbientJolt()
    {
        float minInterval = Mathf.Lerp(slowJoltMinInterval, baseJoltMinInterval, currentSpeedPercentage);
        float maxInterval = Mathf.Lerp(slowJoltMaxInterval, baseJoltMaxInterval, currentSpeedPercentage);

        nextAmbientJoltTime = Time.time + Random.Range(minInterval, maxInterval);
    }

    // ---------------------------------------------------------------
    // Sudden jolts
    // ---------------------------------------------------------------

    public void SuddenJolt(float strengthOverride = -1f, float durationOverride = -1f)
    {
        float strength = strengthOverride >= 0f ? strengthOverride : suddenJoltStrength;
        float duration = durationOverride > 0f ? durationOverride : suddenJoltDuration;

        suddenJoltTargetOffset = new Vector3(
            Random.Range(suddenJoltForwardBackward.x, suddenJoltForwardBackward.y) * strength,
            Random.Range(suddenJoltUpDown.x, suddenJoltUpDown.y) * strength,
            Random.Range(suddenJoltLeftRight.x, suddenJoltLeftRight.y) * strength
        );

        if (suddenJoltCoroutine != null)
            StopCoroutine(suddenJoltCoroutine);

        suddenJoltCoroutine = StartCoroutine(SuddenJoltThenJiggle(duration));
    }

    private IEnumerator SuddenJoltThenJiggle(float duration)
    {
        float elapsed = 0f;

        // Phase 1: out and back
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            currentSuddenJoltOffset = EvaluatePingPongJolt(suddenJoltTargetOffset, progress, suddenJoltCurve);
            yield return null;
        }

        // Phase 2: damped jiggle
        elapsed = 0f;
        Vector3 jiggleAxis = suddenJoltTargetOffset.normalized * (suddenJoltTargetOffset.magnitude * 0.5f);

        while (elapsed < suddenJoltJiggleDuration)
        {
            elapsed += Time.deltaTime;
            float damped = Mathf.Exp(-suddenJoltJiggleDamping * elapsed)
                         * Mathf.Sin(suddenJoltJiggleFrequency * elapsed);

            float fadeOut = 1f - Mathf.Clamp01((elapsed - suddenJoltJiggleDuration * 0.8f) / (suddenJoltJiggleDuration * 0.2f));

            currentSuddenJoltOffset = jiggleAxis * damped * fadeOut;
            yield return null;
        }

        currentSuddenJoltOffset = Vector3.zero;
        suddenJoltCoroutine = null;
    }

    private Vector3 EvaluatePingPongJolt(Vector3 targetOffset, float progress, AnimationCurve curve)
    {
        progress = Mathf.Clamp01(progress);

        if (progress <= 0.5f)
        {
            float outward01 = progress / 0.5f;
            float curved = curve.Evaluate(outward01);
            return Vector3.LerpUnclamped(Vector3.zero, targetOffset, curved);
        }
        else
        {
            float return01 = (progress - 0.5f) / 0.5f;
            float curved = curve.Evaluate(return01);
            return Vector3.LerpUnclamped(targetOffset, Vector3.zero, curved);
        }
    }

    private void ApplyMotion()
    {
        transform.localPosition = originalPosition + currentAmbientJoltOffset + currentSuddenJoltOffset;
    }

    // ---------------------------------------------------------------
    // Public API
    // ---------------------------------------------------------------

    public void SetSwayEnabled(bool enabled)
    {
        enableSway = enabled;

        if (!enabled)
        {
            ResetRotation();
        }
    }

    public void SetAmbientJoltsEnabled(bool enabled)
    {
        enableAmbientJolts = enabled;

        if (!enabled)
        {
            StopAmbientJolt();
            transform.localPosition = originalPosition + currentSuddenJoltOffset;
        }
        else
        {
            ScheduleNextAmbientJolt();
        }
    }

    public void SetCameraEffectsEnabled(bool enabled)
    {
        enableCameraCounterMotion = enabled;
        enableCameraRotationKick = enabled;
    }

    public void TriggerManualAmbientJolt()
    {
        if (enableAmbientJolts && !isAmbientJolting)
        {
            StartAmbientJolt();
        }
    }

    public float GetCurrentSpeedPercentage()
    {
        return currentSpeedPercentage;
    }

    public void ResetMotion()
    {
        StopAmbientJolt();

        if (suddenJoltCoroutine != null)
        {
            StopCoroutine(suddenJoltCoroutine);
            suddenJoltCoroutine = null;
        }

        currentSuddenJoltOffset = Vector3.zero;

        transform.localPosition = originalPosition;
        transform.localRotation = Quaternion.Euler(originalRotation);

        RemoveCameraKick();
        if (cameraRockTarget != null && pivotCached)
            cameraRockTarget.localPosition = pivotOriginalLocalPos;

        ScheduleNextAmbientJolt();
    }
}