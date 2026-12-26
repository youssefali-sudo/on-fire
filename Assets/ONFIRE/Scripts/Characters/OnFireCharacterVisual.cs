using UnityEngine;

namespace ONFIRE.Characters
{
    /// <summary>Creates a clean placeholder operator from Unity primitives.
    /// Replace this visual builder with authored rigged models when art assets are ready.</summary>
    public class OnFireCharacterVisual : MonoBehaviour
    {
        private Transform visualRoot;
        private GameObject[] generated;

        public void Build(OnFireCharacter character, OnFireOutfit outfit)
        {
            if (visualRoot != null) Destroy(visualRoot.gameObject);
            var root = new GameObject("ONFIRE_CharacterVisual");
            visualRoot = root.transform;
            visualRoot.SetParent(transform, false);
            generated = new GameObject[0];

            var skin = new Color(.72f,.53f,.4f);
            var jacket = MakeMaterial(outfit.jacket);
            var pants = MakeMaterial(outfit.trousers);
            var trim = MakeMaterial(outfit.accent);
            var face = MakeMaterial(skin);
            var dark = MakeMaterial(new Color(.07f,.08f,.1f));

            Part("Torso", PrimitiveType.Capsule, new Vector3(0,1.35f,0), new Vector3(.72f,.58f,.38f), jacket);
            Part("Head", PrimitiveType.Sphere, new Vector3(0,2.12f,0), new Vector3(.34f,.38f,.34f), face);
            Part("Helmet", PrimitiveType.Sphere, new Vector3(0,2.29f,0), new Vector3(.39f,.22f,.39f), dark);
            Part("LeftLeg", PrimitiveType.Capsule, new Vector3(-.2f,.55f,0), new Vector3(.25f,.55f,.27f), pants);
            Part("RightLeg", PrimitiveType.Capsule, new Vector3(.2f,.55f,0), new Vector3(.25f,.55f,.27f), pants);
            Part("LeftArm", PrimitiveType.Capsule, new Vector3(-.49f,1.38f,0), new Vector3(.2f,.48f,.22f), jacket);
            Part("RightArm", PrimitiveType.Capsule, new Vector3(.49f,1.38f,0), new Vector3(.2f,.48f,.22f), jacket);
            Part("ChestMark", PrimitiveType.Cube, new Vector3(0,1.55f,.195f), new Vector3(.25f,.12f,.025f), trim);
            Part("Belt", PrimitiveType.Cube, new Vector3(0,1.02f,.02f), new Vector3(.58f,.12f,.42f), dark);
            Part("Backpack", PrimitiveType.Cube, new Vector3(0,1.48f,-.27f), new Vector3(.48f,.58f,.2f), pants);
            Part("ShoulderL", PrimitiveType.Sphere, new Vector3(-.48f,1.72f,0), new Vector3(.27f,.2f,.27f), trim);
            Part("ShoulderR", PrimitiveType.Sphere, new Vector3(.48f,1.72f,0), new Vector3(.27f,.2f,.27f), trim);
            Part("KneeL", PrimitiveType.Cube, new Vector3(-.2f,.52f,.22f), new Vector3(.22f,.18f,.08f), dark);
            Part("KneeR", PrimitiveType.Cube, new Vector3(.2f,.52f,.22f), new Vector3(.22f,.18f,.08f), dark);
            Part("BootL", PrimitiveType.Cube, new Vector3(-.2f,.12f,.08f), new Vector3(.3f,.18f,.43f), dark);
            Part("BootR", PrimitiveType.Cube, new Vector3(.2f,.12f,.08f), new Vector3(.3f,.18f,.43f), dark);
        }

        private void Part(string name, PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            var obj = GameObject.CreatePrimitive(type);
            obj.name = name;
            obj.transform.SetParent(visualRoot, false);
            obj.transform.localPosition = position;
            obj.transform.localScale = scale;
            var collider = obj.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            obj.GetComponent<Renderer>().sharedMaterial = material;
        }

        private Material MakeMaterial(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}