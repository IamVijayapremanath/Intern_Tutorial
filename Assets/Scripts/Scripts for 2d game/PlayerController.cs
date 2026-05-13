
using UnityEngine;

namespace NewGame { 

public class PlayerController : MonoBehaviour
{
        public float speed = 5f;
        Rigidbody2D rb;
        Vector2 moveInput;

        void Start() { 
            rb = GetComponent<Rigidbody2D>(); 
        }

        void Update()
        {
            moveInput.x = Input.GetAxisRaw("Horizontal");
            moveInput.y = Input.GetAxisRaw("Vertical");
        }

        void FixedUpdate()
        {
            rb.MovePosition(rb.position + moveInput.normalized * speed * Time.fixedDeltaTime);
        }

        //public float interactRange = 3f;

        //void Update()
        //{
        //    if (Input.GetMouseButtonDown(0))
        //    {
        //        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //        RaycastHit hit;

        //        if (Physics.Raycast(ray, out hit, interactRange))
        //        {
        //            IInteractable interactableObj = hit.collider.GetComponent<IInteractable>();

        //            if (interactableObj != null)
        //            {
        //                interactableObj.Interact();
        //            }
        //        }
        //    }
        //}
    }

}
