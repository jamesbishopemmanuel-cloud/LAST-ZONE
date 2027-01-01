using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LastZoneBotController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3.2f;
    private CharacterController controller;
    private Vector3 destination;
    private float repickTime;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        PickDestination();
    }

    private void Update()
    {
        repickTime -= Time.deltaTime;
        Vector3 direction = destination - transform.position;
        direction.y = 0f;
        if (repickTime <= 0f || direction.magnitude < 1.5f)
        {
            PickDestination();
            direction = destination - transform.position;
            direction.y = 0f;
        }

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();
            controller.Move(direction * moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 5f * Time.deltaTime);
        }
    }

    private void PickDestination()
    {
        destination = new Vector3(Random.Range(-32f, 32f), 1f, Random.Range(-32f, 32f));
        repickTime = Random.Range(2f, 5f);
    }
}
