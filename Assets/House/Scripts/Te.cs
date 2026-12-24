// Telugu text. Unity's own on-screen text cannot join Telugu letters correctly (vattulu, gunintalu), so every sentence is a ready-made picture
// in Assets/House/Resources/Telugu, made on the Mac by Tools/telugu_text.swift. The code asks in English; this list holds the Telugu.
// English is shown the same way (list "english" below), so both languages have the same look. The app starts in English; the choice is kept for the next visit.
// To change or add a sentence: edit it here, menu Indiramma > Telugu > Write the list of sentences, then run the tool (see its first lines).
using System.Collections.Generic;
using UnityEngine;

namespace IndirammaHouse
{
    public static class Te
    {
        public const int LINE = 116, FONT = 60;      // picture: pixels per text line, letter size inside it

        public static readonly Dictionary<string, string> words = new Dictionary<string, string>
        {
            // places
            { "Gate", "గేటు" }, { "Hall", "హాలు" }, { "Kitchen", "వంటగది" }, { "Puja room", "పూజ గది" }, { "Mother's room", "అమ్మ గది" },
            { "Master bedroom", "పెద్ద పడకగది" }, { "Bathroom", "స్నానాల గది" }, { "Roof", "డాబా పైన" },
            // menu
            { "Menu", "మెనూ" }, { "Close", "మూసివేయి" },
            { "Around the house", "ఇంటి చుట్టూ" }, { "Floor plan", "ఇంటి ప్లాన్" }, { "Front view", "ముందు వైపు" }, { "Walk inside", "లోపల నడవండి" },
            { "Lift roof", "పైకప్పు తీయండి" }, { "Put roof back", "పైకప్పు పెట్టండి" }, { "Open all doors", "అన్ని తలుపులు\nతెరవండి" }, { "Close all doors", "అన్ని తలుపులు\nమూయండి" },
            { "Fans on", "ఫ్యాన్లు వేయండి" }, { "Fans off", "ఫ్యాన్లు ఆపండి" }, { "Run", "పరుగు" }, { "Jump", "దూకు" },
            { "All doors are open", "అన్ని తలుపులు తెరిచి ఉన్నాయి" }, { "All doors are closed", "అన్ని తలుపులు మూసి ఉన్నాయి" }, { "Press back again to close", "బయటకు రావడానికి మళ్ళీ వెనక్కి నొక్కండి" },
            // doors, TV
            { "Open main door", "ముఖద్వారం తెరవండి" }, { "Close main door", "ముఖద్వారం మూయండి" }, { "Open north door", "ఉత్తరం తలుపు తెరవండి" }, { "Close north door", "ఉత్తరం తలుపు మూయండి" },
            { "Open kitchen door", "వంటగది తలుపు తెరవండి" }, { "Close kitchen door", "వంటగది తలుపు మూయండి" }, { "Open puja door", "పూజ గది తలుపు తెరవండి" }, { "Close puja door", "పూజ గది తలుపు మూయండి" },
            { "Open mother's room door", "అమ్మ గది తలుపు తెరవండి" }, { "Close mother's room door", "అమ్మ గది తలుపు మూయండి" },
            { "Open master bedroom door", "పెద్ద పడకగది తలుపు తెరవండి" }, { "Close master bedroom door", "పెద్ద పడకగది తలుపు మూయండి" },
            { "Open bathroom door", "స్నానాల గది తలుపు తెరవండి" }, { "Close bathroom door", "స్నానాల గది తలుపు మూయండి" },
            { "Switch TV on", "టీవీ పెట్టండి" }, { "Switch TV off", "టీవీ ఆపండి" },
            // list of views on a computer
            { "Title", "హంస సాంబలక్ష్మి నిలయం" }, { "Walk (first person)", "ఇంట్లో నడక" }, { "Orbit (drag / scroll)", "ఇంటి చుట్టూ" }, { "Gate (arriving from path F)", "గేటు దగ్గర" }, { "Plan view (roof off, true top-down)", "ఇంటి ప్లాన్" },
            { "Hall (from main door)", "హాలు, తలుపు నుండి" }, { "Hall (towards sofa and main door)", "హాలు, సోఫా వైపు" }, { "Bathroom (bathing side)", "స్నానం చేసే వైపు" }, { "Bathroom (clothes side)", "బట్టలు పెట్టే వైపు" },
            { "Front elevation", "ఇంటి ముందు వైపు" }, { "Stairs and north door", "మెట్లు, ఉత్తరం తలుపు" },
            // the house designs
            { "House 1", "డిజైన్-1" }, { "House 2", "డిజైన్-2" }, { "All houses", "అన్ని డిజైన్లు" }, { "Choose", "డిజైన్" }, { "a house", "ఎంచుకోండి" }, { "Come in", "లోపలికి రండి" }, { "Two bedrooms", "2 పడకగదులు, 595 చ.అ." }, { "Two bedrooms 600", "2 పడకగదులు, 600 చ.అ." }, { "House 3", "డిజైన్-3" },
            { "House 1 line", "స్నానాల గదిలోనే వాష్ బేసిన్, పెద్ద పడకగదులు" }, { "House 1 a", "స్నానాల గదిలోనే వాష్ బేసిన్," }, { "House 1 b", "పెద్ద పడకగదులు" }, { "House 2 line", "పెద్ద స్నానాల గది, హాలులో వాష్ బేసిన్" }, { "House 2 a", "పెద్ద స్నానాల గది," }, { "House 2 b", "హాలులో వాష్ బేసిన్" },
            { "House 3 line", "భోజనం చేసే చోటు, పెద్ద వంటగది" }, { "House 3 a", "భోజనం చేసే చోటు," }, { "House 3 b", "పెద్ద వంటగది" }, { "Go to house 3", "డిజైన్-3 చూడండి" },
            { "Go to house 1", "డిజైన్-1 చూడండి" }, { "Go to house 2", "డిజైన్-2 చూడండి" }, { "Opening the house", "ఇల్లు తెరుచుకుంటోంది" },
            { "Click to look around", "చుట్టూ చూడటానికి క్లిక్ చేయండి" },
            // short hints
            { "Walk", "నడక" }, { "Door or TV", "తలుపు, టీవీ" }, { "Fans", "ఫ్యాన్లు" }, { "Roof cover", "పైకప్పు" }, { "Next view", "తరువాతి దృశ్యం" }, { "Hide", "దాచు" }, { "Other language", "English" }, { "A letter", "A" }, { "Te letter", "అ" },
            // the floor plan
            { "2D plan", "2D ప్లాన్" }, { "Top view", "పై నుండి" }, { "3D view", "3D లో" }, { "Sizes", "కొలతలు" }, { "Furniture", "సామాన్లు" }, { "Walk in here", "ఇక్కడికి వెళ్ళండి" }, { "Passage", "నడవా" }, { "Stairs", "మెట్లు" }, { "North", "ఉత్తరం" }, { "Main door", "ముఖద్వారం" }, { "sq ft", "చ.అ." },
            { "Bed", "మంచం" }, { "Cupboard", "బీరువా" }, { "Mirror", "అద్దం" }, { "Window seat", "కూర్చునే చోటు" }, { "Sofa", "సోఫా" }, { "Table", "టేబుల్" }, { "TV", "టీవీ" }, { "Hand wash", "వాష్ బేసిన్" }, { "Stove", "పొయ్యి" }, { "Sink", "సింక్" }, { "Fridge", "ఫ్రిజ్" }, { "WC", "టాయిలెట్" }, { "Shower", "స్నానం" }, { "Clothes", "బట్టలు" },
            { "Plan hint", "రెండు వేళ్లతో పెద్దది చేయండి.\nగదిని తాకితే కొలతలు కనిపిస్తాయి." }, { "Plan hint mouse", "మౌస్ చక్రంతో పెద్దది చేయండి.\nగదిపై క్లిక్ చేస్తే కొలతలు కనిపిస్తాయి." },
            // how to move, for people who never played a game
            { "How to move", "ఎలా నడవాలి?" }, { "Skip", "దాటవేయి" }, { "Got it", "అర్థమైంది" }, { "Guide walk", "ఇక్కడ వేలు పెట్టి పైకి జరపండి.\nముందుకు నడుస్తారు." }, { "Guide look", "తెరపై వేలు పెట్టి పక్కకు జరపండి.\nచుట్టూ చూడవచ్చు." },
            { "Guide door", "తలుపును తాకితే తెరుచుకుంటుంది" }, { "Guide menu", "ఏ గదికైనా నేరుగా వెళ్ళడానికి\nమెనూ నొక్కండి" }, { "Guide turn", "వేలుతో జరిపితే ఇల్లు తిరుగుతుంది.\nరెండు వేళ్లతో పెద్దది చేయండి." },
            { "Guide keys", "పై బాణం నొక్కి పట్టుకోండి.\nముందుకు నడుస్తారు." }, { "Guide mouse", "మౌస్ పక్కకు జరపండి.\nచుట్టూ చూడవచ్చు." }, { "Guide drag", "మౌస్ బటన్ నొక్కి జరపండి.\nచుట్టూ చూడవచ్చు." },
            { "Guide door key", "తలుపు తెరవడానికి" }, { "Guide menu key", "ఏ గదికైనా నేరుగా వెళ్ళడానికి" },
        };

