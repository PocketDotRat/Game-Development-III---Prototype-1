using UnityEngine;

public class MoveForwards : MonoBehaviour
{
    [SerializeField] private float projectileSpeed;
    [SerializeField] private float outOfBounds;
    [SerializeField] private bool isAnimal;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * projectileSpeed);

        if (transform.position.z > outOfBounds) Destroy(gameObject);
        if (transform.position.z < -outOfBounds) 
        {
            if (isAnimal) WinLoseHandler.Instance.LoseGame();
            Destroy(gameObject); 
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(other.gameObject);
        Destroy(gameObject);
    }


    // Tells the roundManager that an animal has been destroyed
    private void OnDestroy()
    {
        if (isAnimal) RoundManager.Instance.DecreaseCounter();
    }
}
