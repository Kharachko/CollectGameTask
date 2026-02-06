using UnityEngine;

public class AutoDisable : MonoBehaviour
{
    private ParticleSystem _ps;

    void Awake()
    {
        _ps = GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        if (_ps != null)
        {
            _ps.Play();
            Invoke(nameof(DisableSelf), _ps.main.duration + 0.1f);
        }
        else
        {
            Invoke(nameof(DisableSelf), 1f);
        }
    }

    private void DisableSelf()
    {
        gameObject.SetActive(false); 
    }
}