using BepInEx;
using System;
using TMPro;
using UnityEngine;

//pls don't steal my code :(

namespace GorillaTag.MOTD
{
    [BepInPlugin("m", "PickupLinesV2", "1.1.0")]
    public class PickupLines : BaseUnityPlugin
    {
        private TextMeshPro txt;
        private float colorTimer = 0.0f;
        private readonly Color startColor = new Color(0.5f, 0f, 1f);
        private readonly Color endColor = new Color(0.8f, 0.6f, 1f);

        private readonly string[] lines = new string[]
        {
            "Are you a magician? Because whenever I look at you, everyone else disappears.",
            "Do you have a map? I just got lost in your eyes.",
            "Are you a parking ticket? Because you’ve got FINE written all over you.",
            "Do you believe in love at first sight, or should I walk by again?",
            "If you were a vegetable, you’d be a cute-cumber.",
            "Are you French? Because ‘Eiffel’ for you.",
            "Do you have a Band-Aid? I just scraped my knee falling for you.",
            "Are you Wi-Fi? Because I’m feeling a connection.",
            "Can I follow you home? Cause my parents always told me to follow my dreams.",
            "Are you a time traveler? Because I can see you in my future.",
            "Is your name Google? Because you have everything I’ve been searching for.",
            "Are you an interior decorator? Because when you walked in, the room became beautiful.",
            "Do you have a sunburn, or are you always this hot?",
            "If you were a fruit, you’d be a fine-apple.",
            "Are you a campfire? Because you’re hot and I want s’more.",
            "Are you made of copper and tellurium? Because you’re Cu-Te.",
            "Are you a loan? Because you have my interest!",
            "Do you like Star Wars? Because Yoda one for me!",
            "Are you a cat? Because I’m feline a connection between us.",
            "Are you an alien? Because you just abducted my heart.",
            "Do you have a pencil? Because I want to erase your past and write our future.",
            "Are you a keyboard? Because you’re just my type.",
            "Are you a baker? Because you make my heart rise.",
            "Do you like Harry Potter? Because I a-Dumbledore you.",
            "Are you a camera? Because every time I look at you, I smile.",
            "Are you a snowstorm? Because you just made my heart freeze.",
            "Are you a treasure? Because I’ve been searching for you.",
            "Are you a dictionary? Because you add meaning to my life.",
            "Do you have a name, or can I call you mine?",
            "Are you a light bulb? Because you brighten my day.",
            "Are you a magician’s assistant? Because whenever you’re around, magic happens.",
            "Are you an angel? Because heaven is missing one.",
            "Are you a volcano? Because I lava you.",
            "Are you a puzzle? Because you complete me.",
            "Do you like science? Because I’ve got my ion you.",
            "Are you a phone? Because you ring my heart.",
            "Are you a star? Because your beauty lights up the night.",
            "Do you like math? Because you’re adding up to something special.",
            "Are you a cupcake? Because you’re sweet and irresistible.",
            "Are you a book? Because I can’t put you down.",
            "Are you a cloud? Because you make my heart rain.",
            "Are you a magnet? Because I’m attracted to you.",
            "Do you like space? Because your beauty is out of this world.",
            "Are you a rainbow? Because you brighten my world.",
            "Are you a mirror? Because I see myself in you.",
            "Are you a diamond? Because you shine bright.",
            "Are you a song? Because you’re stuck in my head.",
            "Do you have a compass? Because I keep getting lost in you.",
            "Are you chocolate? Because life is sweeter with you.",
            "Are you coffee? Because you keep me awake at night.",
            "Are you an ocean? Because I’m lost at sea with you.",
            "Are you a firework? Because you light up my life.",
            "Are you a rollercoaster? Because you make my heart race.",
            "Are you a rainbow? Because every moment with you is colorful.",
            "Are you sushi? Because you’re on a roll.",
            "Are you a donut? Because I’m sweet on you.",
            "Are you a lamp? Because you light up the room.",
            "Are you a pillow? Because I could rest on you forever.",
            "Are you a candle? Because you make everything brighter.",
            "Are you a glove? Because you fit me perfectly.",
            "Are you a train? Because my heart is on track for you.",
            "Are you a key? Because you unlock my heart.",
            "Are you a blanket? Because I feel warm around you.",
            "Are you a rainbow? Because you color my world.",
            "Are you a cupcake? Because I want to frosting with you.",
            "Are you a spaceship? Because you’re taking me to the stars.",
            "Are you a ticket? Because you’ve got ‘admit one to my heart’ written all over you.",
            "Are you a pirate? Because I treasure you.",
            "Are you a detective? Because you’ve got me under investigation.",
            "Are you a lighthouse? Because you guide me home.",
            "Are you a rocket? Because my heart takes off around you.",
            "Are you a key? Because you unlock happiness in me.",
            "Are you a painting? Because I’m drawn to you.",
            "Are you a rainbow? Because every day with you is colorful.",
            "Are you popcorn? Because you make life better at the movies.",
            "Are you tea? Because you’re my cup of joy.",
            "Are you a cookie? Because I’m crumbling for you.",
            "Are you music? Because you’re harmony in my life.",
            "Are you a bicycle? Because my heart pedals for you.",
            "Are you a star? Because I’m wishing on you.",
            "Are you honey? Because you’re sweetening my life.",
            "Are you a flower? Because you make life bloom.",
            "Are you an ice cream? Because you make everything sweeter.",
            "Are you a puzzle? Because I’m lost without you.",
            "Are you a rainbow? Because you make life bright.",
            "Are you popcorn? Because you pop up in my heart.",
            "Are you lightning? Because you struck me with love.",
            "Are you chocolate? Because you make life sweeter.",
            "Are you a cupcake? Because I can’t resist you.",
            "Are you a treasure chest? Because I’m rich in love with you.",
            "Are you a camera? Because you capture my heart.",
            "Are you coffee? Because you keep me up all night.",
            "Are you a star? Because you light my darkness.",
            "Are you a rocket? Because my heart takes off around you.",
"Are you a star? Because I’m wishing on you every night.",
"Are you a magnet? Because I’m attracted to you.",
"Are you a light bulb? Because you brighten my day.",
"Are you a camera? Because every time I look at you, I smile.",
"Are you a dictionary? Because you add meaning to my life.",
"Are you a flower? Because you make life bloom.",
"Are you a cupcake? Because you’re sweet and irresistible.",
"Are you a rainbow? Because you color my world.",
"Are you a phone? Because you ring my heart.",
"Are you a snowstorm? Because you just made my heart freeze.",
"Are you a volcano? Because I lava you.",
"Are you a puzzle? Because you complete me.",
"Are you a baker? Because you make my heart rise.",
"Are you a magician? Because whenever you’re around, magic happens.",
"Are you an alien? Because you just abducted my heart.",
"Are you a coffee? Because you keep me up all night.",
"Are you chocolate? Because you make life sweeter.",
"Are you popcorn? Because you pop up in my thoughts.",
"Are you a spaceship? Because you’re taking me to the stars.",
"Are you a rainbow? Because every day with you is colorful.",
"Are you a treasure? Because I’ve been searching for you.",
"Are you a cloud? Because you make my heart rain.",
"Are you a starfish? Because you’ve caught me in your net.",
"Are you a firework? Because you light up my life.",
"Are you a lamp? Because you light up the room.",
"Are you a pillow? Because I could rest on you forever.",
"Are you a key? Because you unlock happiness in me.",
"Are you a book? Because I can’t put you down.",
"Are you a bicycle? Because my heart pedals for you.",
"Are you honey? Because you’re sweetening my life.",
"Are you a cookie? Because I’m crumbling for you.",
"Are you a rocket? Because you launch my feelings.",
"Are you a time machine? Because I see my future with you.",
"Are you a lighthouse? Because you guide me home.",
"Are you a cat? Because I’m feline a connection with you.",
"Are you a pen? Because you write my happiness.",
"Are you a song? Because you’re stuck in my head.",
"Are you a diamond? Because you shine bright.",
"Are you a gift? Because I’ve been wishing for you.",
"Are you a rainbow? Because you brighten my days.",
"Are you a tea? Because you’re my cup of joy.",
"Are you a star? Because you make my night complete.",
"Are you a pillow? Because I want to lay next to you.",
"Are you a candle? Because you make everything brighter.",
"Are you a moon? Because you light up the darkness.",
"Are you a sun? Because you warm my heart.",
"Are you an ocean? Because I’m lost at sea with you.",
"Are you a balloon? Because you lift me up.",
"Are you a spark? Because you ignite my heart.",
"Are you a butterfly? Because you make my heart flutter.",
"Are you a fire? Because you spark my desire.",
"Are you a rainbow? Because you make life colorful.",
"Are you a diamond? Because I’m shining when I’m with you.",
"Are you a comet? Because you just passed through my heart.",
"Are you a key? Because you unlock my soul.",
"Are you a treasure chest? Because I’m rich in love with you.",
"Are you a river? Because you flow through my heart.",
"Are you a mountain? Because you make me feel on top of the world.",
"Are you a star? Because I’m lost in your light.",
"Are you a lightning bolt? Because you struck me with love.",
"Are you a cloud? Because I feel dreamy around you.",
"Are you a snowflake? Because you’re one of a kind.",
"Are you a bridge? Because you connect my heart to yours.",
"Are you a garden? Because you make my life grow.",
"Are you a cupcake? Because I want a piece of your sweetness.",
"Are you a kite? Because you lift me off the ground.",
"Are you a rainbow? Because you bring color to my life.",
"Are you a magnet? Because I’m drawn to you.",
"Are you a firefly? Because you light up my night.",
"Are you a star? Because my wishes come true with you.",
"Are you a candle? Because you light up my world.",
"Are you a pearl? Because you’re precious to me.",
"Are you a butterfly? Because you make my heart flutter.",
"Are you a chocolate? Because life is sweeter with you.",
"Are you a rocket? Because my heart blasts off for you.",
"Are you a snowman? Because you make my heart melt.",
"Are you a rainbow? Because you brighten my darkest days.",
"Are you a diamond? Because I see forever in you.",
"Are you a star? Because I get lost in your shine.",
"Are you a treasure? Because I’ve found my heart in you.",
"Are you a flower? Because my heart blooms around you.",
"Are you a pillow? Because I feel safe with you.",
"Are you a candle? Because you make everything better.",
"Are you a rainbow? Because you color my dreams.",
"Are you a snowflake? Because you’re unique and beautiful.",
"Are you a kite? Because you lift my spirit high.",
"Are you a butterfly? Because you’ve transformed my life.",
"Are you a cookie? Because I crumble for you.",
"Are you a star? Because my universe revolves around you.",
"Are you a rainbow? Because you bring hope to my heart.",
"Are you a magnet? Because I can’t resist you.",
"Are you a chocolate? Because I melt for you.",
"Are you a spark? Because you ignite my soul.",
"Are you a firework? Because you dazzle me.",
"Are you a moon? Because you light up my darkest nights.",
"Are you a sun? Because you warm my soul.",
"Are you a diamond? Because your shine is eternal.",
"Are you a treasure? Because I value you forever.",
"Are you a rocket? Because you take me to the stars.",
"Are you a snowflake? Because I’m falling for you.",
"Are you a garden? Because I grow happier around you.",
"Are you a cloud? Because I feel dreamy around you.",
"Are you a candle? Because you light up my heart.",
"Are you a butterfly? Because you bring beauty into my life.",
"Are you a rainbow? Because you make life vibrant.",
"Are you a star? Because I see my dreams in you.",
"Are you a treasure? Because I’ve been searching for you.",
"Are you a pillow? Because I rest easy thinking of you.",
"Are you a chocolate? Because you’re sweet and addictive.",
"Are you a magnet? Because I’m stuck on you.",
"Are you a rocket? Because my heart is blasting off for you.",
"Are you a flower? Because you make everything bloom.",
"Are you a snowflake? Because you’re perfectly unique.",
"Are you a candle? Because you shine bright in my life.",
"Are you a kite? Because you lift me higher.",
"Are you a butterfly? Because you make my heart take flight.",
"Are you a rainbow? Because you brighten my world.",
"Are you a star? Because I can’t stop staring at you.",
"Are you a treasure? Because you’re priceless to me.",
"Are you a pillow? Because I want to rest my head on you.",
"Are you a chocolate? Because you melt my heart.",
"Are you a spark? Because you light up my soul.",
"Are you a rocket? Because you send my heart soaring.",
"Are you a firework? Because you light up my night.",
"Are you a flower? Because my heart blossoms for you.",
"Are you a diamond? Because I see eternity in your eyes.",
"Are you a rainbow? Because you color my life with joy.",
"Are you a magnet? Because I can’t resist your pull.",
"Are you a candle? Because you warm my heart.",
"Are you a pillow? Because I feel at peace with you.",
"Are you a star? Because you make my night shine.",
"Are you a treasure? Because I’ve been looking for someone like you.",
"Are you a snowflake? Because you’ve captured my heart.",
"Are you a butterfly? Because you make everything beautiful.",
"Are you a chocolate? Because you’re the sweetest part of my life.",
"Are you a rocket? Because my heart launches for you.",
"Are you a garden? Because my feelings grow around you.",
"Are you a kite? Because you lift me up when I’m down.",
"Are you a cloud? Because you make my heart float.",
"Are you a flame? Because you set my heart on fire.",
"Are you a sun? Because you brighten my day.",
"Are you a moon? Because you complete my night.",
"Are you a pearl? Because you’re rare and beautiful.",
"Are you a star? Because I see myself in your shine.",
"Are you a treasure? Because my heart belongs to you.",
"Are you a rainbow? Because you bring color to my soul.",
"Are you a rocket? Because you take me to new heights.",
"Are you a snowflake? Because I’m falling for you.",
"Are you a firework? Because you dazzle me.",
"Are you a butterfly? Because you’ve transformed my world.",
"Are you a chocolate? Because you sweeten my life.",
"Are you a candle? Because you light up my path.",
"Are you a pillow? Because I dream of you.",
"Are you a star? Because I can’t stop wishing for you.",
"Are you a magnet? Because I’m drawn to you endlessly.",
"Are you a flower? Because you make life bloom.",
"Are you a treasure? Because you’re worth more than gold.",
"Are you a rainbow? Because you brighten my days.",
"Are you a rocket? Because you send my heart into orbit.",
"Are you a cloud? Because I feel lighter when you’re around.",
"Are you a flame? Because you warm my soul.",
"Are you a kite? Because you make my heart soar.",
"Are you a diamond? Because your sparkle mesmerizes me.",
"Are you a chocolate? Because you make my life sweeter.",
"Are you a star? Because you’re the center of my universe.",
"Are you a pillow? Because I want to rest next to you.",
"Are you a butterfly? Because you make my world beautiful.",
"Are you a candle? Because you illuminate my heart.",
"Are you a treasure? Because I’ve found my happiness in you.",
"Are you a rocket? Because you launch me to the stars.",
"Are you a flower? Because you make my days brighter.",
"Are you a magnet? Because I can’t resist your charm.",
"Are you a rocket? Because my heart takes off around you.",
"Are you a star? Because I’m wishing on you every night.",
"Are you a magnet? Because I’m attracted to you.",
"Are you a light bulb? Because you brighten my day.",
"Are you a camera? Because every time I look at you, I smile.",
"Are you a dictionary? Because you add meaning to my life.",
"Are you a flower? Because you make life bloom.",
"Are you a cupcake? Because you’re sweet and irresistible.",
"Are you a rainbow? Because you color my world.",
"Are you a phone? Because you ring my heart.",
"Are you a snowstorm? Because you just made my heart freeze.",
"Are you a volcano? Because I lava you.",
"Are you a puzzle? Because you complete me.",
"Are you a baker? Because you make my heart rise.",
"Are you a magician? Because whenever you’re around, magic happens.",
"Are you an alien? Because you just abducted my heart.",
"Are you a coffee? Because you keep me up all night.",
"Are you chocolate? Because you make life sweeter.",
"Are you popcorn? Because you pop up in my thoughts.",
"Are you a spaceship? Because you’re taking me to the stars.",
"Are you a rainbow? Because every day with you is colorful.",
"Are you a treasure? Because I’ve been searching for you.",
"Are you a cloud? Because you make my heart rain.",
"Are you a starfish? Because you’ve caught me in your net.",
"Are you a firework? Because you light up my life.",
"Are you a lamp? Because you light up the room.",
"Are you a pillow? Because I could rest on you forever.",
"Are you a key? Because you unlock happiness in me.",
"Are you a book? Because I can’t put you down.",
"Are you a bicycle? Because my heart pedals for you.",
"Are you honey? Because you’re sweetening my life.",
"Are you a cookie? Because I’m crumbling for you.",
"Are you a rocket? Because you launch my feelings.",
"Are you a time machine? Because I see my future with you.",
"Are you a lighthouse? Because you guide me home.",
"Are you a cat? Because I’m feline a connection with you.",
"Are you a pen? Because you write my happiness.",
"Are you a song? Because you’re stuck in my head.",
"Are you a diamond? Because you shine bright.",
"Are you a gift? Because I’ve been wishing for you.",

        };

