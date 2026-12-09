#if UNITY_EDITOR
using System.Collections.Generic;

// Ruh verilerinin İngilizce çevirileri. DemoSetup.ApplyTranslations bunları
// Data_Souls/*.asset içindeki "EN" alanlarına yazar. Asset'teki EN alanı doluysa ÜZERİNE YAZMAZ
// (elle düzeltilen çeviriler korunur) — zorlamak için DemoSetup.ForceTranslations.
public static class Translations_EN
{
    public class Soul
    {
        public string name, backstory;
        public string[] lines;
        public string descA, endA, descB, endB;
    }

    public static readonly Dictionary<string, Soul> Souls = new Dictionary<string, Soul>
    {
        ["Asker"] = new Soul
        {
            name = "Combat Pilot Tarik Watanabe",
            backstory = "Combat Pilot Tarik Watanabe\n\nAliases: (Flieger-Horst 7/204) / Gekitsui-O / East-027\n\nPast: A fighter pilot who sacrificed himself for his country in his previous life.\n\nCause of death: Kamikaze.\n\nLast words: \"I will definitely send an enemy warship to the bottom. Tenno Heika BANZAIII!!!\"",
            lines = new[]
            {
                "Private Watanabe Tarik of Nagasaki, at your command, sir!",
                "...Ah, old habits, forgive me.",
                "I've come to be reincarnated. However you see fit, sir."
            },
            descA = "Be reborn into a middle-class family in America",
            endA = "Tarik was born African-American in America and faced racism for a long time, but somehow he pulled through and became a successful citizen.",
            descB = "Be reborn into a tribe in Africa",
            endB = "Born as a child in his African tribe, Tarik was poorly cared for, was left disabled as a baby, and was declared the village madman."
        },
        ["BasMelek"] = new Soul
        {
            name = "Archangel (The Soul's Name Appears Here)",
            backstory = "ANONYMOUS\n\nHere you can learn about the past lives of the souls who come to you, and use it as a resource for making the right decision.",
            lines = new[]
            {
                "Hello! You must be the new hire.",
                "Welcome... I guess. Anyway, no need for small talk, I'll sum up the job for you.",
                "Ah... and before we start, I should touch on why you're here.",
                "Before becoming an official Ancient Judge, you'll go through a 3-day evaluation period.",
                "At the end of those 3 days I'll come to check on you and decide whether you stay on as permanent staff or get fired.",
                "Hah, let's hope you don't get fired, rookie..."
            },
            descA = "Click to Continue",
            endA = "Alright, now let's see the results of the decisions you made...",
            descB = "Click to Continue",
            endB = "Alright, now let's see the results of the decisions you made..."
        },
        ["BlackMarket"] = new Soul
        {
            name = "Serdar Tezcan",
            backstory = "A TOTAL SCAMMER, BE CAREFUL",
            lines = new[]
            {
                "HELLOOO I'M SERDARR TEZCANNN, KING OF THE SWINDLERS, I've been running the black market for the last 30 years of my life",
                "Sometimes outside a school, sometimes in courthouse hallways, you can run into me anywhere, and once I open my coat you'll find every product under the sun"
            },
            descA = "Get lost",
            endA = "You chased the guy off...",
            descB = "THERE'S A CREEP HEREEE! SECURITYYYY!",
            endB = "Security took him away"
        },
        ["DrEggman"] = new Soul
        {
            name = "Ivo Eggman",
            backstory = "Alias: Dr. Eggman\n\nPast: In his previous life he was a successful doctor who saved many lives.\n\nCause of death: Suicide.\n\nLast words: \"I'm sorry...\"",
            lines = new[]
            {
                "Hello...",
                "I'm Dr. Eggman, at least that's what they called me in my previous life.",
                "Ah... I came here to be reincarnated...",
                "so, you see, I have a favor to ask.",
                "In my previous life I had a family I loved more than life itself...",
                "1 daughter, 1 son and the most beautiful wife in the world.",
                "But... they came here before me and were reincarnated, I think.",
                "Is there any chance I could be with them again?",
                "Please?"
            },
            descA = "Reincarnate next to his family",
            endA = "He is reunited with his family, but things are weirder this time, because now the father is the daughter, the son is the mother, and the wife is the big brother…",
            descB = "Reincarnate as a baby in the middle of a war",
            endB = "A missile hits the hospital where he is born, and he dies…"
        },
        ["EmperrorArgall"] = new Soul
        {
            name = "Argall von Minos",
            backstory = "Aliases: Great Emperor of the South / Bringer of Prosperity / Herald of Tyranny\n\nPast: An emperor who brought prosperity to his country and people in his previous life, but oppressed and enslaved the nations he waged war on.\n\nCause of death: Assassination.\n\nLast words: \"Et tu, Brute...\"",
            lines = new[]
            {
                "Greetings.",
                "I am the Exalted Emperor Argall von Minos.",
                "I have come here to be reincarnated.",
                "I hope you make the right decision."
            },
            descA = "Be reborn into a noble family",
            endA = "In the noble family he was born into, he had a chance to become emperor again, but he was an incredibly lazy man and did nothing but waste his potential. In the end he fell victim to an assassination by his siblings, who were fighting over the throne…",
            descB = "Be born a slave in a puppet state ruled by the empire",
            endB = "You might think this man, whose every day was torture from the moment he was born a slave, would be crushed under his fate. But he stood up to every hardship of his life, broke free of slavery, and built a revolutionary army that overthrew the empire and declared a republic in his homeland. On top of that, he not only brought prosperity to his country; having tasted tyranny himself, he took an anti-war stance and led a great revolution of peace and prosperity. Having changed his world completely, he retired in his 80s and closed his eyes for the last time in a peaceful lake house."
        },
        ["Kurbagakiz"] = new Soul
        {
            name = "Yue Xue",
            backstory = "Past: An ordinary frog living in China in her previous life.\n\nCause of death: A firecracker exploded inside her...\n\nLast words: \"RIBBBBBIIIIT!!!\"",
            lines = new[]
            {
                "Hewwo, ribb — oh, sorry.",
                "Um, I came to be reincarnated... eeee, if possible, not China...",
                "I hate Chinese kids..."
            },
            descA = "Be reborn as a human into a poor family in China",
            endA = "Reborn as a boy into a poor family in China, he was made a child laborer at a young age and put to work for Temu. Not much changed when he grew up; as a factory worker, he passed away from cancer in his 40s.",
            descB = "Be born as the most likely heir to the throne of the Mount Hua Sect",
            endB = "Being the most likely heir makes her the envy of the sect, and before the ceremony where she is to be proclaimed empress, poison is mixed into her face powder. Right in the middle of the ceremony she dies in agony, screaming, with blood streaming from her eyes…"
        },
        ["Kuro"] = new Soul
        {
            name = "Kurourushi",
            backstory = "Past: A bug living in an abandoned apartment building in its previous life.\n\nCause of death: Old age.\n\nLast words: \"Wihömm Wihömm\"",
            lines = new[]
            {
                "Wiikkk, wik wiikk wik wikk wiiikkk wiwik.",
                "Wikkiwik wiwi wiwiwik wikkk, wiwik wiik wiwik."
            },
            descA = "Be reborn as a stray cat",
            endA = "In its life as a cat it saved many creatures, and was killed when a car ran it over…",
            descB = "Be reborn as a Turkish teenager",
            endB = "What could he possibly have been through in Türkiye to end up like this..."
        },
        ["KuroDizo"] = new Soul
        {
            name = "Kuro Dizo",
            backstory = "Look what Türkiye did to this bug",
            lines = new[]
            {
                "We go out one way and come back another, BROOOOO!",
                "There's plenty of us too, just so you know, bruv!",
                "Judge, sort me out a good fate or I'll mess you up, ya hear!"
            },
            descA = "Call security",
            endA = "Security took him away",
            descB = "Be reborn as a germ at Sakura Jam",
            endB = "He's watching us right now"
        },
        ["Leopar"] = new Soul
        {
            name = "Prince Rawfield",
            backstory = "Aliases: Last Heir of the Lost Dynasty / Ruler of the Spotted\n\nPast: In his previous life he was a prince who reigned over the leopards, and the last heir to the throne.\n\nCause of death: Died in a war in the animal kingdom.\n\nLast words: \"ROOOAARRRR, YOU TRAITOROUS BASTARD!\"",
            lines = new[]
            {
                "You... are you some kind of clerk?",
                "(sniffs) I see, so you're not a mortal like us.",
                "I've never seen an Ancient Judge before…",
                "Hmm, by the way, there's a power in this realm that dulls my sense of smell.",
                "When I sniffed you a moment ago, you smelled different...",
                "Or is that an ability only you immortals have?",
                "Anyway, I came here to be born once more.",
                "To rise... from my ashes.",
                "Show me the way, Judge."
            },
            descA = "Revive him as a Battle Beast",
            endA = "He slaughters everything until nothing in his universe can match him, ends up alone in an entire universe, and finally takes his own life…",
            descB = "Revive him as a European citizen in the ordinary human world",
            endB = "He is reborn as a boy in Italy and takes an interest in politics at a young age. He studies law at university and goes straight into politics after graduating. He deliberately stays in the opposition and never tries to become president; he believes that cornering the government from the opposition will be more fun than being president. But curiosity gets the better of him, he rises in the elections and comes to power. He runs the country until he is 60 and keeps it in good shape; yet the weight of the job turns him into a senile old man, a grumpy retired grandpa. No one is left around him, and he closes his eyes alone at the age of 84."
        },
        ["Sokrates"] = new Soul
        {
            name = "Socrates",
            backstory = "Aliases: Absolute Rage Baiter / Plato's Imaginary Friend\n\nPast: An Athenian Greek philosopher regarded as one of the founders of Western philosophy, who pioneered the tradition of moral thought. Socrates left no written works; his ideas spread to the world largely through the dialogues recorded by his students Plato and Xenophon, and they have annoyed... ahem... I mean, made many people think.\n\nCause of death: Executed by poison.\n\nLast words: \"Crito, we owe a rooster to Asclepius; don't forget to pay the debt.\"",
            lines = new[]
            {
                "Hey, have you seen a skeleton anywhere around here?",
                "...Fine, let's try something else",
                "If judging is your power, what are you without it?",
                "..Agh, I wasn't expecting an answer anyway...",
                "Aren't you a bit too quiet?",
                "Anyway, you're the absolute authority here, it's not my place to speak...",
                "or is it? ...Whatever, go on, make your decision."
            },
            descA = "Be born as a baby girl in China",
            endA = "is killed the moment she is born…",
            descB = "Be born as a baby girl in Arabia",
            endB = "seeing that she is a girl the moment she is born, her family buries her alive…"
        },
        ["Taylandli"] = new Soul
        {
            name = "Cherry Mintra",
            backstory = "Past: Reincarnated twice before; in the previous life, a ladyboy living in Thailand.\n\nCause of death: Shot with a gun.\n\nLast words: \"Wait, I can explain.\"",
            lines = new[]
            {
                "Hey there, handsome.",
                "My name is Mintra, but you can call me Mint...",
                "Sooo, handsome, got a nice fate for me?"
            },
            descA = "Be born into a middle-income family in Russia",
            endA = "Born as a girl in Russia, she lives an average life. At 15 she is heavily influenced by the LGBTQ movement, feels like a boy, and decides to transition. In his 30s he hits a midlife crisis and realizes it was a mistake. Life goes on as an ordinary office worker, all the way into the 90s, until passing away of old age.",
            descB = "Be born African-American in America",
            endB = "Born a boy in Los Angeles, he gets into gang life at 14 and joins the Crips (the Blues / West Side). In his 20s he becomes close friends with celebrities like Ice Cube, Dr. Dre, Snoop Dogg and 2Pac. At 24 a huge gang war breaks out, and he is shot and killed in the middle of it."
        },
        ["Terzi"] = new Soul
        {
            name = "Takaba Yuki",
            backstory = "Alias: The Most Trusted Tailor Around\n\nPast: This is her 3rd reincarnation. She was a tailor in her previous lives too, and that barely ever changed. She always donated the extra money she earned to people in need and to stray animals, and the clothes she sewed were very popular.\n\nCause of death: Cancer.\n\nLast words: \"Don't worry, sweetheart, I'll get better soon and spend lots of time with you.\"",
            lines = new[]
            {
                "Ah... hello, I'm Yuki.",
                "Um, this is a little shameless, but is there any way I could be reincarnated next to my daughter again?",
                "She's probably all alone in the world right now, she's adopted, so there's no one but me to look after her...",
                "Ah, my sweet girl. Would you let me go back to her?",
                "If I can be of any help to her at all, I'll accept anything..."
            },
            descA = "Be reborn as a dog next to her daughter",
            endA = "She was reincarnated as a dog next to her daughter, but could never help her. The girl was left without a family and taken back to the orphanage; Yuki could never be by her side. With no one to feed her outside, she starved to death…",
            descB = "Be reborn into a wealthy family in Japan",
            endB = "She lives her life in comfort without ever compromising her kindness. Carrying on as a tailor once again, Yuki grows old and dies with a happy ending."
        },
    };

