using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TGTPI.Engine;

namespace TGTPI
{
    public enum Races { order, undead };

    public struct TextureToLoad
    {
        string path;
        string name;
        string mode;

        public string Path { get { return path; } }
        public string Name { get { return name; } }
        public string Mode { get { return mode; } }

        public TextureToLoad (string name, string path, string mode)
        {
            this.name=name;
            this.path=path;
            this.mode=mode;
        }
    }

    partial class Game1 : Game
    {
        Effect blur;
        Effect bloom;
        Effect flame;
        Effect pies;
        Effect screenEffect;
        Effect alpha;
        Effect blackText;

        public Effect BlackText { get { return blackText; } }
        public Effect Alpha { get { return alpha; } }
        public Effect ScreenEffect { get { return screenEffect; } }
        //
        SpriteFont hudFont;
        SpriteFont lesserHudFont;
        SpriteFont smallHudFont;
        SpriteFont smallestHudFont;
        //
        List<string> languages = new List<string>();
        //
        List<TextureToLoad> texturesLoadingList = new List<TextureToLoad>();
        Hashtable textures = new Hashtable();
        //
        Hashtable natives = new Hashtable();
        Hashtable strings = new Hashtable();
        Hashtable modes = new Hashtable();
        Hashtable outerSprites = new Hashtable();

        public Hashtable Natives { get { return natives; } }
        public Hashtable Modes { get { return modes; } }
        public Hashtable Textures { get { return textures; } }
        public Hashtable OuterSprites { get { return outerSprites; } }

        Thread loadingThread;

        public Thread LoadingThread { get { return loadingThread; } set { loadingThread = value; } }

