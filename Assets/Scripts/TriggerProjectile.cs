using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] GameObject projectile, projectile1, projectile2;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            UpdateProjectile(projectile);
            UpdateProjectile(projectile1);
            UpdateProjectile(projectile2);
            Destroy(gameObject);
        }
    }

    void UpdateProjectile(GameObject project)
    {
            if (!project.IsDestroyed())
            {
                project.SetActive(true);
            }

    }
}
