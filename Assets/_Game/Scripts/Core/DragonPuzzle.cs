using System;

namespace SevenKeys
{
    public enum Gem { Hoa, Kim, Moc, Thuy, Loi, Bang, Am }

    // Các ô được đọc từ trái sang phải, từ hàng bắc xuống hàng nam.
    public sealed class DragonPuzzle
    {
        public const int Count = 7;
        public const int MaxErrors = 3;
        public int Errors { get; private set; }
        public bool Full => Array.IndexOf(slots, null) < 0;
        public static readonly string[] Names = { "Hỏa", "Kim", "Mộc", "Thủy", "Lôi", "Băng", "Ám" };
        static readonly Gem[] solution = { Gem.Thuy, Gem.Kim, Gem.Bang, Gem.Hoa, Gem.Am, Gem.Moc, Gem.Loi };
        readonly bool[] owned = new bool[Count];
        readonly Gem?[] slots = new Gem?[Count];
        public int Collected { get; private set; }
        public Gem? Selected { get; private set; }
        public string Hint { get; private set; } = "";
        public bool Has(Gem gem) => owned[(int)gem];
        public Gem? At(int slot) => slots[slot];
        public int Find(Gem gem) => Array.IndexOf(slots, (Gem?)gem);

        public bool Collect(Gem gem)
        {
            if (Has(gem)) return false;
            owned[(int)gem] = true;
            Collected++;
            return true;
        }

        public void Select(Gem gem)
        {
            if (!Has(gem)) return;
            Selected = Selected == gem ? null : (Gem?)gem;
            Hint = "";
        }

        public void Place(int slot)
        {
            Hint = "";
            if (Selected.HasValue)
            {
                // Một viên chỉ có thể chiếm một ô. Nếu trùng, đổi chỗ hai viên.
                int previous = Find(Selected.Value);
                if (previous >= 0) slots[previous] = slots[slot];
                slots[slot] = Selected;
                Selected = null;
            }
            else if (slots[slot].HasValue)
            {
                Selected = slots[slot];
                slots[slot] = null;
            }
            else Hint = "Chọn một viên ngọc bên dưới trước.";
        }

        public void Clear()
        {
            Array.Clear(slots, 0, Count);
            Selected = null;
            Hint = "";
        }

        public bool TrySubmit()
        {
            if (Check()) return true;
            if (Full && Errors < MaxErrors) Errors++;
            return false;
        }

        public bool Check()
        {
            if (Collected < Count || !Full)
            {
                Hint = "Hãy đặt đủ 7 viên ngọc lên bản đồ.";
                return false;
            }
            for (int i = 0; i < Count; i++)
            {
                if (slots[i] == solution[i]) continue;
                Hint = i < 3 ? "Xem lại hàng phía Bắc." : i < 5 ? "Xem lại hai ô giữa." : "Xem lại hàng phía Nam.";
                return false;
            }
            return true;
        }
    }
}
