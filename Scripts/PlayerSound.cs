using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] private float stepSoundRate = 0.35f;

    private float stepSoundTimer = 0f;
    private PlayerInputSet inputSet;

    private void Awake()
    {
        inputSet = new PlayerInputSet();
    }

    private void OnEnable()
    {
        if (inputSet != null) inputSet.Enable();
    }

    private void OnDisable()
    {
        if (inputSet != null) inputSet.Disable();
    }

    private void Update()
    {
        if (inputSet == null) return;
        Vector2 move = inputSet.Player.Movement.ReadValue<Vector2>();
        if (move.sqrMagnitude < 0.01f)
        {
            stepSoundTimer = 0f;
            return;
        }

        stepSoundTimer += Time.deltaTime;
        if (stepSoundTimer < stepSoundRate) return;

        stepSoundTimer = 0f;
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayStepSound(transform.position);
        }
    }
}
