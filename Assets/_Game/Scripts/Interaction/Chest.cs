using System.Collections;
using UnityEngine;

namespace SevenKeys
{
    public class Chest : MonoBehaviour, IInteractable
    {
        public Transform lid;
        public Gem gem = Gem.Bang;
        public bool Available { get; private set; } = true;
        public string Prompt => "Giữ E    /    Mở rương";
        public float HoldSeconds => 1;

        public void Use()
        {
            var game = GameManager.Current;
            if (!Available || !game.CanAct || !game.Gems.Collect(gem)) return;
            Available = false;
            lid.localRotation = Quaternion.Euler(70, 0, 0);
            string name = DragonPuzzle.Names[(int)gem];
            game.Notify(game.Gems.Collected == DragonPuzzle.Count
                ? "Đủ 7 ngọc rồng   •   Tới cổng phía Bắc" : "Đã nhận ngọc " + name);
            StartCoroutine(Reveal());
        }

        IEnumerator Reveal()
        {
            var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            orb.name = "Ngọc " + DragonPuzzle.Names[(int)gem];
            orb.GetComponent<Collider>().enabled = false;
            orb.transform.SetParent(transform, false);
            var renderer = orb.GetComponent<Renderer>();
            renderer.sharedMaterial = lid.GetComponentInChildren<Renderer>().sharedMaterial;
            var properties = new MaterialPropertyBlock();
            properties.SetColor("_BaseColor", GemArt.Tint(gem) * 1.6f);
            properties.SetFloat("_Smoothness", .92f);
            renderer.SetPropertyBlock(properties);
            for (float t = 0; t < 1.9f; t += Time.deltaTime)
            {
                orb.transform.localPosition = new Vector3(0, .65f + .72f * Mathf.SmoothStep(0, 1, t * 2), -.1f);
                orb.transform.localScale = Vector3.one * (.38f * Mathf.Clamp01((1.9f-t)*3));
                yield return null;
            }
            Destroy(orb);
        }
    }
}