    public class Item
    {
        public string trName, enName, trDesc, enDesc, icon;
        public int price;
        public ItemEffect effect;
        public ItemType type;
    }

    // ITEM 1-3 asset'leri (Deneme1 vb.) bu içerikle doldurulur — geçici ikonlar Images/Items altında
    public static readonly Dictionary<string, Item> Items = new Dictionary<string, Item>
    {
        ["ITEM 1"] = new Item
        {
            trName = "Kâhin Gözlüğü", enName = "Seer's Spectacles", price = 4, effect = ItemEffect.SeerGlasses, type = ItemType.Buff, icon = "item_glasses",
            trDesc = "Tabletlerdeki bedeller ruhun kristaline göre renklenir: <color=#1F9E3A>yeşil</color> yetiyor, <color=#C0392B>kırmızı</color> yetmiyor.",
            enDesc = "Tablet costs are tinted by the soul's crystals: <color=#1F9E3A>green</color> means affordable, <color=#C0392B>red</color> means it isn't."
        },
        ["ITEM 2"] = new Item
        {
            trName = "Merhamet Muskası", enName = "Amulet of Mercy", price = 3, effect = ItemEffect.MercyAmulet, type = ItemType.Buff, icon = "item_amulet",
            trDesc = "Bir sonraki bütçe aşımında kasandan kristal gitmez. Tek kullanımlık.",
            enDesc = "The next time a life goes over budget, your vault loses nothing. Single use."
        },
        ["ITEM 3"] = new Item
        {
            trName = "Altın Terazi", enName = "Golden Scales", price = 6, effect = ItemEffect.GoldenScales, type = ItemType.Buff, icon = "item_scales",
            trDesc = "Başarılı eşleşmelerde ödülün 1 yerine 2 kristal olur.",
            enDesc = "Good matches pay a bonus of 2 crystals instead of 1."
        },
    };
}
#endif
