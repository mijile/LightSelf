using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Scripting.APIUpdating;
using UnityGameFramework.Runtime;

public class CharacterControllerScript : MonoBehaviour
{
    public float walkSpeed;
    public Vector2 inputDirection;
    public Rigidbody2D rb;
    public bool isWalk=false;
    public SpriteRenderer spriteRenderer;
    public float interactionRadius;
    private DeskLogic deskLogic;
    private OutDoorLogic outDoorLogic;
    private BedTriggerLogic bedTriggerLogic;
    private StreetTalk streetTalk;
    private StairTalk stairTalk;
    private StreetTp streetTp;
    public LayerMask interactableLayer;
    


    private void Update()
    {
        if (TextManager.isRead || FakeLoadManager.isLoad) return;
        Move();
        if(Input.GetKeyDown  (KeyCode.F)) Interaction();
    }
    
    private void Interaction()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, interactionRadius, interactableLayer);
        if (hitColliders.Length > 0) {
            foreach (Collider2D col in hitColliders)
            {
                deskLogic = col.gameObject.GetComponent<DeskLogic>();
                if (deskLogic != null)
                {
                    deskLogic.OpenDiary();
                    break;
                }
                outDoorLogic = col.gameObject.GetComponent<OutDoorLogic>();
                if (outDoorLogic != null)
                {
                    outDoorLogic.ChangeToWork();
                    break;
                }
                streetTp = col.gameObject.GetComponent<StreetTp>();
                if (streetTp != null)
                {
                    streetTp.ToWork();
                    break;
                }
                bedTriggerLogic = col.gameObject.GetComponent<BedTriggerLogic>();
                if(bedTriggerLogic != null)
                {
                    bedTriggerLogic.LoadText();
                    break;
                }
                streetTalk = col.gameObject.GetComponent<StreetTalk>();
                if(streetTalk != null)
                {
                    streetTalk.LoadText();
                    break;
                }
                stairTalk = col.gameObject.GetComponent<StairTalk>();
                if (stairTalk != null)
                {
                    stairTalk.LoadText();
                    break;
                }
            }
        }
        Log.Debug(hitColliders.Length);
    }
    private void Move()
    {
        inputDirection = Vector2.zero;
        if (Input.GetKey(KeyCode.W))
        {
            inputDirection.y = 1;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            inputDirection.y = -1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputDirection.x = 1;
            spriteRenderer.flipX = true;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            inputDirection.x = -1;
            spriteRenderer.flipX = false;
        }
        if (Math.Abs(inputDirection.x) == 1 && Math.Abs(inputDirection.y) == 1)
        {
            inputDirection.x *= 0.7f;
            inputDirection.y *= 0.7f;
        }
        if (inputDirection != Vector2.zero)
        {
            isWalk = true;
        }
        transform.Translate(inputDirection * walkSpeed * Time.deltaTime);
    }
}
