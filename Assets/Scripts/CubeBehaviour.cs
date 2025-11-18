using UnityEngine;
using UnityEngine.EventSystems;

public class CubeBehaviour : MonoBehaviour, IPointerClickHandler
{
    public Renderer meshRenderer;
    public ParticleSystem successParticles;
    public ParticleSystem errorParticles;
    public AudioSource audioSource;
    public AudioClip successClip;
    public AudioClip errorClip;

    private string colorName;
    public string ColorName => colorName;

    private void Reset()
    {
        if (meshRenderer == null)
            meshRenderer = GetComponent<Renderer>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void Init(NamedColor namedColor)
    {
        colorName = namedColor.name;

        if (meshRenderer != null)
        {
            meshRenderer.material.color = namedColor.color;
        }
    }

    // Quand on touche le cube
    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnCubeTapped(this);
        }
    }

    public void PlaySuccessFX()
    {
        if (successParticles != null) successParticles.Play();
        if (audioSource != null && successClip != null) audioSource.PlayOneShot(successClip);
    }

    public void PlayErrorFX()
    {
        if (errorParticles != null) errorParticles.Play();
        if (audioSource != null && errorClip != null) audioSource.PlayOneShot(errorClip);
    }
    private void Update()
{
    // petite rotation lente pour un effet plus vivant
    transform.Rotate(0f, 20f * Time.deltaTime, 0f, Space.World);
}

}
