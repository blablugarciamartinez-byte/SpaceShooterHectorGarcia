using System.Collections;
using System.Threading;
using Unity.Tutorials.Editor.Paragraphs;
using UnityEngine;

public class DropBomb : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private float timeToExplode = 5;
    private Animator anim;
    private bool waitSkipped = false;
    private bool hasExpanded = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(Explode());
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            SkipWait();
        }
    }

    IEnumerator Explode()
    {
        yield return new WaitForSeconds(timeToExplode);
        if (waitSkipped == false)
        {
            speed = 0;
            anim.SetBool("Explode", true);
            gameObject.transform.localScale *= 3f;
            hasExpanded = true;
        }
    }
    private void SkipWait()
    {
        waitSkipped = true;
        speed = 0;
        anim.SetBool("Explode", true);
        if (hasExpanded == false)
        {
            gameObject.transform.localScale *= 3f;
            hasExpanded = true;
        }
        
    }

    public void OnExplosionEnd()
    {
        Destroy(gameObject);
    }
}
