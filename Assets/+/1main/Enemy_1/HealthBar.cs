using UnityEngine;
using UnityEngine.UI;

namespace Ilumisoft.HealthSystem.UI
{

    public class Healthbar : MonoBehaviour
    {
        [field: SerializeField]
        public EnemyHealth Health { get; set; }

        [SerializeField] private Canvas canvas;
        [SerializeField] private Image fillImage;

        [SerializeField]
        private bool hideEmpty = false;

        [SerializeField]
        private bool alignWithCamera = false;

        [SerializeField, Min(0.1f)]
        private float changeSpeed = 100f;

        private float currentValue;

        protected virtual void Reset()
        {
            if (Health == null)
            {
                Health = GetComponentInParent<EnemyHealth>();
            }
        }

        private void Start()
        {
            if (Health != null)
                currentValue = Health.CurrentHealth;
        }

        private void Update()
        {
            if (Health == null)
                return;

            if (alignWithCamera && Camera.main != null)
            {
                AlignWithCamera();
            }

            currentValue = Mathf.MoveTowards(currentValue, Health.CurrentHealth, Time.deltaTime * changeSpeed);

            UpdateFillbar();
            UpdateVisibility();
        }

        private void AlignWithCamera()
        {
            transform.forward = Camera.main.transform.forward;
        }

        private void UpdateFillbar()
        {
            float value = Mathf.InverseLerp(0f, Health.MaxHealth, currentValue);
            fillImage.fillAmount = value;
        }

        private void UpdateVisibility()
        {
            float value = fillImage.fillAmount;

            if (canvas == null)
                return;

            if (Mathf.Approximately(value, 0f))
            {
                if (hideEmpty && canvas.gameObject.activeSelf)
                    canvas.gameObject.SetActive(false);
            }
            else if (!canvas.gameObject.activeSelf)
            {
                canvas.gameObject.SetActive(true);
            }
        }
    }
}