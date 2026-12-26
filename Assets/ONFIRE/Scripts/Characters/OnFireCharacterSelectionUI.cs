using UnityEngine;
using UnityEngine.UI;

namespace ONFIRE.Characters
{
    /// <summary>Builds a lightweight runtime selection screen using Unity's built-in UI.</summary>
    public class OnFireCharacterSelectionUI : MonoBehaviour
    {
        [SerializeField] private OnFireLoadout loadout;
        [SerializeField] private Camera previewCamera;
        [SerializeField] private bool buildOnStart = true;
        private Text characterLabel;
        private Text outfitLabel;
        private int characterIndex;
        private int outfitIndex;

        private void Start()
        {
            if (loadout == null) loadout = FindObjectOfType<OnFireLoadout>();
            if (loadout == null) loadout = gameObject.AddComponent<OnFireLoadout>();
            SyncIndices();
            if (buildOnStart) BuildUI();
            RefreshLabels();
        }

        private void SyncIndices()
        {
            for (int i=0;i<OnFireCharacterCatalog.Characters.Length;i++)
                if (OnFireCharacterCatalog.Characters[i].id == loadout.CharacterId) characterIndex=i;
            for (int i=0;i<OnFireCharacterCatalog.Outfits.Length;i++)
                if (OnFireCharacterCatalog.Outfits[i].id == loadout.OutfitId) outfitIndex=i;
        }

        private void BuildUI()
        {
            var canvasObject = new GameObject("ONFIRE_CharacterSelectionCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080,1920);
            scaler.matchWidthOrHeight = .5f;

            var panel = MakePanel(canvas.transform, "SelectionPanel", new Vector2(.04f,.05f), new Vector2(.96f,.34f));
            characterLabel = MakeText(panel, "CharacterName", new Vector2(.05f,.72f), new Vector2(.95f,.96f), 34);
            outfitLabel = MakeText(panel, "OutfitName", new Vector2(.05f,.53f), new Vector2(.95f,.7f), 25);

            MakeButton(panel,"PreviousCharacter","‹ الشخصية السابقة",new Vector2(.04f,.27f),new Vector2(.48f,.49f),PreviousCharacter);
            MakeButton(panel,"NextCharacter","الشخصية التالية ›",new Vector2(.52f,.27f),new Vector2(.96f,.49f),NextCharacter);
            MakeButton(panel,"PreviousOutfit","‹ الزي السابق",new Vector2(.04f,.04f),new Vector2(.48f,.25f),PreviousOutfit);
            MakeButton(panel,"NextOutfit","الزي التالي ›",new Vector2(.52f,.04f),new Vector2(.96f,.25f),NextOutfit);
        }

        private RectTransform MakePanel(Transform parent,string name,Vector2 min,Vector2 max)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=min; rect.anchorMax=max; rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=new Color(.035f,.055f,.08f,.92f);
            return rect;
        }

        private Text MakeText(Transform parent,string name,Vector2 min,Vector2 max,int size)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Text));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=min; rect.anchorMax=max; rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
            var text=go.GetComponent<Text>(); text.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); text.fontSize=size; text.alignment=TextAnchor.MiddleCenter; text.color=Color.white;
            return text;
        }

        private void MakeButton(Transform parent,string name,string caption,Vector2 min,Vector2 max,UnityEngine.Events.UnityAction action)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));
            go.transform.SetParent(parent,false);
            var rect=go.GetComponent<RectTransform>(); rect.anchorMin=min; rect.anchorMax=max; rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
            go.GetComponent<Image>().color=new Color(.75f,.16f,.08f,1f);
            go.GetComponent<Button>().onClick.AddListener(action);
            var label=MakeText(go.transform,"Label",Vector2.zero,Vector2.one,22); label.text=caption;
        }

        private void PreviousCharacter()=>ChangeCharacter(-1);
        private void NextCharacter()=>ChangeCharacter(1);
        private void PreviousOutfit()=>ChangeOutfit(-1);
        private void NextOutfit()=>ChangeOutfit(1);

        private void ChangeCharacter(int step)
        {
            var list=OnFireCharacterCatalog.Characters;
            characterIndex=(characterIndex+step+list.Length)%list.Length;
            loadout.SelectCharacter(list[characterIndex].id);
            RefreshLabels();
        }

        private void ChangeOutfit(int step)
        {
            var list=OnFireCharacterCatalog.Outfits;
            outfitIndex=(outfitIndex+step+list.Length)%list.Length;
            loadout.SelectOutfit(list[outfitIndex].id);
            RefreshLabels();
        }

        private void RefreshLabels()
        {
            if(characterLabel!=null) characterLabel.text=loadout.Character.displayName+"  /  "+loadout.Character.callsign;
            if(outfitLabel!=null) outfitLabel.text="الزي: "+loadout.Outfit.displayName+"  •  "+loadout.Outfit.rarity;
        }
    }
}