        private void Update()
        {
            if (txt == null)
                FindMotdText();

            if (txt != null)
            {
                AnimateColor();
                UpdateMessage();
            }
        }

        private void FindMotdText()
        {
            GameObject go = GameObject.Find("COCBodyText_TitleData");
            if (go != null)
            {
                txt = go.GetComponent<TextMeshPro>();
                if (txt != null)
                {
                    txt.alignment = TextAlignmentOptions.Center;
                    txt.enableWordWrapping = true;
                    txt.enableVertexGradient = true;
                    txt.margin = new Vector4(0, 0, 0, 100f);
                }
            }

            var component = GameObject.Find("Environment Objects/LocalObjects_Prefab/TreeRoom/COCBodyText_TitleData")?.GetComponent<Behaviour>();
            if (component != null)
            {
                component.enabled = false;
            }
        }

        private void UpdateMessage()
        {
            if (txt == null) return;

            int index = DateTime.UtcNow.DayOfYear % lines.Length;
            txt.text = lines[index].ToUpper() + "\nMade by imcrab";
        }

        private void AnimateColor()
        {
            if (txt == null) return;

            colorTimer += Time.deltaTime * 0.5f;
            Color color = Color.Lerp(startColor, endColor, (Mathf.Sin(colorTimer) + 1f) / 2f);
            txt.colorGradient = new VertexGradient(color, color, color, color);
        }
    }
}

//origanal by ThatOneGuy