        void LoadLoadingContent ()
        {
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "screenEffect" + ".xnb"))
                screenEffect = Content.Load<Effect>("shaders\\screenEffect");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "blur" + ".xnb"))
                blur = Content.Load<Effect>("shaders\\blur");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "bloom" + ".xnb"))
                bloom = Content.Load<Effect>("shaders\\bloom");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "flame" + ".xnb"))
                flame = Content.Load<Microsoft.Xna.Framework.Graphics.Effect>("shaders\\flame");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "pies" + ".xnb"))
                pies = Content.Load<Microsoft.Xna.Framework.Graphics.Effect>("shaders\\pies");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "alpha" + ".xnb"))
                alpha = Content.Load<Microsoft.Xna.Framework.Graphics.Effect>("shaders\\alpha");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\shaders\\" + "black_text" + ".xnb"))
                blackText = Content.Load<Microsoft.Xna.Framework.Graphics.Effect>("shaders\\black_text");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "NewSpriteFont" + ".xnb"))
                hudFont = Content.Load<SpriteFont>("NewSpriteFont");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "lesser" + ".xnb"))
                lesserHudFont = Content.Load<SpriteFont>("lesser");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "small" + ".xnb"))
                smallHudFont = Content.Load<SpriteFont>("small");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "smallest" + ".xnb"))
                smallestHudFont = Content.Load<SpriteFont>("smallest");
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\loadingWheel.xnb"))
            {
                textures.Add("loadingWheel", Content.Load<Texture2D>("loadingWheel"));
            }
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\main_cursor.xnb"))
            {
                textures.Add("cursor", Content.Load<Texture2D>("main_cursor"));
            }
        }

        void LoadTexturesContent ()
        {
            for (int i = 0; i < texturesLoadingList.Count; i++)
            {
                if (texturesLoadingList[i].Mode == "main")
                {
                    LoadTexture(texturesLoadingList[i]);
                    //texturesLoadingList.RemoveAt(i);
                    //i--;
                }
            }
        }

        public void LoadMainContent()
        {
            #region Languages
            if (File.Exists(Environment.CurrentDirectory + "\\langs\\" + languageName + ".mrc"))
            {
                byte[] bytesLangs = Magic.Restore(Environment.CurrentDirectory + "\\langs\\" + languageName + ".mrc");
                string langs = Encoding.UTF8.GetString(bytesLangs);
                string[] phrases = langs.Split(new char[] { '\n' });
                for (int i = 0; i < phrases.Length; i++)
                {
                    string[] content = phrases[i].Split(new char[] { '@' });
                    strings.Add(content[0], content[1]);
                }
            }
            #endregion
            #region Textures
                //
                //texturesLoadingList.Add(new TextureToLoad("cursor", "main_cursor", "main"));
            texturesLoadingList.Add(new TextureToLoad("mission_button", "main//mission_button", "main"));
            texturesLoadingList.Add(new TextureToLoad("pattern", "main//pattern", "main"));
            texturesLoadingList.Add(new TextureToLoad("button_fon", "main//button_fon", "main"));
            texturesLoadingList.Add(new TextureToLoad("border", "main//border", "main"));
            texturesLoadingList.Add(new TextureToLoad("star", "main//star", "main"));
            texturesLoadingList.Add(new TextureToLoad("title", "main//title", "main"));
            texturesLoadingList.Add(new TextureToLoad("checker", "main//checker", "main"));
            texturesLoadingList.Add(new TextureToLoad("checker_checked", "main//checker_checked", "main"));
            texturesLoadingList.Add(new TextureToLoad("normal_slider", "main//normal_slider", "main"));
            texturesLoadingList.Add(new TextureToLoad("normal_slider_slide", "main//normal_slider_slide", "main"));
            texturesLoadingList.Add(new TextureToLoad("crusade_add_icon", "main//crusade_add_icon", "main"));
            texturesLoadingList.Add(new TextureToLoad("crusade_remove_icon_normal", "main//crusade_remove_icon", "main"));
            texturesLoadingList.Add(new TextureToLoad("crusade_goto_icon_normal", "main//crusade_goto_icon", "main"));
            texturesLoadingList.Add(new TextureToLoad("message_screen", "main//message_screen", "main"));
            texturesLoadingList.Add(new TextureToLoad("to_battle_sign", "main//to_battle_sign", "main"));
            texturesLoadingList.Add(new TextureToLoad("victory_sign", "main//victory_sign", "main"));
            texturesLoadingList.Add(new TextureToLoad("defeat_sign", "main//defeat_sign", "main"));
            texturesLoadingList.Add(new TextureToLoad("settings_button", "main//settings_button", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_nothing", "main//icon_menu_nothing", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_border", "main//icon_menu_border", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_order", "order//icon_menu_order", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_order_archer", "order//icon_menu_order_archer", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_order_mage", "order//icon_menu_order_mage", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_order_warrior", "order//icon_menu_order_warrior", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_order_archer", "order//icon_order_archer", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_order_mage", "order//icon_order_mage", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_order_warrior", "order//icon_order_warrior", "main"));
            texturesLoadingList.Add(new TextureToLoad("to_battle_button","main//to_battle_button", "main"));
            texturesLoadingList.Add(new TextureToLoad("back_button", "main//back_button", "main"));
            texturesLoadingList.Add(new TextureToLoad("back_icon", "main//back_icon", "main"));
            texturesLoadingList.Add(new TextureToLoad("unit_prim", "main//unit_prim", "main"));
            texturesLoadingList.Add(new TextureToLoad("shadow", "main//shadow", "main"));
            texturesLoadingList.Add(new TextureToLoad("grass", "tiles//grass", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("forest", "tiles//forest", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("magic", "tiles//magic", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("ruins", "tiles//ruins", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("ground", "tiles//ground", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("hill", "tiles//hill", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("zero_tile", "tiles//zeroTile", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("water", "tiles//water", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("shallow", "tiles//shallow", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("column", "tiles//column", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("leaves_texture", "tiles//leavesFull", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("crystal0", "tiles//crystal0", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("crystal1", "tiles//crystal1", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("shield", "particles//shield", "main"));
            texturesLoadingList.Add(new TextureToLoad("hud_lowpanel", "hud//hud_lowpanel", "main"));
            texturesLoadingList.Add(new TextureToLoad("hud_upperpanel", "hud//hud_upperpanel", "main"));
            texturesLoadingList.Add(new TextureToLoad("hud_menubutton", "hud//hud_menubutton", "main"));
            texturesLoadingList.Add(new TextureToLoad("hp_bar_origin", "hud//hp_bar_origin", "main"));
            texturesLoadingList.Add(new TextureToLoad("hp_bar_line", "hud//hp_bar_line", "main"));
            texturesLoadingList.Add(new TextureToLoad("victory_picture1", "arts//victory_picture1", "main"));
            texturesLoadingList.Add(new TextureToLoad("victory_picture2", "arts//victory_picture2", "main"));
            texturesLoadingList.Add(new TextureToLoad("defeat_picture1", "arts//defeat_picture1", "main"));
            texturesLoadingList.Add(new TextureToLoad("defeat_picture2", "arts//defeat_picture2", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_hero", "order//icon_menu_hero", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_hero", "order//icon_hero", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_cleric", "order//icon_menu_cleric", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_cleric", "order//icon_cleric", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_menu_mortar", "order//icon_menu_mortar", "main"));
            texturesLoadingList.Add(new TextureToLoad("icon_mortar", "order//icon_mortar", "main"));
            //maps
            texturesLoadingList.Add(new TextureToLoad("capital_map", "maps//capital_map", "main"));
            texturesLoadingList.Add(new TextureToLoad("hero_selector_normal", "maps//hero_selector", "main"));
            texturesLoadingList.Add(new TextureToLoad("hero_selector_empty", "maps//hero_selector_empty", "main"));
            texturesLoadingList.Add(new TextureToLoad("tutorial_selector", "maps//tutorial_selector", "main"));
            texturesLoadingList.Add(new TextureToLoad("tutorial_selector_completed", "maps//tutorial_selector_completed", "main"));
            //Particles
            texturesLoadingList.Add(new TextureToLoad("glow", "particles//glow", "main"));
            texturesLoadingList.Add(new TextureToLoad("soul", "particles//soul", "main"));
            texturesLoadingList.Add(new TextureToLoad("bubble", "particles//bubble", "main"));
            texturesLoadingList.Add(new TextureToLoad("dirt", "particles//dirt", "main"));
            //Explosion
            texturesLoadingList.Add(new TextureToLoad("explosion_1", "effects//explosion//explosion_1", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_2", "effects//explosion//explosion_2", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_3", "effects//explosion//explosion_3", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_4", "effects//explosion//explosion_4", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_5", "effects//explosion//explosion_5", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_6", "effects//explosion//explosion_6", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_7", "effects//explosion//explosion_7", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_8", "effects//explosion//explosion_8", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_9", "effects//explosion//explosion_9", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_10", "effects//explosion//explosion_10", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_11", "effects//explosion//explosion_11", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_12", "effects//explosion//explosion_12", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_13", "effects//explosion//explosion_13", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_14", "effects//explosion//explosion_14", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_15", "effects//explosion//explosion_15", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_16", "effects//explosion//explosion_16", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_17", "effects//explosion//explosion_17", "tiles"));
            texturesLoadingList.Add(new TextureToLoad("explosion_18", "effects//explosion//explosion_18", "tiles"));
            //Order
            texturesLoadingList.Add(new TextureToLoad("dart", "order//archer//archer_spear", "order"));
            //Knight
            texturesLoadingList.Add(new TextureToLoad("knight_backhead", "order//knight//knight_backhead", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_head", "order//knight//knight_head", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_head_noColor", "order//knight//knight_head_noColor", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_right_hand", "order//knight//knight_right_hand", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_right_pauldron", "order//knight//knight_right_pauldron", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_shield", "order//knight//knight_shield", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_shield_noColor", "order//knight//knight_shield_noColor", "order"));
            texturesLoadingList.Add(new TextureToLoad("knight_sword", "order//knight//knight_sword", "order"));
            //Archer
            texturesLoadingList.Add(new TextureToLoad("archer_backhead", "order//archer//archer_backhead", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_head", "order//archer//archer_head", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_head_color", "order//archer//archer_head_color", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_left_hand", "order//archer//archer_left_hand", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_right_hand", "order//archer//archer_right_hand", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_spear", "order//archer//archer_spear", "order"));
            texturesLoadingList.Add(new TextureToLoad("archer_spearpack", "order//archer//archer_spearpack", "order"));
            //Mage
            texturesLoadingList.Add(new TextureToLoad("mage_backhead", "order//mage//mage_backhead", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_gem", "order//mage//mage_gem", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_head", "order//mage//mage_head", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_head_noColor", "order//mage//mage_head_noColor", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_left_arm", "order//mage//mage_left_arm", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_left_hand", "order//mage//mage_left_hand", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_right_arm", "order//mage//mage_right_arm", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_right_hand", "order//mage//mage_right_hand", "order"));
            texturesLoadingList.Add(new TextureToLoad("mage_wand", "order//mage//mage_wand", "order"));
            //Hero
            texturesLoadingList.Add(new TextureToLoad("hero_right_wing", "order//hero//hero_right_wing", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_right_pauldron", "order//hero//hero_right_pauldron", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_right_hand", "order//hero//hero_right_hand", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_left_wing", "order//hero//hero_left_wing", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_left_pauldron", "order//hero//hero_left_pauldron", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_left_hand", "order//hero//hero_left_hand", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_lance", "order//hero//hero_lance", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_helmet", "order//hero//hero_helmet", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_grave_eyes", "order//hero//hero_grave_eyes", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_grave_beast", "order//hero//hero_grave_beast", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_grave", "order//hero//hero_grave", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_face", "order//hero//hero_face", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_right_eye", "order//hero//hero_beast_right_eye", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_left_eye", "order//hero//hero_beast_left_eye", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_back", "order//hero//hero_beast_back", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation1", "order//hero//hero_beast_animation1", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation2", "order//hero//hero_beast_animation2", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation3", "order//hero//hero_beast_animation3", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation4", "order//hero//hero_beast_animation4", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation5", "order//hero//hero_beast_animation5", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast_animation6", "order//hero//hero_beast_animation6", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_beast", "order//hero//hero_beast", "hero"));
            texturesLoadingList.Add(new TextureToLoad("hero_back_helmet", "order//hero//hero_back_helmet", "hero"));
            //Cleric
            texturesLoadingList.Add(new TextureToLoad("cleric_backhead_color", "order//cleric//cleric_backhead_color", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_backhead_nocolor", "order//cleric//cleric_backhead_nocolor", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_head_color", "order//cleric//cleric_head_color", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_head_nocolor", "order//cleric//cleric_head_nocolor", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_bell", "order//cleric//cleric_bell", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_mace", "order//cleric//cleric_mace", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_right_hand", "order//cleric//cleric_right_hand", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_left_hand", "order//cleric//cleric_left_hand", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("cleric_shine", "order//cleric//cleric_shine", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("bell_origin", "order//cleric//bell_origin", "cleric"));
            texturesLoadingList.Add(new TextureToLoad("bell_tong", "order//cleric//bell_tong", "cleric"));
            //Mortar
            texturesLoadingList.Add(new TextureToLoad("mortar_head", "order//mortar//mortar_head", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_head_back", "order//mortar//mortar_head_back", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_helmet", "order//mortar//mortar_helmet", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_helmet_back", "order//mortar//mortar_helmet_back", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_shot", "order//mortar//mortar_shot", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_mortar", "order//mortar//mortar_mortar", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_mortar_back", "order//mortar//mortar_mortar_back", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_hand_right", "order//mortar//mortar_hand_right", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_hand_left", "order//mortar//mortar_hand_left", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_cart", "order//mortar//mortar_cart", "mortar")); 
            texturesLoadingList.Add(new TextureToLoad("mortar_cart_back", "order//mortar//mortar_cart_back", "mortar"));
            texturesLoadingList.Add(new TextureToLoad("mortar_bullet", "order//mortar//mortar_bullet", "mortar"));

            //Undead
            texturesLoadingList.Add(new TextureToLoad("forge", "tiles//forge", "tiles"));
            //
            texturesLoadingList.Add(new TextureToLoad("bullet", "undead//bullet", "undead"));
            //Eviscerator
            texturesLoadingList.Add(new TextureToLoad("evic_blade", "undead//eviscerator//evic_blade", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_hand_left", "undead//eviscerator//evic_hand_left", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_hand_right", "undead//eviscerator//evic_hand_right", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_head", "undead//eviscerator//evic_head", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_head_back", "undead//eviscerator//evic_head_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_helmet", "undead//eviscerator//evic_helmet", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_helmet_back", "undead//eviscerator//evic_helmet_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_sword_left", "undead//eviscerator//evic_sword_left", "undead"));
            texturesLoadingList.Add(new TextureToLoad("evic_sword_right", "undead//eviscerator//evic_sword_right", "undead"));
            //Shoota
            texturesLoadingList.Add(new TextureToLoad("shoota_gun", "undead//shoota//shoota_gun", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_gun_back", "undead//shoota//shoota_gun_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_hand_left", "undead//shoota//shoota_hand_left", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_hand_right", "undead//shoota//shoota_hand_right", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_head", "undead//shoota//shoota_head", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_head_back", "undead//shoota//shoota_head_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("shoota_plate", "undead//shoota//shoota_plate", "undead"));
            //SwampCaller
            texturesLoadingList.Add(new TextureToLoad("scaller_hand_left", "undead//swampcaller//scaller_hand_left", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_hand_right", "undead//swampcaller//scaller_hand_right", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_head", "undead//swampcaller//scaller_head", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_head_back", "undead//swampcaller//scaller_head_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_shrooms", "undead//swampcaller//scaller_shrooms", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_shrooms_back", "undead//swampcaller//scaller_shrooms_back", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_staff", "undead//swampcaller//scaller_staff", "undead"));
            texturesLoadingList.Add(new TextureToLoad("scaller_staff_nocolor", "undead//swampcaller//scaller_staff_nocolor", "undead"));
            //Crusher
            texturesLoadingList.Add(new TextureToLoad("crusher_hammer", "undead//crusher//crusher_hammer", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_hammer_nocolor", "undead//crusher//crusher_hammer_nocolor", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_hand_left", "undead//crusher//crusher_hand_left", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_hand_right", "undead//crusher//crusher_hand_right", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_head", "undead//crusher//crusher_head", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_head_back", "undead//crusher//crusher_head_back", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_helmet", "undead//crusher//crusher_helmet", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_helmet_back", "undead//crusher//crusher_helmet_back", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_pauldron_left", "undead//crusher//crusher_pauldron_left", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_pauldron_right", "undead//crusher//crusher_pauldron_right", "crusher"));
            texturesLoadingList.Add(new TextureToLoad("crusher_shield", "undead//crusher//crusher_shield", "crusher"));
           // LoadTexturesContent();
            #endregion
            #region LoadAnimations
            outerSprites.Add("undead_warrior", new OuterSprite("undead_warrior",
                Environment.CurrentDirectory + "\\Content\\undead\\eviscerator\\eviscerator_animation.mrc"));
            outerSprites.Add("undead_warrior_corpse", new OuterSprite("undead_warrior_corpse",
                Environment.CurrentDirectory + "\\Content\\undead\\eviscerator\\eviscerator_death_animation.mrc"));

            outerSprites.Add("undead_archer", new OuterSprite("undead_archer",
                Environment.CurrentDirectory + "\\Content\\undead\\shoota\\shoota_animation.mrc"));
            outerSprites.Add("undead_archer_corpse", new OuterSprite("undead_archer_corpse",
                Environment.CurrentDirectory + "\\Content\\undead\\shoota\\shoota_death_animation.mrc"));

            outerSprites.Add("undead_mage", new OuterSprite("undead_mage",
                Environment.CurrentDirectory + "\\Content\\undead\\swampcaller\\scaller_animation.mrc"));
            outerSprites.Add("undead_mage_corpse", new OuterSprite("undead_mage_corpse",
                Environment.CurrentDirectory + "\\Content\\undead\\swampcaller\\scaller_death_animation.mrc"));

            outerSprites.Add("crusher", new OuterSprite("crusher",
                Environment.CurrentDirectory + "\\Content\\undead\\crusher\\crusher_animation.mrc"));
            outerSprites.Add("crusher_corpse", new OuterSprite("crusher_corpse",
                Environment.CurrentDirectory + "\\Content\\undead\\crusher\\crusher_death_animation.mrc"));

            outerSprites.Add("swamp_blast", new OuterSprite("swamp_blast",
                Environment.CurrentDirectory + "\\Content\\undead\\swamp_blast.mrc"));
            outerSprites.Add("digging_effect", new OuterSprite("digging_effect",
                Environment.CurrentDirectory + "\\Content\\undead\\digging_effect.mrc"));
            //

            //

            outerSprites.Add("order_warrior", new OuterSprite("order_warrior",
                Environment.CurrentDirectory + "\\Content\\order\\knight\\knight_animation.mrc"));
            outerSprites.Add("order_archer", new OuterSprite("order_archer",
                Environment.CurrentDirectory + "\\Content\\order\\archer\\archer_animation.mrc"));
            outerSprites.Add("order_mage", new OuterSprite("order_mage",
                Environment.CurrentDirectory + "\\Content\\order\\mage\\mage_animation.mrc"));
            outerSprites.Add("order_warrior_corpse", new OuterSprite("order_warrior_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\knight\\knight_death_animation.mrc"));
            outerSprites.Add("order_archer_corpse", new OuterSprite("order_archer_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\archer\\archer_death_animation.mrc"));
            outerSprites.Add("order_mage_corpse", new OuterSprite("order_mage_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\mage\\mage_death_animation.mrc"));

            outerSprites.Add("mind_blast", new OuterSprite("mind_blast",
                 Environment.CurrentDirectory + "\\Content\\order\\mind_blast.mrc"));
            outerSprites.Add("resurrection", new OuterSprite("resurrection",
                Environment.CurrentDirectory + "\\Content\\order\\resurrection.mrc"));
            outerSprites.Add("heal_effect", new OuterSprite("heal_effect",
                Environment.CurrentDirectory + "\\Content\\order\\heal_effect.mrc"));
            outerSprites.Add("blood", new OuterSprite("blood",
                Environment.CurrentDirectory + "\\Content\\blood.mrc"));
            outerSprites.Add("shield_animation", new OuterSprite("shield_animation",
                Environment.CurrentDirectory + "\\Content\\shield_animation.mrc"));

            outerSprites.Add("hero", new OuterSprite("hero",
                Environment.CurrentDirectory + "\\Content\\order\\hero\\hero_animation.mrc"));
            outerSprites.Add("hero_corpse", new OuterSprite("hero_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\hero\\hero_death_animation.mrc"));
            outerSprites.Add("hero_grave_animation", new OuterSprite("hero_grave_animation",
                Environment.CurrentDirectory + "\\Content\\order\\hero\\hero_alternDeath_animation.mrc"));
            outerSprites.Add("hero_grave", new OuterSprite("hero_grave",
                Environment.CurrentDirectory + "\\Content\\order\\hero\\hero_grave_animation.mrc"));

            outerSprites.Add("cleric", new OuterSprite("cleric",
                Environment.CurrentDirectory + "\\Content\\order\\cleric\\cleric_animation.mrc"));
            outerSprites.Add("cleric_corpse", new OuterSprite("cleric_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\cleric\\cleric_death_animation.mrc"));
            outerSprites.Add("bell_effect", new OuterSprite("bell_effect",
                Environment.CurrentDirectory + "\\Content\\order\\cleric\\bell_effect.mrc"));
            outerSprites.Add("harm_effect", new OuterSprite("harm_effect",
                Environment.CurrentDirectory + "\\Content\\order\\harm.mrc"));

            outerSprites.Add("mortar", new OuterSprite("mortar",
                Environment.CurrentDirectory + "\\Content\\order\\mortar\\mortar_animation.mrc"));
            outerSprites.Add("mortar_corpse", new OuterSprite("mortar_corpse",
                Environment.CurrentDirectory + "\\Content\\order\\mortar\\mortar_death_animation.mrc"));
            outerSprites.Add("explosion", new OuterSprite("explosion",
                Environment.CurrentDirectory + "\\Content\\effects\\explosion\\explosion_animation.mrc"));
            #endregion
            #region LoadFiles   
            //Tile
            natives.Add("water", new Sprite("water"));
            natives.Add("tile_hill", new Tile(true, "hill", TileType.unbearable, new Sprite("hill"), 
                20, 0, 0, 0, 0, 0, 0, 0, 0, 0, null,false));
            natives.Add("tile_ruins_ceil", new Tile(true, "ruins", TileType.unbearable, new Sprite("ruins"),
                20, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, true));
            natives.Add("tile_grass", new Tile(false, "grass", TileType.neutral, new Sprite("grass"),
                3, 0, 0, 0, 0, 0, 0, 0, 0, 0, null,false));
            natives.Add("tile_ground", new Tile(false, "ground", TileType.neutral, new Sprite("ground"),
                3, 0, 0, 0, 0, 0, 0, 0, 0, 0, null, false));
            natives.Add("tile_river", new Tile(false, "river", TileType.unbearable, new Sprite("ground"), 
                -30, 0, 0, 0, 0, 0, -0.4f, 0, 0, 0, null,false));
            natives.Add("tile_shallow", new Tile(false, "shallow",TileType.neutral, new Sprite("shallow"),
                -5, 0, 0, 0, 0, 0, -0.4f, -0.5f, 0, 0, null, true));
            natives.Add("tile_forest", new Tile(false, "forest",TileType.neutral, new Sprite("forest"),
                3, 4, 5, 1, 0, 4, -0.1f, 0, 0, 0, null,false));
            natives.Add("tile_magic", new Tile(false, "magic", TileType.neutral, new Sprite("magic"), 
                3, 0, 0, 0, 0, 0, 0, 0, 1f, 1f, null,false));
            natives.Add("tile_ruins", new Tile(false, "ruins", TileType.neutral, new Sprite("ruins"),
                5, -8, -8, -2, -20, 0, 0, 0, 0, 0, null,true));
            natives.Add("tile_forge", new Tile(false, "forge", TileType.allMinus, new Sprite("forge"),
                3, 100, 100, 100, 1000, 0, 0.3f, 0, 1f, 0, new string[] { "crusher" }, true));
            natives.Add("tile_forge_ceil", new Tile(true, "forge", TileType.allMinus, new Sprite("forge"),
                40, 100, 100, 100, 1000, 0, 0.3f, 0, 1f, 0, new string[] { "crusher" }, true));
            //Decor
            natives.Add("leaves", new GameObject(new Sprite("leaves"), 1, 0));
            natives.Add("crystal", new GameObject(new Sprite("crystal"), 1, 0));
            natives.Add("hill_head", new GameObject(new Sprite("hill_head"), 1, 0));
            natives.Add("column", new GameObject(new Sprite("column"),1f,5));
            //Skills
            natives.Add("heroStrike", new Skill(0.05f, Animation.Attack, Skills.HeroStrike, false, 0.1f, false, 1, 30));
            natives.Add("attackWithSword", new Skill(0.05f, Animation.Attack, Skills.AttackWithSword, false, 0.1f, false,1,8));
            natives.Add("dualWieldAttack", new Skill(0.05f, Animation.Attack, Skills.DualWieldAttack, false, 0.1f, false, 1, 5));
            natives.Add("mindBlast", new Skill(0.75f, Animation.Attack,Skills.MindBlast,false,3,true,4,2));
            natives.Add("harm", new Skill(0.3f, Animation.Attack, Skills.Harm, false, 2, true, 1, 4));
            natives.Add("spearThrow", new Skill(0.6f, Animation.Attack, Skills.SpearThrow, false, 2, false,5,8));
            natives.Add("gunShoot", new Skill(0.3f, Animation.Attack, Skills.GunShoot, false, 1.5f, false, 5, 8));
            natives.Add("swampBlast", new Skill(0.75f, Animation.Attack, Skills.SwampBlast, false, 3, true, 4, 2));
            natives.Add("crusherBlow", new Skill(0.7f, Animation.Attack, Skills.CrusherBlow, false, 0.1f, false, 1, 40));
            natives.Add("mortarShot", new Skill(0.8f, Animation.Attack, Skills.MortarShot, false, 10, false, 7, 50));
            //Units
            //Order
            natives.Add("res_order_warrior", new ReserveUnit("order_warrior", "order_warrior", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit,Squad.StandartDamage));
            natives.Add("order_warrior", new Actor("order_warrior", Class.Melee, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["order_warrior"]).Target,//new Sprite("order_warrior", 4,new int[]{59,59,59,59,59}),
                30, 300, 6, "soul_howl", 5, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["attackWithSword"] }, AIClass.KnightBehavior, 4, 1.1f));
            natives.Add("res_order_mage", new ReserveUnit("order_mage", "order_mage", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit,Squad.StandartDamage));
            natives.Add("order_mage", new Actor("order_mage", Class.Mage, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["order_mage"]).Target, //new Sprite("order_mage", 4, new int[] { 59, 59, 59, 59, 59 }),
                10, 280, 6, "soul_howl", 5, 0, 3, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null,new Skill[] { (Skill)natives["mindBlast"] }, AIClass.ArcherBehavior, 4, 1.1f));
            natives.Add("res_order_archer", new ReserveUnit("order_archer", "order_archer", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit,Squad.StandartDamage));
            natives.Add("order_archer", new Actor("order_archer", Class.Archer, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["order_archer"]).Target, //new Sprite("order_archer", 4, new int[] { 59, 59, 59, 59, 59 }),
                16, 320, 8, "soul_howl", 5, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["spearThrow"] }, AIClass.ArcherBehavior, 4, 1.1f));
            natives.Add("res_hero", new ReserveUnit("hero", "hero", 200, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("hero", new Actor("hero", Class.Melee, 5, 70, 60, 1f, ((OuterSprite)outerSprites["hero"]).Target, 100, 350, 3, "soul_howl", 30, 0, 0, 0, 0,
                Actor.BloodEffect, Actor.ShieldEffect, Actor.SpawnHeroGrave, new Skill[] { (Skill)natives["heroStrike"] }, AIClass.MeleeBehavior, 1, 1.7f));
            natives.Add("hero_grave", new GameObject(((OuterSprite)outerSprites["hero_grave"]).Target, 1f, 0));
            natives.Add("res_cleric", new ReserveUnit("cleric", "cleric", 5, ReserveUnit.SpawnCleric, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("cleric", new Actor("cleric", Class.Melee, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["cleric"]).Target, 6, 270, 6, "soul_howl", 5, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, 
                new Skill[] { (Skill)natives["harm"] }, AIClass.MeleeBehavior, 4, 1.1f));
            natives.Add("res_mortar", new ReserveUnit("mortar", "mortar", 5, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("mortar", new Actor("mortar", Class.Archer, 5, 60, 70, 1.2f,
                ((OuterSprite)outerSprites["mortar"]).Target, 25, 240, 3, "soul_howl", 30, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null,
                new Skill[] { (Skill)natives["mortarShot"] }, AIClass.ArcherBehavior, 1, 1.7f));
            //Undead
            natives.Add("res_undead_warrior", new ReserveUnit("undead_warrior", "undead_warrior", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("undead_warrior", new Actor("undead_warrior", Class.Melee, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["undead_warrior"]).Target,
                30, 300, 6, "soul_howl", 5, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["dualWieldAttack"] }, AIClass.KnightBehavior, 4, 1.1f));
            natives.Add("res_undead_archer", new ReserveUnit("undead_archer", "undead_archer", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("undead_archer", new Actor("undead_archer", Class.Archer, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["undead_archer"]).Target,
                14, 280, 6, "soul_howl", 5, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["gunShoot"] }, AIClass.ArcherBehavior, 4, 1.1f));
            natives.Add("res_undead_mage", new ReserveUnit("undead_mage", "undead_mage", 1, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("undead_mage", new Actor("undead_mage", Class.Mage, 5, 60, 40, 1f,
                ((OuterSprite)outerSprites["undead_mage"]).Target,
                10, 280, 8, "soul_howl", 5, 0, 2, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["swampBlast"] }, AIClass.ArcherBehavior, 4, 1.1f));
            natives.Add("res_crusher", new ReserveUnit("crusher", "crusher", 200, ReserveUnit.SpawnOrderUnit, TypeOfReserve.Unit, Squad.StandartDamage));
            natives.Add("crusher", new Actor("crusher", Class.Melee, 5, 90, 80, 1f,
                ((OuterSprite)outerSprites["crusher"]).Target,
                500, 250, 2, "soul_howl", 100, 0, 0, 0, 0, Actor.BloodEffect, Actor.ShieldEffect, null, new Skill[] { (Skill)natives["crusherBlow"] }, AIClass.MeleeBehavior, 1, 2.2f));
            //Missles
            natives.Add("dart", new Missle(30, 20, 1f, new Sprite("dart"), 0,
                1300, 1, 1000, Missle.ArrowMove, Missle.ArrowDamage, AttackType.PhysRange));
            natives.Add("bullet", new Missle(30, 12, 0.3f, new Sprite("bullet"), 0,
                900, 1, 1000, Missle.BulletMove, Missle.ArrowDamage, AttackType.PhysRange));
            natives.Add("mortar_bullet", new Missle(35, 30, 0.3f, new Sprite("mortar_bullet"), 0,
                900, 1, 1000, Missle.BulletMove, Missle.AssaultDamage, AttackType.Assault));
            //Effects
            natives.Add("explosion", ((OuterSprite)outerSprites["explosion"]).Target);
            natives.Add("shield_effect", ((OuterSprite)outerSprites["shield_animation"]).Target);
            natives.Add("hero_grave_animation", ((OuterSprite)outerSprites["hero_grave_animation"]).Target);
            natives.Add("mind_blast_effect", ((OuterSprite)outerSprites["mind_blast"]).Target);
            natives.Add("digging_effect", ((OuterSprite)outerSprites["digging_effect"]).Target);
            natives.Add("swamp_blast_effect", ((OuterSprite)outerSprites["swamp_blast"]).Target);
            natives.Add("harm_effect", ((OuterSprite)outerSprites["harm_effect"]).Target);
            natives.Add("resurrection_effect", ((OuterSprite)outerSprites["resurrection"]).Target);
            natives.Add("heal_effect", ((OuterSprite)outerSprites["heal_effect"]).Target);
            natives.Add("bell_effect", ((OuterSprite)outerSprites["bell_effect"]).Target);
            natives.Add("blood_effect", ((OuterSprite)outerSprites["blood"]).Target);
            natives.Add("order_warrior_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["order_warrior_corpse"]).Target,
                0.4f, null,true));
            natives.Add("order_archer_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["order_archer_corpse"]).Target,
                0.4f, null,true));
            natives.Add("order_mage_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["order_mage_corpse"]).Target,
                0.4f, null,true));

            natives.Add("undead_warrior_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["undead_warrior_corpse"]).Target,
                0.4f, null, true));
            natives.Add("undead_archer_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["undead_archer_corpse"]).Target,
                0.4f, null, true));
            natives.Add("undead_mage_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["undead_mage_corpse"]).Target,
                0.4f, null, true));

            natives.Add("hero_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["hero_corpse"]).Target,
                0.4f, null, true));
            natives.Add("cleric_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["cleric_corpse"]).Target,
                0.4f, null, true));
            natives.Add("mortar_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["mortar_corpse"]).Target,
                0.4f, null, true));
            natives.Add("crusher_corpse", new SpecEffect(null, 0, 0, 0, 0, 1f, ((OuterSprite)outerSprites["crusher_corpse"]).Target,
                0.4f, null, true));
            //
            //
            #endregion
        }

        public string Id2Str(string id)
        {
            return strings[id] != null ? (string)strings[id] : id;
        }

        public int CalculateStringLength(string s, Font font)
        {
            switch (font)
            {
                case Font.System: return (int)(smallestHudFont.MeasureString(s).X) + 8;
                case Font.Small: return (int)(smallHudFont.MeasureString(s).X) + 8;
                case Font.Medium: return (int)(lesserHudFont.MeasureString(s).X) + 8;
                default: return (int)(hudFont.MeasureString(s).X) + 8;
            }
        }

        public void LoadTexturePack (string name)
        {
            for (int i = 0; i < texturesLoadingList.Count; i++)
            {
                if (texturesLoadingList[i].Mode == name)
                {
                    LoadTexture(texturesLoadingList[i]);
                  //  texturesLoadingList.RemoveAt(i);
                  //  i--;
                }
            }
        }

        void LoadTexture (TextureToLoad texture)
        {
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + texture.Path + ".xnb"))
            {
                string textureName = texture.Name;
                string texturePath = texture.Path;
              /*  if(textureName == "grass" && (DateTime.Now.Month == 1 && DateTime.Now.Day==1))
                {
                    texturePath = "tiles\\snow";
                }*/
                bool b = false;
                foreach (string str in textures.Keys)
                {
                    if (str == textureName)
                    {
                        b = true;
                        break;
                    }
                }
                if(!b) textures.Add(textureName, Content.Load<Texture2D>(texturePath));
            }
        }

       public void ProfileLoading()
        {
            this.mainProfile = Profile.LoadProfile(this, r, "C:\\Users\\Ig101\\Documents\\My Games\\Agribattle\\");
            //LoadMissions
            //
            Mode gameContainer = (Mode)modes["game_container"];
            GameElement mainGame = (GameElement)gameContainer.Elements[0];
            MissionInfoElement mission = (MissionInfoElement)gameContainer.Elements[1];
            //
            Mode observerMode = (Mode)modes["game_play"];
            ObserverElement observer = (ObserverElement)observerMode.Elements[6];
          //  mainProfile.TempSet = 0;
            mission.FirstPlayerReserves[0] = new ReserveUnit((ReserveUnit)Natives["res_" + MainProfile.Race.MainUnits[0]]);
            mission.FirstPlayerReserves[1] = new ReserveUnit((ReserveUnit)Natives["res_" + MainProfile.Race.MainUnits[1]]);
            mission.FirstPlayerReserves[2] = new ReserveUnit((ReserveUnit)Natives["res_" + MainProfile.Race.MainUnits[2]]);
            observer.GenerateNewSet(this, MissionDifficulty.normal, MissionSize.sole, 0, 
                mainProfile.MissionsSet);
            observer.CampState = CampaighnStatus.Process;
            ((SpriteElement)observerMode.Elements[0]).SpriteName = "icon_menu_" + MainProfile.Race.MainUnits[0];
            ((SpriteElement)observerMode.Elements[1]).SpriteName = "icon_menu_" + MainProfile.Race.MainUnits[1];
            ((SpriteElement)observerMode.Elements[2]).SpriteName = "icon_menu_" + MainProfile.Race.MainUnits[2];
            ((SpriteButtonElement)observerMode.Elements[4]).SpriteName = "icon_menu_" +
                (observer.AdditionUnit1 == "" ? "nothing" : observer.AdditionUnit1);
            ((SpriteButtonElement)observerMode.Elements[5]).SpriteName = "icon_menu_" +
                (observer.AdditionUnit2 == "" ? "nothing" : observer.AdditionUnit2);
            Mode missionMenu = (Mode)modes["game_play_mission_menu"];
            ((SpriteButtonElement)missionMenu.Elements[6]).SpriteName = "icon_menu_" +
                (observer.AdditionUnit1 == "" ? "nothing" : observer.AdditionUnit1);
            ((SpriteButtonElement)missionMenu.Elements[7]).SpriteName = "icon_menu_" +
                (observer.AdditionUnit2 == "" ? "nothing" : observer.AdditionUnit2);
           /* observer.TempSet.Missions[0][0].Mission.Completed = true;
            observer.TempSet.Missions[1][0].Mission.Completed = true;
            observer.TempSet.Missions[2][0].Mission.Completed = true;*/
           observer.UpdateSet();
            //
            Player secondPlayer = new Player(Races.order.ToString(), new Color(255, 255, 0), Tactics.Order, null, 0,
                0, (ReserveUnit)Natives["res_order_warrior"], (ReserveUnit)Natives["res_order_archer"]
                , (ReserveUnit)Natives["res_order_mage"], (ReserveUnit)Natives["res_hero"], (ReserveUnit)Natives["res_cleric"], true,
                Warlord.CalculateAllocationDefault,Warlord.CalculateAllocationDefault);
            string[,] tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            Mission dummyMission = new Mission("battle_tutorial", SceneMethods.CreateStandardScene, SceneMethods.StartRandomGame,
                SceneMethods.StandartUpdate, SceneMethods.TutorialWinLoose,
                tileSet, secondPlayer, 6, 10, new float[] { 0, 1, 1, 1, 0 }, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, MissionDifficulty.normal);
            mission.TempMission = dummyMission;
            mission.PlayerRace = mainProfile.Race.Race;
            mainGame.UpdateElementForFirstUsing(this, mission, tileSet, r, SceneMethods.DummyWinLoose);
            mainGame.Ignored = true;
            mainGame.Scene.FirstLord.SuspendThinking = true;
            mainGame.Zoom = 1f;
            mainGame.SetCameraPosition(200, 1800);
            //tempMode = (Mode)modes["game_container"];
            //tempMode.AnimationDirection = true;
        }

        public void PrepareModes()
        {
            //
            MissionInfoElement mission = new MissionInfoElement();
            GameElement mainGame = new GameElement("game", false, false, false, false);

            modes.Add("game_container",new Mode(null, new HudElement[]{
                mainGame,
                mission
            }, 50000, "game", Mode.BlackGlow, null,false));

            modes.Add("main", new Mode((Mode)modes["game_container"], new HudElement[]{
                new SpriteElement("fon", 580, 750, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),false, false ),
                new SpriteElement("fon", 580, 1000, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),false, false ),    
                new SpriteElement("title", 490, 350, 1600, 400, "title", new Color(255,255,255,255), new Rectangle(0,0,1024,256),false, false ),
                new ButtonElement("start_game", 960, 840, 
                    600,
                    100, Id2Str("start_game"), Font.Large, false, Color.White, new Color(255,255,100), 
                    Color.Yellow, MenuActions.OpenPlayModeFromMain,false,false),
                new ButtonElement("exit_game", 960, 1090, 
                    600,
                    100, Id2Str("exit_game"), Font.Large, false, Color.White, new Color(255,255,100), 
                    Color.Yellow, MenuActions.ExitGame,false,false),
                new SpriteButtonElement("settings", 20, 20, 120, 120, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "settings_button", new Rectangle(0,0,128,128), MenuActions.OpenOptionsMode, false,false),
            }, 5, "main", Mode.BlackGlow, Mode.UpdateMain, false));
            //
            modes.Add("settings", new Mode((Mode)modes["main"], new HudElement[]{
                new SpriteElement("fon", 500, 40, 1560, 1520, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 490, 30,1580,1540, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 590, 110, 2000, "settings", true, true, Color.White, Font.Large, false, false),
                new LabelElement("language", 640, 300, 1000, "language", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("speed", 640, 420, 1000, "game_speed", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("resolution", 640, 600, 1000, "resolution", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("fullscreen", 745, 720, 1000, "fullscreen", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("postprocessing", 745, 840, 1000, "postprocessing", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("global_volume", 640, 1020, 1000, "global_volume", true, true, new Color(255,222,50), Font.Medium, false, false),
                new LabelElement("music_volume", 640, 1140, 1000, "music_volume", true, true, new Color(255,222,50), Font.Medium, false, false),
                new ButtonElement("back", 530, 1380, 1500, 100, Id2Str("save_and_return"),Font.Large,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.SaveAndReturn, false,false),
                new ButtonElement("language_button", 1335, 300, 600, 60, "null",Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ChangeLanguage, false,false),
                new SlideElement("speed_slider", 1340, 425,600,60, "normal_slider", Color.White, new Color(211,211,211), new Color(169,169,169),
                    MenuActions.ChangeSpeed,false,false),
                new ButtonElement("resolution_button", 1335, 600, 600, 60, "null",Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ChangeResolution, false,false),
                 new CheckBoxElement("fullscreen_button", 650,710,90,90,null,Font.Large,true,"checker",Color.White,new Color(255,255,100),new Color(255,222,0),
                     MenuActions.ChangeFullScreen,false,false),
                 new CheckBoxElement("postprocessing_button", 650,830,90,90,null,Font.Large,true,"checker",Color.White,new Color(255,255,100),new Color(255,222,0),
                     MenuActions.ChangePostprocessing,false,false),
                new SlideElement("volume_slider", 1340, 1025,600,60, "normal_slider", Color.White, new Color(211,211,211), new Color(169,169,169),
                    MenuActions.ChangeGeneralVolume,false,false),
                new SlideElement("music_volume_slider", 1340, 1145,600,60, "normal_slider", Color.White, new Color(211,211,211), new Color(169,169,169),
                    MenuActions.ChangeMusicVolume,false,false),
                /*new ButtonElement("reset", 530, 1300, 1500, 60, Id2Str("reset_profile"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.SaveAndReturn, false,false),*/
              /*  new SpriteButtonElement("abort", 2150, 170, 160, 160, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "back_icon", new Rectangle(0,0,128,128), MenuActions.SaveAndReturn, false,false),*/
            }, 5, "main", Mode.SizeGlow, null, false));

            modes.Add("settings_reset_check", new Mode((Mode)modes["settings"], new HudElement[]{
                new SpriteElement("fon", 750, 560, 1060, 500, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 740,550,1080,520, "border", Color.LightGray, 1f, false,false),
                new LabelElement ("description", 780, 630, 1000, "settings_question", true, false, Color.White, Font.Medium, false, false),
                new ButtonElement("start", 780, 925, 500, 60, Id2Str("yes"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ResetGame, false,false),
                new ButtonElement("back", 1280, 925, 500, 60, Id2Str("no"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.SkipReset, false,false),
            }, 5, "main", Mode.SizeGlow, null, true));
            //
            modes.Add("main_tutorial_choice", new Mode((Mode)modes["main"], new HudElement[]{
                new SpriteElement("fon", 750, 610, 1060, 400, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 740,600,1080,420, "border", Color.LightGray, 1f, false,false),
                new LabelElement ("description", 780, 680, 1000, "tutorial_question", true, false, Color.White, Font.Medium, false, false),
                new ButtonElement("start", 780, 875, 500, 60, Id2Str("yes"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.OpenPlayMode, false,false),
                new ButtonElement("back", 1280, 875, 500, 60, Id2Str("no"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.SkipTutorial, false,false),
                }, 5, "main", Mode.SizeGlow, null, true));
            //
            ObserverElement observer = new ObserverElement("observer", "capital_map", 130, 20, 2080, 1560,
                false, false, false, SceneMethods.TutorialGenerator, ObserverElement.OpenMissionInfo, null, true);
            modes.Add("game_play", new Mode(null, new HudElement[]{
                new SpriteElement("warrion_icon", 2250, 70, 200, 200, "icon_menu_warrior", Color.White, new Rectangle(0,0,128,128),false,false),
                new SpriteElement("archer_icon", 2250, 290, 200, 200, "icon_menu_archer", Color.White, new Rectangle(0,0,128,128),false,false),
                new SpriteElement("mage_icon", 2250, 510, 200, 200, "icon_menu_mage", Color.White, new Rectangle(0,0,128,128),false,false),
                new SpriteButtonElement("abort", 2250, 1330, 200, 200, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "back_button", new Rectangle(0,0,128,128), MenuActions.GoToMain, false,false),
                new SpriteButtonElement("addition1", 2250, 730, 200, 200, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_nothing", new Rectangle(0,0,128,128), MenuActions.OpenChangeAddition1Menu, false,false),
                new SpriteButtonElement("addition2", 2250, 950, 200, 200, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_nothing", new Rectangle(0,0,128,128), MenuActions.OpenChangeAddition2Menu, false,false),
                //
                observer,
                new SpriteButtonElement("add", 140,50,140,140,"",Font.Large,true,Color.White,new Color(255,255,100), new Color(255,222,0),
                    Color.White, "crusade_add_icon", new Rectangle(0,0,128,128), MenuActions.CrusadesButton,false,false),
                new SpriteButtonElement("add", 140,210,140,140,"",Font.Large,true,Color.White,new Color(255,255,100), new Color(255,222,0),
                    Color.White, "crusade_add_icon", new Rectangle(0,0,128,128), MenuActions.CrusadesButton,false,false),
                new SpriteButtonElement("add", 140,370,140,140,"",Font.Large,true,Color.White,new Color(255,255,100), new Color(255,222,0),
                    Color.White, "crusade_add_icon", new Rectangle(0,0,128,128), MenuActions.CrusadesButton,false,false),
                new SpriteButtonElement("add", 140,530,140,140,"",Font.Large,true,Color.White,new Color(255,255,100), new Color(255,222,0),
                    Color.White, "crusade_add_icon", new Rectangle(0,0,128,128), MenuActions.CrusadesButton,false,false),
                new SpriteButtonElement("add", 140,690,140,140,"",Font.Large,true,Color.White,new Color(255,255,100), new Color(255,222,0),
                    Color.White, "crusade_add_icon", new Rectangle(0,0,128,128), MenuActions.CrusadesButton,false,false),
                new SpriteElement("fon", 950, 70, 1210, 630, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 940,60,1230,650, "border", Color.LightGray, 1f, false,false),
                new LabelElement("hint", 970, 100, 1170, "mission_choice_hint",true,true,Color.White,Font.Small, false,false),
                new LabelElement("record", 148, 310, 2080, "0", false, false, Color.White, Font.Medium, false,false),
                new BorderElement("border", 120,10,2100,1580,"border",new Color(210,210,210),1.5f,false,false),

            }, 5, "game_play", Mode.BlackGlow, Mode.UpdateTutorialPlayMenu, false));

            modes.Add("game_play_new_crusade_menu", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 550, 310, 1460, 860, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,300,1480,880, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 560, 390, 1440, "new_crusade", true, false, Color.White, Font.Large, false, false),
                new LabelElement ("description", 600, 540, 1400, "new_crusade_description", true, true, Color.White, Font.Medium, false, false),
                new ButtonElement("start", 560, 820, 700, 60, Id2Str("normal_crusade"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.CreateNormalCrusade, false,false),
                new ButtonElement("start2", 560, 930, 700, 60, Id2Str("hard_crusade"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.CreateHardCrusade, false,false),
                new ButtonElement("start3", 560, 1040, 700, 60, Id2Str("deadly_crusade"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.CreateDeadlyCrusade, false,false),
                new LabelElement("start2", 560,930,700, "locked", true, false, new Color(196,196,196), Font.Medium, false,false),
                new LabelElement("start3", 560,1040,700, "locked", true, false, new Color(196,196,196), Font.Medium, false,false),
                new ButtonElement("back", 1300, 930, 700, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                mission
                }, 5, "new_crusade_menu", Mode.SizeGlow, null, true));

            modes.Add("game_play_delete_crusade_menu", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 550, 420, 1460, 640, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,410,1480,660, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 560, 500, 1440, "delete_crusade", true, false, Color.White, Font.Large, false, false),
                new LabelElement ("description", 600, 650, 1400, "delete_crusade_description", true, true, Color.White, Font.Medium, false, false),
                new ButtonElement("start", 560, 930, 700, 60, Id2Str("yes"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.DeleteCrusade, false,false),
                new ButtonElement("back", 1300, 930, 700, 60, Id2Str("no"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                mission
                }, 5, "delete_crusade_menu", Mode.SizeGlow, null, true));

            modes.Add("game_play_reward_menu", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 550, 280, 1460, 1040, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,270,1480,1060, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 555, 340, 1440, "missionName", true, false, Color.White, Font.Large, false, false),
                new SpriteElement("image", 1180,470, 200,200, "icon_nothing", Color.White, new Rectangle(0,0,128,128),false,false),
                new LabelElement ("description", 600, 710, 1360, "missionName_descr", true, true, Color.White, Font.Small, false, false),
                new ButtonElement("ok", 575, 1190, 1400, 60, Id2Str("ok"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                }, 5, "reward_menu", Mode.SizeGlow, null, true));

            LabelElement dummyLabel = new LabelElement("name", 260, 270, 2040, "", true, false, Color.White, Font.Large, false, false);
            modes.Add("game_play_reserve_choice", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 560, 180, 1440, 1180, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 550,170,1460,1200, "border", new Color(210,210,210), 1.5f, false,false),
                dummyLabel,
                new CollectionElement<ReserveUnit>("collection", 738, 422, 1125, 675, false, "icon_menu_", Color.White,
                    new Color(200,200,200), new Color(150,150,150), new Color(255,100,0), new Color(0,255,0), CollectionElement<ReserveUnit>.GetReserveName,
                    CollectionElement<ReserveUnit>.PressOnReserveToChoose, dummyLabel, 1, 225, false, false),
                new ButtonElement("back", 738, 1200, 1125, 100, Id2Str("back"),Font.Large,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                new LabelElement("dummy", -100000,-100000, 0, "1", false, true, Color.Transparent,Font.Large, false, false)
               // new BorderElement("border", 360,290,1840,940, "border", Color.LightGray, 0.6f, false,false)
            }, 5, "game_play_reserve_choice", Mode.SizeGlow, null, true));

            modes.Add("game_play_reserve_choice_info", new Mode((Mode)modes["game_play_reserve_choice"], new HudElement[]{
                new SpriteElement("fon", 718, 402, 1165, 715, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 708,392,1185,735, "border", new Color(210,210,210), 1f, false,false),
                new LabelElement("info", 758, 442, 1085, "description", true, true, Color.White, Font.Small, false,false),
                new ButtonElement("ok", 738, 980, 562, 60, Id2Str("equip"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ChangeAddition, false,false),
                new LabelElement("okRep", 738, 980, 562, "equipped_yet", true, false, Color.White, Font.Medium, false,false),
                new ButtonElement("back", 1300, 980, 562, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                new LabelElement("dummy", -100000,-100000, 0, "1", false, true, Color.Transparent,Font.Large, false, false)
            }, 5, "info", Mode.SizeGlow, null, true));


            modes.Add("game_play_mission_menu", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 550, 330, 1460, 940, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,320,1480,960, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 560, 410, 1440, "missionName", true, false, Color.White, Font.Large, false, false),
                new LabelElement ("description", 600, 560, 1360, "missionName_descr", true, true, Color.White, Font.Small, false, false),
                new ButtonElement("start", 560, 1140, 700, 60, Id2Str("start"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ShowDrawTileMenu, false,false),
                new ButtonElement("back", 1300, 1140, 700, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                new SpriteButtonElement("addition1", 2250, 730, 200, 200, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_nothing", new Rectangle(0,0,128,128), MenuActions.OpenChangeAddition1Menu, true,true),
                new SpriteButtonElement("addition2", 2250, 950, 200, 200, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_nothing", new Rectangle(0,0,128,128), MenuActions.OpenChangeAddition2Menu, true,true),
                mission
                }, 5, "mission_menu", Mode.SizeGlow, null, true));

            modes.Add("mission_menu_reserve_choice", new Mode((Mode)modes["game_play_mission_menu"], new HudElement[]{
                new SpriteElement("fon", 560, 180, 1440, 1180, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 550,170,1460,1200, "border", new Color(210,210,210), 1.5f, false,false),
                dummyLabel,
                new CollectionElement<ReserveUnit>("collection", 738, 422, 1125, 675, false, "icon_menu_", Color.White,
                    new Color(200,200,200), new Color(150,150,150), new Color(255,100,0), new Color(0,255,0), CollectionElement<ReserveUnit>.GetReserveName,
                    CollectionElement<ReserveUnit>.PressOnReserveToChoose, dummyLabel, 1, 225, false, false),
                new ButtonElement("back", 738, 1200, 1125, 100, Id2Str("back"),Font.Large,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                new LabelElement("dummy", -100000,-100000, 0, "1", false, true, Color.Transparent,Font.Large, false, false)
               // new BorderElement("border", 360,290,1840,940, "border", Color.LightGray, 0.6f, false,false)
            }, 5, "mission_menu_reserve_choice", Mode.SizeGlow, null, true));

            modes.Add("mission_menu_reserve_choice_info", new Mode((Mode)modes["mission_menu_reserve_choice"], new HudElement[]{
                new SpriteElement("fon", 718, 402, 1165, 715, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 708,392,1185,735, "border", new Color(210,210,210), 1f, false,false),
                new LabelElement("info", 758, 442, 1085, "description", true, true, Color.White, Font.Small, false,false),
                new ButtonElement("ok", 738, 980, 572, 60, Id2Str("equip"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ChangeAddition, false,false),
                new LabelElement("okRep", 738, 980, 572, "equipped_yet", true, false, Color.White, Font.Medium, false,false),
                new ButtonElement("back", 1311, 980, 572, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                new LabelElement("dummy", -100000,-100000, 0, "1", false, true, Color.Transparent,Font.Large, false, false)
            }, 5, "info", Mode.SizeGlow, null, true));

            modes.Add("game_play_mission_menu_notiles", new Mode((Mode)modes["game_play"], new HudElement[]{
                new SpriteElement("fon", 550, 430, 1460, 740, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,420,1480,760, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 560, 510, 1440, "missionName", true, false, Color.White, Font.Large, false, false),
                new LabelElement ("description", 600, 660, 1360, "missionName_descr", true, true, Color.White, Font.Small, false, false),
                new ButtonElement("start", 560, 1040, 700, 60, Id2Str("start"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.StartGame, false,false),
                new ButtonElement("back", 1300, 1040, 700, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
                mission
                }, 5, "mission_menu_notiles", Mode.SizeGlow, null, true));

            modes.Add("game_play_drawTile_menu", new Mode(null, new HudElement[]{
                new DrawTileElement("drawTile", 490, 50, 1500, 1500, false,false),
                new BorderElement("border", 470,30,1540,1540, "border", Color.LightGray, 1.5f, false,false),
                new SpriteElement("fon", 2040, 50, 230, 1500, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 2030,40,250,1520, "border", Color.LightGray, 1f, false,false),
                new SpriteButtonElement("toBattle", 2080, 1180, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "to_battle_button", new Rectangle(0,0,128,128), MenuActions.StartGame, false,false),
                new SpriteButtonElement("back", 2080, 1360, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "back_button", new Rectangle(0,0,128,128), MenuActions.OpenPlayMode, false,false),
                new SpriteElement("grass_pattern", 2085, 85, 140,140, "pattern", Color.LimeGreen, new Rectangle(0,0,8,8), false, false),
                new SpriteButtonElement("grassBorder", 2080, 80, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeColorToGrass, false,false),
                new SpriteElement("forest_pattern", 2085, 445, 140,140, "pattern", Color.DarkGreen, new Rectangle(0,0,8,8), false, false),
                new SpriteButtonElement("forestBorder", 2080, 440, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeColorToForest, false,false),
                new SpriteElement("magic_pattern", 2085, 625, 140,140, "pattern", Color.DarkViolet, new Rectangle(0,0,8,8), false, false),
                new SpriteButtonElement("magicBorder", 2080, 620, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeColorToMagic, false,false),
                new SpriteElement("ruins_pattern", 2085, 265, 140,140, "pattern", Color.DarkSlateBlue, new Rectangle(0,0,8,8), false, false),
                new SpriteButtonElement("ruinsBorder", 2080, 260, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeColorToRuins, false,false),
                    new SpriteElement("shallow_pattern", 2085, 805, 140,140, "pattern", Color.LightBlue, new Rectangle(0,0,8,8), false, false),
                new SpriteButtonElement("shallowBorder", 2080, 800, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeColorToShallow, false,false),
                //
                new SpriteElement("fon", 50, 50, 390, 310, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 40,40,410,330, "border", Color.LightGray, 1f, false,false),
                new SpriteElement("color_pattern", 175, 80, 140,140, "pattern", Color.DarkGreen, new Rectangle(0,0,8,8), false, false),
                new SpriteElement("color_border", 170, 80, 150,150, "icon_menu_border", Color.White, new Rectangle(0,0,128,128), false, false),
                new ButtonElement("color_name", 50,255, 380, 60, "forest", Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ShowTileInfo, false,false),
                //
                new LabelElement ("brushSizeIdentificator", 2080,1010, 135,"1",false,false,Color.White,Font.Large,false,false),
                new SpriteButtonElement("brushSizeBorder", 2080, 980, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_menu_border", new Rectangle(0,0,128,128), MenuActions.ChangeBrushSize, false,false),
                new SpriteElement("fon", 590, 70, 1350, 400, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false,false ),
                new BorderElement("border", 580,60,1370,420, "border", Color.LightGray, 1f, false,false),
                new LabelElement("hint", 620, 100, 1290, "draw_tile_hint",true,true,Color.White,Font.Small, false,false),
                    mission
                //new ButtonElement("back", 1800, 100, 500, 100, Id2Str("cancel"),Font.Large,false, Color.White,
                  //  new Color(255,255,100), new Color(255,255,0), ButtonElement.GoBack, false),
                }, 5, "game_play_drawTile_menu", Mode.BlackGlow, null, false));
            //

            modes.Add("game_play_drawTile_menu_info", new Mode((Mode)modes["game_play_drawTile_menu"], new HudElement[]{
                new SpriteElement("fon", 550, 370, 1460, 740, "pattern", new Color(0,0,40,240), new Rectangle(0,0,8,8),false ,false),
                new BorderElement("border", 540,360,1480,760, "border", Color.LightGray, 1.5f, false,false),
                new LabelElement ("name", 560, 450, 1440, "tileName", true, false, Color.White, Font.Large, false, false),
                new LabelElement ("description", 600, 600, 1360, "tileName_descr", true, true, Color.White, Font.Medium, false, false),
                new ButtonElement("back", 560, 980, 1440, 60, Id2Str("back"),Font.Medium,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.GoBack, false,false),
            }, 5, "tile_info_menu", Mode.SizeGlow, null, true));

            modes.Add("game", new Mode(null, new HudElement[]{
                mainGame,
                //Hud elements
                new SpriteElement("lowpanel", -300, 1320, 1600, 400, "hud_lowpanel", new Color(255,255,255), new Rectangle(0,0,1024,256),false,false ),
                new SpriteElement("upperpanel", 1960, -120, 800, 400, "hud_upperpanel", new Color(255,255,255), new Rectangle(0,0,512,256),false,false ),
                new SpriteButtonElement("pause", 2380, 10, 150, 150, "", Font.Large, true, Color.White, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "hud_menubutton", new Rectangle(0,0,128,128), MenuActions.GoToContext, false,false),
                new GameButtonElement("first_squad", 18, 1390, 188, 188, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_order_warrior", new Rectangle(0,0,128,128), GameButtonElement.SkillUse1, GameButtonElement.HoverSkillUse,
                    false,false, mainGame, new Rectangle(-300,1350,1400,400)),
                new GameButtonElement("second_squad", 208, 1390, 188, 188,
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_order_warrior", new Rectangle(0,0,128,128), GameButtonElement.SkillUse2, GameButtonElement.HoverSkillUse
                    , false,false, mainGame, new Rectangle(-300,1350,1400,400)),
                new GameButtonElement("third_squad", 398, 1390, 188, 188, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_order_warrior", new Rectangle(0,0,128,128), GameButtonElement.SkillUse3, GameButtonElement.HoverSkillUse
                    , false,false, mainGame, new Rectangle(-300,1350,1400,400)),
                new GameButtonElement("fourth_squad", 588, 1390, 188, 188,
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_order_warrior", new Rectangle(0,0,128,128), GameButtonElement.SkillUse4, GameButtonElement.HoverSkillUse
                    , false,false, mainGame, new Rectangle(-300,1350,1400,400)),
                new GameButtonElement("fifth_squad", 778, 1390, 188, 188, 
                    new Color(175,175,175), new Color(100,100,100),
                    Color.White, "icon_order_warrior", new Rectangle(0,0,128,128), GameButtonElement.SkillUse5, GameButtonElement.HoverSkillUse
                    , false,false, mainGame, new Rectangle(-300,1350,1400,400)),
                new LabelElement ("limit", 2080, 30, 300, "10/14", false, false, Color.White, Font.Medium, false,false),
                new LabelElement ("first_squad_count", 120, 1507, 80, "9", false, false, Color.White, Font.Medium, false,false),
                new LabelElement ("second_squad_count", 310, 1507, 80, "9", false, false, Color.White, Font.Medium, false,false),
                new LabelElement ("third_squad_count", 500, 1507, 80, "9", false, false, Color.White, Font.Medium, false,false),
                new LabelElement ("fourth_squad_count", 690, 1507, 80, "9", false, false, Color.White, Font.Medium, false,false),
                new LabelElement ("fifth_squad_count", 880, 1507, 80, "9", false, false, Color.White, Font.Medium, false,false),
                //
                mission
            }, 5000, "game", Mode.Nothing, null, false));
            //
            modes.Add("game_context_menu", new Mode((Mode)modes["game"], new HudElement[]{
                new SpriteElement("fon", 580, 580, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),true, true ),
                new SpriteElement("fon", 580, 830, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),true, true ),   
                new ButtonElement("continue", 960, 670, 600,
                    100, Id2Str("continue"), Font.Large, false, Color.White, new Color(255,255,100), 
                    Color.Yellow, MenuActions.GoBack, true,true),
                new ButtonElement("concede", 960, 920, 600,
                    100, Id2Str("concede"), Font.Large, false, Color.White, new Color(255,255,100), 
                    Color.Yellow, MenuActions.Forfeit, true,true),
                new ContextMenuElement()
                }, 5000, "context_menu", Mode.Nothing, null, false));

            modes.Add("game_endGame_menu", new Mode((Mode)modes["game"], new HudElement[]{
                new SpriteElement("fon", 580, 1100, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),true, false ),
                new ButtonElement("ok", 900, 1195, 760, 100, Id2Str("ok"),Font.Large,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ReturnInPlayMode, true,false),
                mission
                }, 5000, "loose_menu", Mode.Nothing, null, true));

            modes.Add("game_endGame_menu_reward", new Mode((Mode)modes["game"], new HudElement[]{
                new SpriteElement("fon", 580, 1100, 1400, 300, "button_fon", new Color(255,255,255,140), new Rectangle(0,0,512,128),true, false ),
                new ButtonElement("ok", 900, 1195, 760, 100, Id2Str("ok"),Font.Large,false, Color.White,
                    new Color(255,255,100), new Color(255,222,0), MenuActions.ReturnInRewardMode, true,false),
                mission
                }, 5000, "loose_menu", Mode.Nothing, null, true));
        }

        public static void LoadDataThreadMain (object objs)
        {
            Game1 game = (Game1)((object[])objs)[0];
            string targetMode = (string)((object[])objs)[1];
            game.LoadMainContent();
            game.LoadTexturesContent();
            game.PrepareModes();
            game.ProfileLoading();
            game.LoadOptionsMenu();
            game.GoToMode("game_container");
        }

        public static void LoadDataThread(object objs)
        {
            Game1 game = (Game1)((object[])objs)[0];
            string targetMode = (string)((object[])objs)[1];
            game.MainProfile.ChangeProfileParametres(game);
            game.LoadTexturesContent();
            game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].
                Creator(game, game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
            game.GoToMode(targetMode);
        }

        public static void LoadDataThreadBeforeGame (object objs)
        {
            Game1 game = (Game1)((object[])objs)[0];
            string targetMode = (string)((object[])objs)[1];
            GameElement element = (GameElement)((object[])objs)[2];
            MissionInfoElement mission = (MissionInfoElement)((object[])objs)[3];
            string[,] tileSet = (string[,])((object[])objs)[4];
            element.UpdateElementForFirstUsing(game, mission, tileSet, new Random(), mission.TempMission.WinLooseAction);
            element.UpdateHudInfo(game, (Mode)game.Modes[targetMode]);
            element.ChangeHudIcons(game, (Mode)game.Modes[targetMode]);
            game.GoToMode(targetMode);
        }

        public static void ReloadDataThread (object objs)
        {
            Game1 game = (Game1)((object[])objs)[0];
            string targetMode = (string)((object[])objs)[1];
            if (File.Exists(Environment.CurrentDirectory + "\\langs\\" + game.LanguageName + ".mrc"))
            {
                byte[] bytesLangs = Magic.Restore(Environment.CurrentDirectory + "\\langs\\" + game.LanguageName + ".mrc");
                string langs = Encoding.UTF8.GetString(bytesLangs);
                string[] phrases = langs.Split(new char[] { '\n' });
                for (int i = 0; i < phrases.Length; i++)
                {
                    string[] content = phrases[i].Split(new char[] { '@' });
                    game.strings.Add(content[0], content[1]);
                }
            }
            game.PrepareModes();
            game.ProfileLoading();
            game.LoadOptionsMenu();
            game.GoToMode("game_container");
        }

        public static void ChangeCrusadeThread (object objs)
        {
            Game1 game = (Game1)((object[])objs)[0];
            string targetMode = (string)((object[])objs)[1];
            Mode gamePlay = (Mode)game.Modes["game_play"];
            if(game.MainProfile.Crusades.Count>0)
            {
                game.MainProfile.MissionsSet.Missions[2][1].TextureName = "hero_selector_"+
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Difficulty.ToString();
                game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].Creator(game,
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
            }
            else
            {
                game.MainProfile.MissionsSet.Missions[2][1].TextureName = "hero_selector_empty";
            }
            ObserverElement observer = (ObserverElement)gamePlay.Elements[6];
            observer.UpdateSet();
            game.MainProfile.ChangeProfileParametres(game);
            game.GoToMode(targetMode);
        }

        public static void LoadData (object[] objects)
        {
            Game1 game = (Game1)objects[0];
            string targetMode = (string)(objects)[1];
            game.Content.Unload();
            game.Textures.Clear();
            game.LoadLoadingContent();
            if (targetMode == "main_modif")
            {
                game.Textures.Add("loadingScreen", game.Content.Load<Texture2D>("loadingScreen"));
                game.LoadingThread = new Thread(new ParameterizedThreadStart(LoadDataThreadMain));
            }
            else
            {
                game.LoadingThread = new Thread(new ParameterizedThreadStart(LoadDataThread));
            }
            game.LoadingThread.Start(objects);
        }

        public static void ReloadLanguageAndGame (object[] objects)
        {
            Game1 game = (Game1)objects[0];
            string targetMode = (string)objects[1];
            game.strings.Clear();
            game.Modes.Clear();
            game.Modes.Add("loadingScreen", new Mode(null, new HudElement[]{
                new SpriteElement("loadingScreen", -160,-100,2880,1800,"loadingScreen",Color.White,new Rectangle(0,0,1415,849),
                    false,false),
                new LoadingWheelElement("loading", 2400,1460,200,200,"loadingWheel",Color.White,1,Game1.LoadData,false,false),
                new LabelElement("loading_name",40,1420,2560,"loading",true,false,new Color(255,243,113),Font.Large,false,false)
                }, 5, "loadingScreen", Mode.BlackGlow, null, false));
            game.LoadingThread = new Thread(new ParameterizedThreadStart(ReloadDataThread));
            game.LoadingThread.Start(objects);
        }

        public static void LoadDataBeforeGame(object[] objects)
        {
            Game1 game = (Game1)objects[0];
            game.LoadingThread = new Thread(new ParameterizedThreadStart(LoadDataThreadBeforeGame));
            game.LoadingThread.Start(objects);
        }

        public static void ChangeCrusade(object[] objects)
        {
            Game1 game = (Game1)objects[0];
            string targetMode = (string)objects[1];
            game.LoadingThread = new Thread(new ParameterizedThreadStart(ChangeCrusadeThread));
            game.LoadingThread.Start(objects);
        }
    }
}