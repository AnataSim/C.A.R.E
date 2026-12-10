using System;
using System.Collections.Generic;
using UnityEngine;

namespace CARE.Story
{
    [Serializable]
    public class DialogueLine
    {
        public string speaker;     // "NARATOR", "PENJELAJAH", "DOCTOR SAWIT MAN", "UI / PETUNJUK"
        [TextArea(2, 5)]
        public string text;
        public string portraitKey; // "penjelajah", "sawit_man", "monyet", "harimau", "none"
        public string sfxCue;
        public string backgroundKey; // path to Resources sprite background for this line/scene
        public string cardPosition;  // "bottom", "top", "center_card"
        public string stageActor;    // "none", "mc", "animal", "both"

        public DialogueLine(string speaker, string text, string portraitKey = "none", string sfxCue = "", string backgroundKey = "", string cardPosition = "bottom", string stageActor = "none")
        {
            this.speaker = speaker;
            this.text = text;
            this.portraitKey = portraitKey;
            this.sfxCue = sfxCue;
            this.backgroundKey = backgroundKey;
            this.cardPosition = cardPosition;
            this.stageActor = stageActor;
        }
    }

    [Serializable]
    public class HiddenItemData
    {
        public string itemName;
        [TextArea(2, 4)]
        public string popupNote;
        public string spriteName;

        public HiddenItemData(string itemName, string popupNote, string spriteName)
        {
            this.itemName = itemName;
            this.popupNote = popupNote;
            this.spriteName = spriteName;
        }
    }

    [Serializable]
    public class AnimalEncyclopediaData
    {
        public string animalKey;
        public string commonName;
        public string scientificName;
        [TextArea(2, 4)] public string taxonomy;
        [TextArea(2, 4)] public string habitat;
        [TextArea(2, 4)] public string diet;
        [TextArea(2, 4)] public string openingQuote;
        public bool isUnlocked;

        public AnimalEncyclopediaData(string key, string common, string scientific, string taxonomy, string habitat, string diet, string quote, bool unlocked = false)
        {
            this.animalKey = key;
            this.commonName = common;
            this.scientificName = scientific;
            this.taxonomy = taxonomy;
            this.habitat = habitat;
            this.diet = diet;
            this.openingQuote = quote;
            this.isUnlocked = unlocked;
        }
    }

    public static class CareStoryDatabase
    {
        // ----------------- OPENING STORY SCENES (SESUAI DOKUMEN STORY OPENING) -----------------
        public static List<DialogueLine> Scene01_HutanTerbakar = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Hutan tropis menjadi tempat hidup bagi berbagai jenis tumbuhan dan satwa. Setiap bagian ekosistem memiliki peran dalam menjaga keseimbangannya.", "none", "fire", "Environtment/BackgroundOpening", "bottom", "none"),
            new DialogueLine("NARATOR", "Namun, sebagian kawasan hutan kini mengalami kerusakan akibat pembukaan lahan yang tidak bertanggung jawab dan kebakaran.", "none", "", "Environtment/BackgroundOpening", "bottom", "none"),
            new DialogueLine("NARATOR", "Api dan asap mengubah keadaan hutan. Tempat mencari makan, berlindung, dan berkembang biak bagi satwa ikut terancam.", "none", "", "Environtment/BackgroundOpening", "bottom", "none")
        };

