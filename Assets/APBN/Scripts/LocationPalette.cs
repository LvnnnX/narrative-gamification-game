using UnityEngine;

namespace APBN
{
    public static class LocationPalette
    {
        public static Color BgColor(string location) => location switch
        {
            "rumah lama Agus" => new Color(0.45f, 0.55f, 0.65f),
            "depan rumah Nenek" => new Color(0.56f, 0.78f, 0.65f),
            "kamar lama ayah" => new Color(0.55f, 0.52f, 0.48f),
            "paon/dapur" => new Color(0.65f, 0.58f, 0.42f),
            "natah rumah" => new Color(0.52f, 0.72f, 0.78f),
            "pasar desa" => new Color(0.82f, 0.68f, 0.45f),
            "bale banjar" => new Color(0.58f, 0.62f, 0.55f),
            "natah sore hari" => new Color(0.75f, 0.52f, 0.38f),
            "area banten" => new Color(0.62f, 0.48f, 0.68f),
            "rumah tetangga" => new Color(0.68f, 0.62f, 0.55f),
            "teras rumah" => new Color(0.52f, 0.72f, 0.82f),
            "rumah Nenek + epilog" => new Color(0.92f, 0.75f, 0.48f),
            _ => new Color(0.56f, 0.82f, 0.68f)
        };

        public static Sprite BackgroundSprite(string location)
        {
            var slug = location switch
            {
                "rumah lama Agus" => "rumah_lama_agus",
                    "rumah lama Agus, hujan" => "rumah_lama_agus",
                "depan rumah Nenek" => "depan_rumah_nenek",
                "kamar lama ayah" => "kamar_lama_ayah",
                    "kamar ayah, sore" => "kamar_lama_ayah",
                    "kamar ayah, malam, hujan" => "kamar_lama_ayah",
                "paon/dapur" => "paon_dapur",
                    "paon (dapur)" => "paon_dapur",
                    "dapur" => "paon_dapur",
                "natah rumah" => "natah_rumah",
                    "halaman rumah" => "natah_rumah",
                    "natah" => "natah_rumah",
                    "natah, rumah Nenek" => "natah_rumah",
                "pasar desa" => "pasar_desa",
                "bale banjar" => "bale_banjar",
                    "banjar" => "bale_banjar",
                "natah sore hari" => "natah_sore_hari",
                    "natah malam" => "natah_sore_hari",
                    "natah, sore" => "natah_sore_hari",
                    "sungai" => "natah_sore_hari",
                "area banten" => "area_banten",
                    "pura desa" => "area_banten",
                "rumah tetangga" => "rumah_tetangga",
                    "jalan menuju rumah tetangga" => "rumah_tetangga",
                "teras rumah" => "teras_rumah",
                    "teras malam → natah pagi" => "teras_rumah",
                "rumah Nenek + epilog" => "rumah_nenek_epilog",
                _ => null
            };
            var tex = string.IsNullOrEmpty(slug) ? null : Resources.Load<Texture2D>($"APBN/Backgrounds/bg_{slug}");
            return tex == null ? null : Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Color AccentColor(string location) => location switch
        {
            "rumah lama Agus" => new Color(0.35f, 0.4f, 0.55f),
            "depan rumah Nenek" => new Color(0.25f, 0.52f, 0.45f),
            "kamar lama ayah" => new Color(0.42f, 0.38f, 0.32f),
            "paon/dapur" => new Color(0.48f, 0.38f, 0.22f),
            "natah rumah" => new Color(0.28f, 0.52f, 0.6f),
            "pasar desa" => new Color(0.62f, 0.45f, 0.25f),
            "bale banjar" => new Color(0.32f, 0.42f, 0.35f),
            "natah sore hari" => new Color(0.55f, 0.32f, 0.18f),
            "area banten" => new Color(0.42f, 0.28f, 0.48f),
            "rumah tetangga" => new Color(0.48f, 0.42f, 0.35f),
            "teras rumah" => new Color(0.32f, 0.52f, 0.62f),
            "rumah Nenek + epilog" => new Color(0.72f, 0.55f, 0.28f),
            _ => new Color(0.25f, 0.52f, 0.45f)
        };

        public static string LocationLabel(string location) => location switch
        {
            "rumah lama Agus" => "Rumah Lama Agus",
            "rumah lama Agus, hujan" => "Rumah Lama Agus - Hujan",
            "depan rumah Nenek" => "Depan Rumah Nenek",
            "kamar lama ayah" => "Kamar Ayah",
            "kamar ayah, sore" => "Kamar Ayah - Sore",
            "kamar ayah, malam, hujan" => "Kamar Ayah - Malam Hujan",
            "paon/dapur" => "Paon / Dapur",
            "paon (dapur)" => "Paon / Dapur",
            "natah rumah" => "Natah — Halaman",
            "natah, rumah Nenek" => "Natah Rumah Nenek",
            "pasar desa" => "Pasar Desa",
            "bale banjar" => "Bale Banjar",
            "natah sore hari" => "Natah — Sore Hari",
            "natah, sore" => "Natah - Sore Hari",
            "area banten" => "Area Banten",
            "rumah tetangga" => "Rumah Tetangga",
            "jalan menuju rumah tetangga" => "Jalan Menuju Rumah Tetangga",
            "teras rumah" => "Teras Rumah",
            "teras malam → natah pagi" => "Teras Malam - Natah Pagi",
            "rumah Nenek + epilog" => "Rumah Nenek",
            _ => location
        };
    }
}
