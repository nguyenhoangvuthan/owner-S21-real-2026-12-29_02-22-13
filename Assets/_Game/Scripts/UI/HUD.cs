using UnityEngine;

namespace SevenKeys
{
    public class HUD : MonoBehaviour
    {
        public PlayerInteraction interaction;
        public Font vietnamese;
        GUIStyle text;
        static readonly Color Ink = new Color32(12,23,36,248);
        static readonly Color Card = new Color32(30,48,65,255);
        static readonly Color Gold = new Color32(255,198,92,255);
        static readonly Color Sky = new Color32(116,235,226,255);
        static readonly Color Dim = new Color32(183,206,218,255);
        static readonly Color Red = new Color32(255,105,82,255);
        static readonly Color Shade = new Color(0.015f,.04f,.075f,.8f);

        static void Box(Rect r, Color color, float radius = 6) =>
            GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);

        void Label(Rect r, string value, int size, Color color, bool left = false)
        {
            text.alignment = left ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter;
            text.fontSize = size;
            text.normal.textColor = color;
            GUI.Label(r,value,text);
        }

        bool Button(Rect r, string caption, bool primary = false)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Color bg = primary ? Gold : Card;
            Box(r,hover ? Color.Lerp(bg, Color.white,.2f) : bg);
            Label(r,caption,16,primary ? Ink : Color.white);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        void OnGUI()
        {
            if (text == null)
            {
                text = new GUIStyle(GUI.skin.label) { padding = new RectOffset(), wordWrap = false };
                if (vietnamese) text.font = vietnamese;
            }
            var game = GameManager.Current;
            var old = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 1080f, Screen.height / 630f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            float w = Screen.width / scale, h = Screen.height / scale;
            if (game.Playing) PlayHUD(game, w, h);
            else
            {
                Box(new Rect(0,0,w,h), Shade,0);
                if (game.State == GameManager.Phase.Puzzle)
                    Puzzle(game, w/2-502, h/2-290);
                else EndScreen(game,w/2,h/2);
            }
            GUI.matrix = old;
        }

        void PlayHUD(GameManager game, float w, float h)
        {
            var gems = game.Gems;
            Box(new Rect(18,18,375,54),Ink);
            Label(new Rect(32,18,148,54),$"NGỌC RỒNG   {gems.Collected}/7",15,Gold,true);
            for (int i=0;i<DragonPuzzle.Count;i++)
            {
                var r = new Rect(181+29*i,33,23,23);
                if (gems.Has((Gem)i)) GUI.DrawTexture(r,GemArt.Icon((Gem)i));
                else Box(r,Card,12);
            }
            Box(new Rect(w-224,18,206,42),Ink);
            Label(new Rect(w-224,18,206,42),game.Online ? "M   /   BẢN ĐỒ" : "CHƯA ĐỒNG BỘ",14,game.Online ? Sky : Dim);
            string prompt = game.map.IsOpen ? "M   /   Đóng bản đồ   •   Lính vẫn di chuyển"
                : game.player.Hidden ? "ĐÃ ẨN TRONG BÀN    /    E để ra" : interaction.Prompt;
            if (!string.IsNullOrEmpty(prompt))
            {
                var r = new Rect(w/2-216,h-76,432,46);
                Box(r,Ink);
                Label(r,prompt,17,Color.white);
                if (interaction.Progress > 0)
                    Box(new Rect(r.x,r.yMax-4,r.width*interaction.Progress,5),Sky);
            }
            if (!string.IsNullOrEmpty(game.Message))
            {
                var r = new Rect(w/2-215,86,430,42);
                Box(r,Ink);
                Label(r,game.Message,16,Gold);
            }
        }

        void EndScreen(GameManager game, float x, float y)
        {
            bool caught = game.State == GameManager.Phase.Wanted;
            bool alarm = game.State == GameManager.Phase.Alarm;
            Color accent = caught || alarm ? Red : Sky;
            Box(new Rect(x-272,y-173,544,346),Ink,14);
            Box(new Rect(x-206,y-137,412,3),accent);
            Label(new Rect(x-250,y-118,500,30),"S E V E N    K E Y S     /     0 1",13,Dim);
            Label(new Rect(x-255,y-93,510,92),alarm ? "BÁO ĐỘNG" : caught ? "WANTED" : "VICTORY",65,accent);
            Label(new Rect(x-250,y+4,500,35),alarm ? "Sai 3 lần    •    Bạn đã thua!" : caught ? $"Bạn đã bị bắt    •    {game.Gems.Collected}/7 ngọc rồng" : "Bạn đã giải được mật mã và vượt ngục!",18,Color.white);
            if (Button(new Rect(x-205,y+66,196,51),"Chơi lại",true)) game.Restart();
            if (Button(new Rect(x+9,y+66,196,51),"Thoát")) game.Quit();
            Label(new Rect(x-250,y+125,500,30),"Chơi lại sẽ bắt đầu từ 0/7.",13,Dim);
        }

