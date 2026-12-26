using System;
using UnityEngine;

namespace ONFIRE.Characters
{
    public enum OnFireRarity { Common, Rare, Epic, Legendary }
    public enum OnFireCosmeticSlot { Outfit, Headwear, Backpack, Colorway }

    [Serializable]
    public class OnFireCharacter
    {
        public string id;
        public string displayName;
        public string callsign;
        public string description;
        public Color primary;
        public Color secondary;
        public Color accent;
        public OnFireRarity rarity;
    }

    [Serializable]
    public class OnFireOutfit
    {
        public string id;
        public string displayName;
        public string characterId;
        public Color jacket;
        public Color trousers;
        public Color accent;
        public OnFireRarity rarity;
    }

    public static class OnFireCharacterCatalog
    {
        public static readonly OnFireCharacter[] Characters =
        {
            new OnFireCharacter { id="ranger", displayName="آسر", callsign="RANGER", description="كشاف ميداني متوازن", primary=new Color(.16f,.28f,.34f), secondary=new Color(.12f,.14f,.17f), accent=new Color(1f,.42f,.12f), rarity=OnFireRarity.Common },
            new OnFireCharacter { id="nova", displayName="نوفا", callsign="NOVA", description="خبيرة استطلاع سريعة", primary=new Color(.27f,.19f,.38f), secondary=new Color(.12f,.13f,.2f), accent=new Color(.2f,.8f,1f), rarity=OnFireRarity.Rare },
            new OnFireCharacter { id="falcon", displayName="صقر", callsign="FALCON", description="متخصص دعم ميداني", primary=new Color(.42f,.31f,.18f), secondary=new Color(.16f,.18f,.16f), accent=new Color(.92f,.72f,.25f), rarity=OnFireRarity.Epic },
            new OnFireCharacter { id="ember", displayName="إمبر", callsign="EMBER", description="مقاتل نخبة بطابع ناري", primary=new Color(.48f,.12f,.12f), secondary=new Color(.12f,.12f,.15f), accent=new Color(1f,.55f,.12f), rarity=OnFireRarity.Legendary }
        };

        public static readonly OnFireOutfit[] Outfits =
        {
            new OnFireOutfit { id="field", displayName="الميداني", characterId="*", jacket=new Color(.22f,.3f,.31f), trousers=new Color(.13f,.16f,.17f), accent=new Color(.9f,.42f,.12f), rarity=OnFireRarity.Common },
            new OnFireOutfit { id="arctic", displayName="الصقيع", characterId="*", jacket=new Color(.72f,.82f,.88f), trousers=new Color(.25f,.34f,.42f), accent=new Color(.18f,.75f,.95f), rarity=OnFireRarity.Rare },
            new OnFireOutfit { id="desert", displayName="العاصفة الرملية", characterId="*", jacket=new Color(.62f,.43f,.24f), trousers=new Color(.31f,.24f,.17f), accent=new Color(.94f,.72f,.34f), rarity=OnFireRarity.Epic },
            new OnFireOutfit { id="inferno", displayName="اللهيب", characterId="*", jacket=new Color(.42f,.07f,.08f), trousers=new Color(.1f,.1f,.13f), accent=new Color(1f,.32f,.06f), rarity=OnFireRarity.Legendary }
        };

        public static OnFireCharacter FindCharacter(string id)
        {
            foreach (var item in Characters) if (item.id == id) return item;
            return Characters[0];
        }

        public static OnFireOutfit FindOutfit(string id)
        {
            foreach (var item in Outfits) if (item.id == id) return item;
            return Outfits[0];
        }
    }
}