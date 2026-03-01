using UnityEngine;
using UnityEngine.InputSystem;
using RPG.Movement;
using RPG.Combat;

namespace RPG.Control
{
    public class PlayerController : MonoBehaviour
    {
        private InputAction mousePositionAction;
        private InputAction mouseClickAction;

        private void OnEnable()
        {
            mousePositionAction = new InputAction(binding: "<Mouse>/position");
            mousePositionAction.Enable();

            mouseClickAction = new InputAction(binding: "<Mouse>/leftButton");
            mouseClickAction.Enable();
        }

        private void OnDisable()
        {
            mousePositionAction.Disable();
            mouseClickAction.Disable();
        }

        private void Update()
        {
            if (InteractWithCombat()) return;
            if (InteractWithMovement()) return;
        }

        private bool InteractWithCombat()
        {
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());
            foreach (RaycastHit hit in hits)
            {
                CombatTarget target = hit.transform.GetComponent<CombatTarget>();
                if (target == null) continue;

                if (!GetComponent<Fighter>().CanAttack(target.gameObject))
                {
                    continue;
                }

                if (mouseClickAction.WasPressedThisFrame())
                {
                    GetComponent<Fighter>().Attack(target.gameObject);
                }
                return true;
            }
            return false;
        }

        private bool InteractWithMovement()
        {
            RaycastHit hit;
            bool hasHit = Physics.Raycast(GetMouseRay(), out hit);
            if (hasHit)
            {
                if (mouseClickAction.IsPressed())
                {
                    GetComponent<Mover>().StartMoveAction(hit.point);
                }
                return true;
            }
            return false;
        }

        private Ray GetMouseRay()
        {
            return Camera.main.ScreenPointToRay(mousePositionAction.ReadValue<Vector2>());
        }
    }
}