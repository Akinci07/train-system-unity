using System.Net.Mime;
using TMPro;
using UnityEngine;

public class TrainController : MonoBehaviour
{
    [Header("Tren Fizik Değerleri")]
    [SerializeField] private float maxSpeed = 100.0f;
    [SerializeField] private float accelerationRate = 0.5f;
    [SerializeField] private float brakeForce = 2.0f;
    [SerializeField] private float rollingResistance = 0.1f;
    public Vector3 TrainVelocity { get; private set; }
    private Rigidbody rb;
    private Vector3 lastPos;
    
    [Header("VİTES AYARLARI")]
    [SerializeField] private int currentGear = 1;   // 1 ileri, -1 geri, 0 boş
    [SerializeField] private int maxGear = 1;
    [SerializeField] private int minGear = -1;
    
    [Header("Anlık Durum ve Kontroller")]
    public float currentSpeed = 0.0f;

    [Tooltip("Gaz BASINCI (0.0 - 1.0)")]
    private float throttleInput = 0.0f;

    [Tooltip("Fren (0.0 - 1.0)")]
    private float brakeInput = 0.0f;

    [Header("Kontrol Durumu")]
    public bool isControlledByPlayer = false;

    [Header("Runtime Values")]
    public float speed;
    public float throttle => throttleInput;
    public bool braking => brakeInput > 0.01f;
    
    [Header("Yakıt")]
    [SerializeField] private float maxFuel = 100f;
    [SerializeField] private float fuelConsumptionRate = 0.2f; // gaz başına
    [SerializeField] private float idleFuelConsumption = 0.02f;
    
    [SerializeField] float coalBurnRate = 2f;
    [SerializeField] float steamBuildRate = 5f;
    
    [SerializeField] float coal = 100f;
    [SerializeField] float water = 100f;

    [SerializeField] float steamPressure = 0f;
    [SerializeField] float maxSteamPressure = 100f;
    public float currentFuel;
    
    [Header("Ağırlık")]
    [SerializeField] private float baseMass = 10000f;
    [SerializeField] private float wagonMass = 3000f;
    [SerializeField] private int wagonCount = 3;
    
    [Header("Fuel System")]
    public float maxCoal = 100f;
    public float maxWater = 100f;
    public float TotalMass => baseMass + wagonMass * wagonCount;
    
    [Header("Spline System")]
    [SerializeField] TrainSplineFollower splineFollower;
    void Start()
    {
        currentFuel = maxFuel;

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        
        BurnCoal();

        if (!isControlledByPlayer) return;

        currentFuel  -= idleFuelConsumption * Time.deltaTime;
        
        if (currentFuel <= 0f)
        {
            throttleInput = 0f;
            currentFuel = 0f;
        }
        // --------------------
        // GAZ BASINCI (0 - 1)
        // --------------------
        if (Input.GetKeyDown(KeyCode.U))
            throttleInput += 0.1f;

        if (Input.GetKeyDown(KeyCode.J))
            throttleInput -= 0.1f;

        throttleInput = Mathf.Clamp01(throttleInput); // ✅ -1 tamamen silindi

        // --------------------
        // FREN
        // --------------------
        if (Input.GetKeyDown(KeyCode.H))
            brakeInput += 0.1f;

        if (Input.GetKeyDown(KeyCode.K))
            brakeInput -= 0.1f;

        brakeInput = Mathf.Clamp01(brakeInput);

        // --------------------
        // VİTES SİSTEMİ
        // --------------------
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentGear = 1;   // İleri
        if (Input.GetKeyDown(KeyCode.Alpha0)) currentGear = 0;   // Boş
        if (Input.GetKeyDown(KeyCode.Alpha2)) currentGear = -1;  // Geri

        currentGear = Mathf.Clamp(currentGear, minGear, maxGear);
        
    }

    private void FixedUpdate()
    {
        
        if (!isControlledByPlayer)
            return;

        if (steamPressure <= 0f)
            return;
        
      
        float massFactor = baseMass / TotalMass;

        currentSpeed += (throttleInput * accelerationRate * massFactor * currentGear) * Time.fixedDeltaTime;
        
        // Fren
        if (brakeInput > 0f)
        {
            float effectiveBrake =
                brakeForce * (baseMass / TotalMass);

            float brakeAmount =
                brakeInput * effectiveBrake * Time.fixedDeltaTime;

            if (Mathf.Abs(currentSpeed) <= brakeAmount)
                currentSpeed = 0f;
            else
                currentSpeed -= Mathf.Sign(currentSpeed) * brakeAmount;

        }

        // Sürtünme
        currentSpeed = Mathf.MoveTowards(
            currentSpeed,
            0f,
            rollingResistance * Time.fixedDeltaTime
        );

        // Hız sınırı
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);

        if (Mathf.Abs(currentSpeed) < 0.01f)
            currentSpeed = 0f;

        // Hareket
        splineFollower.distance += currentSpeed * Time.fixedDeltaTime;

        TrainVelocity = (transform.position - lastPos) / Time.fixedDeltaTime;
        lastPos = transform.position;
        
        float fuelUsed =
            (throttleInput > 0f
                ? throttleInput * fuelConsumptionRate
                : idleFuelConsumption)
            * Time.fixedDeltaTime;

        currentFuel -= fuelUsed;
        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);

    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }
    
    public string GetGearText()
    {
        if (currentGear > 0) return "Forward";
        if (currentGear < 0) return "Reverse";
        return "Neutral";
    }
    
    void BurnCoal()
    {
        if (!isControlledByPlayer)
            return;
        
        if (coal <= 0 || water <= 0) return;

        coal -= coalBurnRate * Time.deltaTime;
        steamPressure += steamBuildRate * Time.deltaTime;
        steamPressure = Mathf.Clamp(steamPressure, 0, maxSteamPressure);
    }
    
    public void AddCoal(float amount)
    {
        coal = Mathf.Clamp(coal + amount, 0f, maxCoal);
    }

    public void AddWater(float amount)
    {
        water = Mathf.Clamp(water + amount, 0f, maxWater);
    }
    
}