        // English where it is not simply the key above
        static readonly Dictionary<string, string> english = new Dictionary<string, string>
        {
            { "Title", "Hamsa Sambalakshmi Nilayam" }, { "Other language", "తెలుగు" }, { "A letter", "A" }, { "Te letter", "అ" }, { "Two bedrooms", "2 bedrooms, 595 sq ft" }, { "Two bedrooms 600", "2 bedrooms, 600 sq ft" }, { "House 3", "Design-3" }, { "House 3 line", "Dining place, big open kitchen" }, { "House 3 a", "Dining place," }, { "House 3 b", "big open kitchen" }, { "Go to house 3", "See Design-3" }, { "House 1 line", "Wash basin in the bathroom, bigger bedrooms" }, { "House 1 a", "Basin in the bathroom," }, { "House 1 b", "bigger bedrooms" }, { "House 2 line", "Bigger bathroom, wash basin in the hall" }, { "House 2 a", "Bigger bathroom," }, { "House 2 b", "wash basin in the hall" },
            { "Hand wash", "Wash basin" }, { "WC", "Toilet" }, { "Plan hint", "Spread two fingers to zoom in.\nTap a room to see its size." }, { "Plan hint mouse", "Turn the mouse wheel to zoom in.\nClick a room to see its size." },
            { "Fans on", "Turn fans on" }, { "Fans off", "Turn fans off" },
            { "Walk (first person)", "Walk inside" }, { "Orbit (drag / scroll)", "Around the house" }, { "Gate (arriving from path F)", "At the gate" }, { "Plan view (roof off, true top-down)", "Floor plan" },
            { "Hall (from main door)", "Hall from the door" }, { "Hall (towards sofa and main door)", "Hall to the sofa" }, { "Bathroom (bathing side)", "Bathroom, shower" }, { "Bathroom (clothes side)", "Bathroom, clothes" },
            { "Front elevation", "Front view" }, { "House 1", "Design-1" }, { "House 2", "Design-2" }, { "All houses", "All designs" }, { "a house", "a design" }, { "Go to house 1", "See Design-1" }, { "Go to house 2", "See Design-2" },
            { "Guide walk", "Put your thumb here and push up.\nYou walk forward." }, { "Guide look", "Put a finger here and slide it sideways.\nYou look around." }, { "Guide door", "Tap a door to open it" }, { "Guide menu", "Press Menu to go\nstraight to any room" },
            { "Guide turn", "Slide a finger to turn the house.\nUse two fingers to zoom in." }, { "Guide keys", "Hold the up arrow key.\nYou walk forward." }, { "Guide mouse", "Move the mouse.\nYou look around." },
            { "Guide drag", "Hold the mouse button\nand move to look around." }, { "Guide door key", "Open a door" }, { "Guide menu key", "Go straight to any room" },
        };