        // Bảy điểm chia theo ba hàng của bản đồ nhà tù.
        static readonly Vector2[] positions = {
            new Vector2(104,152),new Vector2(302,152),new Vector2(500,152),
            new Vector2(104,268),new Vector2(500,268),
            new Vector2(104,384),new Vector2(500,384)
        };

        void Puzzle(GameManager game, float x, float y)
        {
            var board = game.Gems;
            GUI.BeginGroup(new Rect(x,y,1004,580));
            Box(new Rect(0,0,1004,580),Ink,15);
            Label(new Rect(30,13,575,42),"BẢN ĐỒ NGỌC RỒNG",25,Gold,true);
            Label(new Rect(30,52,710,25),"Chọn ngọc ở khay, rồi bấm vào ô trên bản đồ. Bấm ngọc đã đặt để nhấc lên.",14,Dim,true);
            if (Button(new Rect(840,22,138,39),"Đóng  ·  Esc")) game.ClosePuzzle();
            Box(new Rect(28,94,548,344),new Color32(24,49,64,255));
            Color line = new Color32(59,92,110,255);
            for (int i=1;i<=8;i++) Box(new Rect(28+i*61,94,1,344),line,0);
            for (int i=1;i<=5;i++) Box(new Rect(28,94+i*57,548,1),line,0);
            Box(new Rect(242,222,120,86),line);
            Box(new Rect(246,226,112,78),Ink);
            Label(new Rect(246,226,112,78),"GIÁM SÁT",13,Dim);
            Label(new Rect(218,95,168,24),"BẮC  /  CỔNG",13,Sky);
            Label(new Rect(218,409,168,25),"NAM  /  SÂN",13,Dim);
            for (int i=0;i<positions.Length;i++)
            {
                Vector2 p = positions[i];
                var slot = new Rect(p.x-45,p.y-34,90,77);
                var placed = board.At(i);
                Box(slot,slot.Contains(Event.current.mousePosition) ? Gold : line,10);
                Box(new Rect(slot.x+2,slot.y+2,86,73),Ink,9);
                if (placed.HasValue)
                {
                    GUI.DrawTexture(new Rect(p.x-19,p.y-27,38,38),GemArt.Icon(placed.Value));
                    Label(new Rect(slot.x,p.y+11,90,27),DragonPuzzle.Names[(int)placed.Value],14,Color.white);
                }
                else Label(slot,(i+1).ToString("00"),23,Dim);
                if (GUI.Button(slot,GUIContent.none,GUIStyle.none)) board.Place(i);
            }
            Label(new Rect(604,94,370,30),"LỜI KHẮC TRÊN CỔNG",16,Gold,true);
            Label(new Rect(604,131,370,161),
                "Kim canh cổng giữa trời Bắc.\nThủy ở bên trái, Băng ở bên phải Kim.\n\nNgang phòng giám sát, Hỏa ở phía Tây,\nÁm ở phía Đông.\n\nDưới sân Nam, Mộc nằm bên trái Lôi.",15,Color.white,true);
            Label(new Rect(604,300,375,30),$"Sai {board.Errors}/{DragonPuzzle.MaxErrors}   •   Sai 3 lần sẽ báo động và thua.",15,board.Errors == 0 ? Dim : Red,true);
            Label(new Rect(604,337,376,38),board.Hint == "" ? "Đặt đủ bảy viên rồi kiểm tra." : board.Hint,15,board.Hint == "" ? Sky : Gold,true);
            if (Button(new Rect(604,389,132,46),"Xếp lại")) board.Clear();
            if (Button(new Rect(748,389,228,46),"Kiểm tra",true)) game.Submit();
            for (int i=0;i<DragonPuzzle.Count;i++)
            {
                var gem = (Gem)i;
                var r = new Rect(28+137*i,462,125,93);
                bool selected = board.Selected == gem;
                int slot = board.Find(gem);
                Box(r,selected ? Gold : r.Contains(Event.current.mousePosition) ? line : Card);
                GUI.DrawTexture(new Rect(r.x+41,471,43,43),GemArt.Icon(gem));
                Label(new Rect(r.x,514,r.width,33),DragonPuzzle.Names[i] + (slot < 0 ? "" : $" · {slot+1:00}"),16,selected ? Ink : Color.white);
                if (GUI.Button(r,GUIContent.none,GUIStyle.none)) board.Select(gem);
            }
            GUI.EndGroup();
        }
    }
}
