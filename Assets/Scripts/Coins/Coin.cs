using UnityEngine;

public class Coin : MonoBehaviour
{
    float minSpeed = 200f;
    float maxSpeed = 250f;
    float rotationSpeed;
    private void Start()
    {
        rotationSpeed = Random.Range(minSpeed, maxSpeed);
    }
    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CoinsManager coins = other.GetComponent<CoinsManager>();
            if (coins != null)
            {
                coins.addCoins();
                Destroy(gameObject);
            }
        }
    }

}