        public static bool English { get; private set; } = true;
        public static string Text(string key) => !English ? words[key] : EnglishOf(key);
        public static string EnglishOf(string key) => english.TryGetValue(key, out var en) ? en : key;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Remember() { English = PlayerPrefs.GetInt("English", 1) == 1; }

        public static void SetEnglish(bool on)
        {
            if (English == on) return;
            English = on; PlayerPrefs.SetInt("English", on ? 1 : 0); PlayerPrefs.Save(); HousePage.Tell(on);
        }

        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

        // file name of a sentence: the same text always gives the same name
        public static string Id(string telugu)
        {
            ulong h = 14695981039346656037UL; foreach (char c in telugu) { h ^= c; h *= 1099511628211UL; }
            return "te_" + h.ToString("x16");
        }

        public static Texture2D Picture(string telugu)
        {
            if (cache.TryGetValue(telugu, out var t) && t) return t;
            t = Resources.Load<Texture2D>("Telugu/" + Id(telugu)); if (t) cache[telugu] = t; return t;
        }

        static Texture2D Of(string key) => key != null && words.ContainsKey(key) ? Picture(Text(key)) : null;

        // size = letter size in pixels
        public static float Width(string key, float size)
        {
            var t = Of(key); return t ? t.width * size / FONT : GUI.skin.label.CalcSize(new GUIContent(key)).x;
        }

        // draws the sentence for a key in the chosen language, made smaller only when it would not fit the box
        public static void Draw(Rect r, string key, float size, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            var t = Of(key);
            if (!t)
            {   // no picture yet: show the English
                var st = new GUIStyle(GUI.skin.label) { alignment = anchor, fontSize = Mathf.RoundToInt(size), fontStyle = FontStyle.Bold, wordWrap = true }; st.normal.textColor = color; GUI.Label(r, key, st); return;
            }
            float k = size / FONT; k = Mathf.Min(k, r.width / t.width, r.height * (t.height > LINE ? 1f : 1.25f) / t.height); float w = t.width * k, h = t.height * k;
            float x = anchor == TextAnchor.MiddleLeft ? r.x : r.center.x - w / 2;
            GUI.DrawTexture(new Rect(x, r.center.y - h / 2, w, h), t, ScaleMode.StretchToFill, true, 0, HouseMenu.True(color), 0, 0);
        }
    }
}