        public static List<DialogueLine> Scene02_SatwaTerdampak = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Satwa liar tidak selalu dapat berpindah dengan mudah ketika habitatnya terganggu.", "none", "", "Environtment/BackgroundOpening", "top", "animal"),
            new DialogueLine("NARATOR", "Sebagian kehilangan tempat berlindung dan sumber makanan.", "none", "", "Environtment/BackgroundOpening", "top", "animal"),
            new DialogueLine("NARATOR", "Sebagian lainnya terpaksa menjauh dari wilayah tempat mereka hidup.", "none", "", "Environtment/BackgroundOpening", "top", "both"),
            new DialogueLine("NARATOR", "Di antara keadaan tersebut, masih ada satwa yang membutuhkan pertolongan.", "none", "", "Environtment/BackgroundOpening", "top", "both")
        };

        public static List<DialogueLine> Scene03_PenjelajahTiba = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Seorang penjelajah tiba di kawasan tersebut setelah mengetahui bahwa hutan mengalami kebakaran.", "none", "", "Environtment/BackgroundOpening", "bottom", "mc"),
            new DialogueLine("PENJELAJAH", "Kondisi hutan ini lebih parah dari yang kubayangkan. Aku harus memeriksa keadaan di sekitar.", "penjelajah_shocked", "", "Environtment/BackgroundOpening", "bottom", "mc")
        };

        public static List<DialogueLine> Scene04_SatwaTerluka = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Di dekat pepohonan yang rusak, penjelajah menemukan seekor satwa yang masih berada di lokasi.", "none", "", "Environtment/BackgroundOpening", "top", "animal"),
            new DialogueLine("PENJELAJAH", "Tenang. Aku tidak akan menyakitimu. Aku akan mencari cara agar kamu bisa dibawa ke tempat yang lebih aman.", "penjelajah_neutral", "", "Environtment/BackgroundOpening", "top", "both")
        };

        public static List<DialogueLine> Scene05_MisiDimulai = new List<DialogueLine>()
        {
            new DialogueLine("PENJELAJAH", "Penjelajah memutuskan untuk membantu satwa yang terdampak sekaligus menelusuri petunjuk di sekitar hutan.", "penjelajah_happy", "", "color_maroon", "center_card", "none"),
            new DialogueLine("NARATOR", "Sebelum melanjutkan perjalanan, penjelajah memastikan satwa tersebut mendapat pertolongan yang diperlukan.", "none", "", "color_maroon", "center_card", "none"),
            new DialogueLine("UI / PETUNJUK", "PERJALANAN DIMULAI!", "none", "nature", "color_maroon", "center_card", "none")
        };

        // ----------------- LOBBY RESTORASI -----------------
        public static List<DialogueLine> LobbyRestorasiIntro = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Setelah meninggalkan lokasi kebakaran, penjelajah tiba di posko habitat restorasi.", "none", "nature", "Environtment/restoration_clinic"),
            new DialogueLine("NARATOR", "Tempat ini akan menjadi klinik dan rumah aman bagi satwa yang berhasil diselamatkan.", "none", "", "Environtment/restoration_clinic"),
            new DialogueLine("NARATOR", "Beberapa satwa masih belum terbuka. Selesaikan misi pada setiap Stage untuk memperoleh reward dan membuka satwa baru.", "none", "", "Environtment/restoration_clinic"),
            new DialogueLine("UI / PETUNJUK", "Pilih satwa yang sudah terbuka untuk melihat informasi. Tekan PLAY untuk memulai misi berikutnya.", "none", "", "Environtment/restoration_clinic")
        };

        // ----------------- BOSS DIALOGUES (STAGE 1-3) -----------------
        public static List<DialogueLine> BossStage1_Intro = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Setelah mengumpulkan petunjuk dari dua lokasi, penjelajah menemukan seseorang yang tampaknya mengetahui lebih banyak tentang perubahan kawasan ini.", "none", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian sudah mengumpulkan cukup banyak catatan. Seharusnya kalian berhenti sampai di sini.", "sawit_man", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("PENJELAJAH", "Kami menemukan perubahan pada kawasan hutan dan dampaknya terhadap satwa. Kami ingin tahu siapa yang bertanggung jawab.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian hanya melihat sebagian kecil dari persoalan ini. Kalian tidak tahu apa yang sedang kalian hadapi.", "sawit_man", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("PENJELAJAH", "Kerusakan habitat tidak bisa dianggap sebagai hal biasa. Kami akan memastikan petunjuk ini diperiksa.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("UI / PETUNJUK", "HADAPI DOCTOR SAWIT MAN. Selesaikan tantangan boss untuk melanjutkan misi.", "none", "", "FigmaUI/Concept/background-fight-Orang-Hutan")
        };

        public static List<DialogueLine> BossStage1_Defeat = new List<DialogueLine>()
        {
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian belum memahami seluruh ceritanya. Ini belum berakhir.", "sawit_man", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("PENJELAJAH", "Kami akan terus menelusuri petunjuk yang ada.", "penjelajah_happy", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("NARATOR", "Doctor Sawit Man mundur. Petunjuk yang terkumpul membuka jalan untuk melanjutkan investigasi.", "none", "", "FigmaUI/Concept/background-fight-Orang-Hutan"),
            new DialogueLine("NARATOR", "Misi pada Stage ini telah selesai. Lanjutkan perjalanan untuk memulihkan kawasan berikutnya.", "none", "", "FigmaUI/Concept/background-fight-Orang-Hutan")
        };

        public static List<DialogueLine> BossStage2_Intro = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Catatan dan dokumentasi dari Stage sebelumnya membantu penjelajah menelusuri lokasi berikutnya.", "none", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian masih mengikuti jejak itu? Aku sudah memperingatkan kalian untuk berhenti.", "sawit_man", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("PENJELAJAH", "Petunjuk dari lokasi berbeda saling berkaitan. Kami tidak akan mengabaikan kerusakan yang terjadi.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("DOCTOR SAWIT MAN", "Satu kawasan yang rusak bukan berarti kalian memahami seluruh persoalannya.", "sawit_man", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("PENJELAJAH", "Justru karena itu kami mengumpulkan informasi dari beberapa tempat. Semua petunjuk harus diperiksa.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("UI / PETUNJUK", "DOCTOR SAWIT MAN KEMBALI MENGHADANG. Selesaikan tantangan boss.", "none", "", "FigmaUI/Concept/background-fight-Gajah-Asia")
        };

        public static List<DialogueLine> BossStage2_Defeat = new List<DialogueLine>()
        {
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian semakin dekat, tetapi masih ada satu bagian yang belum kalian lihat.", "sawit_man", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("PENJELAJAH", "Kalau begitu, kami akan mencari bagian yang belum ditemukan itu.", "penjelajah_happy", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("NARATOR", "Doctor Sawit Man kembali mundur. Petunjuk yang diperoleh mengarah pada area pemulihan hutan.", "none", "", "FigmaUI/Concept/background-fight-Gajah-Asia"),
            new DialogueLine("NARATOR", "Misi pada Stage ini telah selesai. Lanjutkan perjalanan untuk memulihkan kawasan berikutnya.", "none", "", "FigmaUI/Concept/background-fight-Gajah-Asia")
        };

        public static List<DialogueLine> BossStage3_Intro = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Dari seluruh petunjuk yang dikumpulkan, penjelajah akhirnya menemukan hubungan antara keputusan pembukaan lahan dan kerusakan yang terjadi di kawasan hutan.", "none", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("DOCTOR SAWIT MAN", "Kalian berhasil sampai sejauh ini. Apa lagi yang ingin kalian buktikan?", "sawit_man", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("PENJELAJAH", "Petunjuk dari beberapa lokasi menunjukkan pola yang sama. Kami tidak akan membiarkan kerusakan ini diabaikan.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("DOCTOR SAWIT MAN", "Aku mengira pembukaan lahan akan memberi keuntungan tanpa menimbulkan akibat sebesar ini.", "sawit_man", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("PENJELAJAH", "Keputusan yang tidak bertanggung jawab berdampak pada hutan dan kehidupan satwa. Dampaknya tidak bisa dihapus begitu saja.", "penjelajah_angry", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("DOCTOR SAWIT MAN", "Aku tidak bisa menyangkal catatan dan dokumentasi yang kalian temukan.", "sawit_man", "", "FigmaUI/Concept/background-fight-dr-sawit"),
            new DialogueLine("UI / PETUNJUK", "PERTARUNGAN TERAKHIR. Selesaikan tantangan untuk mengakhiri konflik.", "none", "", "FigmaUI/Concept/background-fight-dr-sawit")
        };

        public static List<DialogueLine> BossStage3_Defeat = new List<DialogueLine>()
        {
            new DialogueLine("DOCTOR SAWIT MAN", "Aku mengakui bahwa tindakanku telah menyebabkan kerusakan. Aku harus bertanggung jawab atas keputusan itu.", "sawit_man", "", "Environtment/scene_victory"),
            new DialogueLine("PENJELAJAH", "Mengakui kesalahan adalah langkah awal. Pemulihan hutan membutuhkan tindakan nyata dan pengawasan.", "penjelajah_neutral", "", "Environtment/scene_victory"),
            new DialogueLine("DOCTOR SAWIT MAN", "Aku bersedia menyerahkan informasi yang kuberikan dan mendukung proses pemulihan sesuai aturan yang berlaku.", "sawit_man", "", "Environtment/scene_victory"),
            new DialogueLine("NARATOR", "Konfrontasi berakhir. Namun, pekerjaan untuk memulihkan hutan dan melindungi satwa masih harus dilanjutkan.", "none", "", "Environtment/scene_victory"),
            new DialogueLine("NARATOR", "Misi pada Stage ini telah selesai. Lanjutkan perjalanan untuk memulihkan kawasan berikutnya.", "none", "", "Environtment/scene_victory")
        };

        // ----------------- ENDING SCENES -----------------
        public static List<DialogueLine> Ending_Scene = new List<DialogueLine>()
        {
            new DialogueLine("NARATOR", "Setelah rangkaian misi selesai, satwa yang berhasil diselamatkan mendapat tempat yang lebih aman.", "none", "", "Environtment/scene_victory"),
            new DialogueLine("NARATOR", "Pemulihan hutan membutuhkan waktu. Pepohonan, sumber air, dan tempat berlindung perlu dijaga agar ekosistem dapat kembali berfungsi.", "none", "", "Environtment/scene_victory"),
            new DialogueLine("PENJELAJAH", "Kita sudah membantu beberapa satwa. Tetapi menjaga hutan tidak berhenti setelah satu misi selesai.", "penjelajah_happy", "", "Environtment/scene_victory"),
            new DialogueLine("NARATOR", "Hutan bukan sekadar kumpulan pepohonan. Hutan adalah rumah bagi berbagai kehidupan.", "none", "", "Environtment/scene_victory"),
            new DialogueLine("NARATOR", "Melindungi hutan berarti menjaga habitat, sumber makanan, dan keseimbangan ekosistem.", "none", "", "Environtment/scene_victory"),
            new DialogueLine("PENJELAJAH", "Setiap tindakan untuk menjaga lingkungan memiliki arti. Mulailah dengan peduli dan bertanggung jawab.", "penjelajah_happy", "nature", "Environtment/scene_victory"),
            new DialogueLine("UI / PETUNJUK", "C.A.R.E — CEGAH. API. RAWAT. EKOSISTEM. Terima kasih telah membantu menjaga hutan dan satwa.", "none", "", "Environtment/scene_victory")
        };

        // ----------------- HIDDEN OBJECT ITEMS & POPUP NOTES -----------------
        public static List<HiddenItemData> Stage1_Level1_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Kotak P3K", "Perlengkapan pertolongan pertama dapat membantu penanganan awal. Satwa yang terluka tetap perlu diperiksa oleh petugas konservasi yang kompeten.", "kotak_p3k"),
            new HiddenItemData("Botol air", "Air bersih penting bagi manusia dan satwa. Ketersediaan sumber air juga menjadi bagian dari habitat yang perlu dijaga.", "botol_air"),
            new HiddenItemData("Kain bersih", "Perlengkapan sederhana dapat membantu proses penanganan awal. Penanganan satwa liar sebaiknya dilakukan oleh petugas terlatih.", "kain_bersih"),
            new HiddenItemData("Peta kawasan", "Peta membantu menunjukkan lokasi terdampak dan jalur menuju area yang lebih aman.", "peta_kawasan"),
            new HiddenItemData("Jejak kaki satwa", "Jejak dapat menjadi petunjuk bahwa satwa pernah melintas di area tersebut. Pengamatan jejak membantu memahami pergerakan satwa.", "jejak_kaki_satwa")
        };

        public static List<HiddenItemData> Stage1_Level2_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Sarang kosong", "Pepohonan dapat menjadi tempat berlindung dan berkembang biak bagi banyak satwa. Kerusakan pohon dapat menghilangkan tempat tersebut.", "sarang_kosong"),
            new HiddenItemData("Dahan patah", "Struktur pohon menyediakan jalur dan tempat beraktivitas bagi satwa arboreal. Kerusakan vegetasi mengubah kondisi habitat.", "dahan_patah"),
            new HiddenItemData("Daun terbakar", "Kebakaran dapat merusak tumbuhan yang menjadi bagian dari sumber makanan dan perlindungan satwa.", "daun_terbakar"),
            new HiddenItemData("Catatan pengamatan", "Catatan lapangan membantu membandingkan keadaan habitat sebelum dan sesudah gangguan.", "catatan_pengamatan"),
            new HiddenItemData("Foto habitat", "Dokumentasi visual dapat membantu tim konservasi menilai perubahan kondisi suatu lokasi.", "foto_habitat")
        };

        public static List<HiddenItemData> Stage2_Level1_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Patok penanda", "Penanda kawasan dapat membantu menunjukkan batas atau titik pengamatan. Maknanya perlu dibaca bersama peta dan dokumen pendukung.", "patok_penanda"),
            new HiddenItemData("Peta lahan", "Peta membantu melihat perubahan penggunaan ruang. Informasi peta perlu diperiksa agar tidak disalahartikan.", "peta_lahan"),
            new HiddenItemData("Foto sebelum", "Dokumentasi kondisi awal dapat digunakan sebagai pembanding untuk melihat perubahan kawasan.", "foto_sebelum"),
            new HiddenItemData("Foto sesudah", "Perbandingan foto membantu mengenali perubahan tutupan vegetasi dan kondisi permukaan tanah.", "foto_sesudah"),
            new HiddenItemData("Lembar pengamatan", "Pengamatan terstruktur membantu mencatat kondisi lapangan secara konsisten.", "lembar_pengamatan")
        };

        public static List<HiddenItemData> Stage2_Level2_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Buku catatan", "Catatan kegiatan dapat membantu menyusun urutan peristiwa. Informasi harus dibandingkan dengan sumber lain.", "buku_catatan"),
            new HiddenItemData("Kartu identitas fiktif", "Identitas pada dokumen menjadi petunjuk untuk mengetahui pihak yang terkait dalam cerita. Periksa informasi melalui prosedur yang benar.", "kartu_identitas_fiktif"),
            new HiddenItemData("Peta bertanda", "Tanda pada peta menunjukkan area yang perlu diperiksa. Tanda tersebut belum cukup untuk menyimpulkan penyebab kerusakan.", "peta_bertanda"),
            new HiddenItemData("Foto kegiatan", "Foto memberikan gambaran aktivitas di lokasi pada waktu tertentu. Konteks dan tanggal dokumentasi tetap penting.", "foto_kegiatan"),
            new HiddenItemData("Salinan laporan", "Laporan dapat membantu menelusuri keputusan dan pengawasan kegiatan. Isi laporan perlu diperiksa secara menyeluruh.", "salinan_laporan")
        };

        public static List<HiddenItemData> Stage3_Level1_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Petunjuk jalur aman", "Jalur evakuasi perlu dipilih dengan memperhatikan kondisi lingkungan dan keselamatan satwa.", "petunjuk_jalur_aman"),
            new HiddenItemData("Wadah air", "Air bersih merupakan kebutuhan dasar satwa. Habitat yang baik perlu memiliki akses terhadap sumber air yang sesuai.", "wadah_air"),
            new HiddenItemData("Persediaan pakan", "Kebutuhan pakan setiap satwa berbeda. Pakan harus disesuaikan dengan jenis dan kondisi satwa.", "persediaan_pakan"),
            new HiddenItemData("Daftar satwa", "Pencatatan membantu petugas mengetahui satwa yang sudah ditemukan, diperiksa, dan dipindahkan.", "daftar_satwa"),
            new HiddenItemData("Catatan pemeriksaan", "Pemeriksaan oleh petugas membantu menentukan kebutuhan perawatan dan pemulihan satwa.", "catatan_pemeriksaan")
        };

        public static List<HiddenItemData> Stage3_Level2_Items = new List<HiddenItemData>()
        {
            new HiddenItemData("Bibit tanaman", "Pemulihan vegetasi perlu memperhatikan jenis tumbuhan yang sesuai dengan ekosistem setempat.", "bibit_tanaman"),
            new HiddenItemData("Label tanaman", "Label membantu memastikan jenis bibit tercatat dan dapat dipantau selama proses penanaman.", "label_tanaman"),
            new HiddenItemData("Peta pemulihan", "Peta membantu merencanakan area pemulihan dan memantau perubahan kawasan dari waktu ke waktu.", "peta_pemulihan"),
            new HiddenItemData("Catatan relawan", "Kegiatan pemulihan membutuhkan koordinasi dan pencatatan pekerjaan agar hasilnya dapat dievaluasi.", "catatan_relawan"),
            new HiddenItemData("Dokumentasi akhir", "Dokumentasi membantu membandingkan kondisi kawasan dan mencatat perkembangan pemulihan.", "dokumentasi_akhir")
        };

        // ----------------- ENCYCLOPEDIA ANIMALS -----------------
        public static List<AnimalEncyclopediaData> Animals = new List<AnimalEncyclopediaData>()
        {
            new AnimalEncyclopediaData(
                "rusa_timor",
                "Rusa Timor",
                "Rusa timorensis",
                "Kingdom: Animalia\nFilum: Chordata\nKelas: Mammalia\nOrdo: Artiodactyla\nFamili: Cervidae\nGenus: Rusa\nSpesies: Rusa timorensis",
                "Rusa Timor dapat ditemukan pada habitat seperti savana, padang rumput, hutan musim, dan kawasan yang memiliki kombinasi vegetasi terbuka serta tutupan pohon.",
                "Rusa Timor merupakan herbivora. Makanannya terutama berupa rerumputan dan berbagai tumbuhan liar.",
                "Rusa Timor merupakan salah satu jenis rusa asli Indonesia. Habitat dan ketersediaan tumbuhan berperan penting bagi kelangsungan hidupnya.",
                false // Awalnya terkunci, hanya terbuka setelah menyelesaikan Stage 1 (2 Level Hidden Object + Boss)
            ),
            new AnimalEncyclopediaData(
                "orangutan",
                "Orangutan",
                "Pongo sp.",
                "Kingdom: Animalia\nFilum: Chordata\nKelas: Mammalia\nOrdo: Primates\nFamili: Hominidae\nGenus: Pongo\nSpesies: Pongo sp.",
                "Orangutan hidup secara alami di hutan tropis Sumatra dan Kalimantan. Mereka sangat bergantung pada pepohonan untuk mencari makan dan membuat sarang.",
                "Sebagian besar makanan orangutan berasal dari tumbuhan, terutama buah hutan, daun muda, tunas, kulit kayu, dan serangga.",
                "Orangutan menghabiskan banyak waktu di pepohonan. Keberadaan hutan yang terjaga menyediakan tempat hidup dan sumber makanan bagi mereka.",
                false // Unlocked after Stage 2
            ),
            new AnimalEncyclopediaData(
                "gajah_asia",
                "Gajah Asia",
                "Elephas maximus",
                "Kingdom: Animalia\nFilum: Chordata\nKelas: Mammalia\nOrdo: Proboscidea\nFamili: Elephantidae\nGenus: Elephas\nSpesies: Elephas maximus",
                "Gajah Asia menggunakan beragam habitat, termasuk hutan dataran rendah dan kawasan bervegetasi terbuka yang memiliki akses air berlimpah.",
                "Gajah Asia merupakan herbivora besar. Makanannya dapat berupa rumput, dahan pohon, ranting, kulit kayu, akar, dan buah.",
                "Gajah membutuhkan ruang jelajah, air, dan tumbuhan sebagai sumber makanan. Perubahan habitat dapat memengaruhi akses mereka terhadap kebutuhan tersebut.",
                false // Unlocked after Stage 3
            ),
            new AnimalEncyclopediaData(
                "harimau",
                "Harimau Sumatera",
                "Panthera tigris sumatrae",
                "Kingdom: Animalia\nFilum: Chordata\nKelas: Mammalia\nOrdo: Carnivora\nFamili: Felidae\nGenus: Panthera\nSpesies: Panthera tigris sumatrae",
                "Hutan hujan tropis dataran rendah hingga kawasan pegunungan di Pulau Sumatera yang membutuhkan kanopi lebat dan tutupan vegetasi utuh.",
                "Karnivora: Memangsa ungulata seperti rusa timor, babi hutan, kancil, dan tapir.",
                "Harimau Sumatera merupakan predator puncak yang menjaga keseimbangan populasi satwa rimba. Kerusakan akibat karhutla mempercepat laju kepunahan spesies langka ini.",
                false // Unlocked after Stage 3 Boss Final
            )
        };
    }
}

