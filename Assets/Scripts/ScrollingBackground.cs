using System;
using UnityEngine;

public class ScrllingBackgroud : MonoBehaviour
{
   private MeshRenderer meshRenderer;
   public float scrollSpeed = 1f;

   private void Awake()
   {
      meshRenderer = GetComponent<MeshRenderer>();
   }
   
   private void Update()
   {
      meshRenderer.material.mainTextureOffset += new Vector2(scrollSpeed * Time.deltaTime, 0);
   }
}
