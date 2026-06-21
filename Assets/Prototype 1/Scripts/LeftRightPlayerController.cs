using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LeftRightPlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float moveLimit;

    [Header("Attack")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawn;
    [SerializeField] private TextMeshProUGUI ammoLabel;
    [SerializeField] private float ammoRegenSpeed;
    [SerializeField] private int ammoCountMax;

    private int ammoCount;
    private Vector2 moveInput;

    private void Start()
    {
        ammoCount = ammoCountMax;
        ammoLabel.text = $"Ammo: {ammoCount} / {ammoCountMax}";
        InvokeRepeating("RegenerateAmmo", ammoRegenSpeed, ammoRegenSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * moveInput.x * Time.deltaTime * moveSpeed);

        if (transform.position.x > moveLimit) transform.position = new Vector3(moveLimit, transform.position.y, transform.position.z);
        if (transform.position.x < -moveLimit) transform.position = new Vector3(-moveLimit, transform.position.y, transform.position.z);
    }

    private void OnMove(InputValue _inputValue)
    {
        moveInput = _inputValue.Get<Vector2>();
    }

    private void OnAttack(InputValue _inputValue) 
    {
        FireProjectile();

        // Resets the level if the player won or lost 
        WinLoseHandler.Instance.RestartLevel();
    }

    private void FireProjectile()
    {
        if (ammoCount > 0) 
        {
            ammoCount--;
            Instantiate(projectilePrefab, projectileSpawn.position, projectilePrefab.transform.rotation);
            ammoLabel.text = $"Ammo: {ammoCount} / {ammoCountMax}";
        }
    }

    // Regens ammo by 1 every ammoRegenSpeed
    private void RegenerateAmmo()
    {
        ammoCount++;
        if (ammoCount > ammoCountMax) ammoCount = ammoCountMax;
        ammoLabel.text = $"Ammo: {ammoCount} / {ammoCountMax}";
    }
}
