using UnityEngine;
using GameLogic;
using UnityEngine.EventSystems;
public class DoubleClickLogic : MonoBehaviour
{
    public float doubleClickTime = 0.3f;
    private float lastClickTime;

    [SerializeField] private DescriptionStructures3D description3DPrefab; // Префаб
    private DescriptionStructures3D descriptionComponent; // Живий екземпляр у сцені

    void Start()
    {
        // Створюємо копію з префаба і зберігаємо посилання
        descriptionComponent = Instantiate(description3DPrefab, transform);
        descriptionComponent.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Перевірка чи по UI
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            
            float timeSinceLastClick = Time.time - lastClickTime;
            lastClickTime = Time.time;

           
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            { 
                var structure = hit.collider.GetComponent<Structure>();

                if (structure == null && descriptionComponent._isActive) 
                    descriptionComponent.HideDescriptionStructures();
                
                else if (timeSinceLastClick <= doubleClickTime && structure != null)
                {
                    StartCoroutine(descriptionComponent.ShowDescriptionStructures(structure,hit.collider.transform));
                    Debug.Log(hit.collider.name);
                }
            }
        }
    }
}
