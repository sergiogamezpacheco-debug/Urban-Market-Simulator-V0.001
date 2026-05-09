using UnityEngine;

[RequireComponent(typeof(Animator))]
public class IdleRandomizer : MonoBehaviour
{
    [Tooltip("Escribe aquí los nombres EXACTOS de los estados en el Animator (ej: Idle_1, Idle_2, Idle_3)")]
    public string[] idleStateNames;

    [Header("Tiempos")]
    [Tooltip("Tiempo mínimo antes de cambiar de idle")]
    public float minHoldTime = 3f;
    [Tooltip("Tiempo máximo antes de cambiar de idle")]
    public float maxHoldTime = 7f;

    [Header("Transición")]
    [Tooltip("Duración del cross-fade entre idles")]
    public float crossFadeDuration = 0.25f;

    private Animator anim;
    private int currentIndex = -1;
    private float nextSwitchTime;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void OnEnable()
    {
        if (idleStateNames != null && idleStateNames.Length > 0)
        {
            // Empezar en un idle aleatorio
            currentIndex = Random.Range(0, idleStateNames.Length);
            anim.Play(idleStateNames[currentIndex], 0, 0f);
            ScheduleNext();
        }
    }

    void Update()
    {
        if (idleStateNames == null || idleStateNames.Length <= 1) return;

        if (Time.time >= nextSwitchTime)
        {
            int next = currentIndex;
            // Evitar repetir el mismo dos veces seguidas
            int safety = 0;
            while (next == currentIndex && safety < 10)
            {
                next = Random.Range(0, idleStateNames.Length);
                safety++;
            }

            // Transición suave al siguiente idle
            anim.CrossFadeInFixedTime(idleStateNames[next], crossFadeDuration, 0);

            currentIndex = next;
            ScheduleNext();
        }
    }

    void ScheduleNext()
    {
        nextSwitchTime = Time.time + Random.Range(minHoldTime, maxHoldTime);
    }
}
