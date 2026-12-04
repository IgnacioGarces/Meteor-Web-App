using Meteor_Web_App.Models;

namespace Meteor_Web_App.Services;

public class ArticleService
{
    private readonly List<ArticleModel> _articles = new()
    {
        new ArticleModel
        {
            Id = 1,
            Date = new DateTime(2025, 6, 12),
            Title = "Tribulations of the Realms",
            Description = "Tribulations of the Realms is a PVEVP wave defense tabletop survival RPG with open barter mechanics. Designed for up to four players, it blends elemental combat, and evolving equipment into a high-fantasy setting where the god of chaos wants to destroy the world.",
            FirstImageUrl = "/imgs/Articles/TOTR/poster.png",
            FirstSubtitle = null,
            SecondDescription = null,
            ImageUrl = new []{
            "/imgs/Articles/TOTR/1.png",
            "/imgs/Articles/TOTR/2.png",
            "/imgs/Articles/TOTR/3.png",
            "/imgs/Articles/TOTR/4.png"
            },
            SectionTitles = new[] { "A world on the edge", "Interlocking systems","Built through iteration", },
            Content = new []{
            "Four continents, shattered by the influence of chaos. Four champions, each defending their homeland against the creatures sent by the god of chaos—a force determined to annihilate the world. Amid the ruins of lost civilizations, heroes unearth forgotten artifacts and reclaim the power needed to stand against the final threat.",
            "<p>Each session runs approximately two hours. Players choose a boss and face waves of enemies with elemental affinities, requiring tactical choices about which weapons to upgrade—equipment evolves into magical versions as it improves. Four distinct characters offer radically different playstyles.</p> <p>PvP is optional: players may attack each other or play effect cards to hinder a rival’s progress, turning every match into a fluid balance between alliance and self-interest. Multiple endgame bosses test collective strategy… and individual ambition.</p>",
            "One of the project’s strengths was its development flow. The entire team participated in internal playtests, contributing ideas and debating them in real time. No mechanic was off-limits; systems were overhauled when they didn’t serve the experience. That willingness to iterate quickly, without attachment to initial concepts, is what allowed Totr to achieve its current level of systemic depth."
            },
            StoreUrl = "https://play.google.com/store",
            
        },
        new ArticleModel
        {
            Id = 2,
            Date = new DateTime(2025, 6, 12),
            Title = "Mateaventuras",
            Description = "Mateaventuras is a math exercise book where learning happens through adventure. Published by Letra Impresa and adopted by private schools in Buenos Aires as part of their mathematics curriculum, it transforms foundational math practice into a journey guided by charismatic characters and a richly illustrated world.",
            FirstImageUrl = "/imgs/Articles/MateAventuras/poster.png",
            FirstSubtitle = "Press start",
            SecondDescription = "The series invites students to press “start” and begin the adventure of learning math through play. Readers explore worlds, unlock levels, and solve mathematical challenges as if playing their favorite game. Each book also includes a Digital Education Project designed to introduce computational thinking and basic programming concepts.",
            ImageUrl = new []{
            "/imgs/Articles/MateAventuras/1.png",
            "/imgs/Articles/MateAventuras/2.png",
            "/imgs/Articles/MateAventuras/3.png",
            },
            SectionTitles = new[] { "A world built through illustration", "Our role"},
            Content = new []{
            "<p>What sets Mateaventuras apart is its narrative structure. Rather than a collection of isolated problems, the exercises are woven into a cohesive adventure. Two protagonists—an adventurous boy and a tender young witch—guide students through increasingly complex challenges, creating emotional engagement alongside skill development.</p> <p>The visual world is crafted with care: environments, characters, and progression systems work together to make abstract concepts feel tangible and rewarding.</p>",
            "<p>Meteor Craftwork was responsible for all visual development of Mateaventuras—from character design and conceptual art to final illustrations. Working with publisher Letra Impresa, we interpreted their educational vision into a cohesive aesthetic that appeals to young readers while maintaining clarity and warmth.</p> <p>The book has been adopted by private schools across Buenos Aires with around 200 units per school distributed.</p>",
            },
            StoreUrl = "https://play.google.com/store",
            
        },


    new ArticleModel
{
    Id = 101,
    Slug = "gamedev",
    IsService = true,
    Date = DateTime.Now,
    Title = "Game Development",
    Description = "We build engaging interactive experiences from prototyping to final release...",
    FirstImageUrl = "/imgs/Services/Gamedev/gamedev-banner.jpeg",
    FirstSubtitle = "Our Workflow",
    SecondDescription = "From core gameplay loops to optimization and publishing...",
    ImageUrl = new[] { "/imgs/Services/Gamedev/gamedev-1.png", "/imgs/Services/Gamedev/gamedev-2.png" },
    SectionTitles = new[] { "Gameplay & Systems", "Multi-platform Delivery" },
    Content = new[] { "<p>Descripción detallada de sistemas...</p>", "<p>Detalles de publicación...</p>" },
    StoreUrl = "/#contacto" 
},

new ArticleModel
{
    Id = 102,
    Slug = "audio",
    IsService = true,
    Date = DateTime.Now,
    Title = "Sound Design & Music",
    Description = "Original soundtracks, adaptive game audio, and custom SFX crafted to immerse players in every moment.",
    FirstImageUrl = "/imgs/Services/Audio/audio-banner.jpeg",
    FirstSubtitle = "Audio Portfolio",
    SecondDescription = "Listen to a selection of original compositions and interactive soundscapes created for our projects:",
    
    ImageUrl = Array.Empty<string>(), 
    
    AudioUrl = new[]
    {
        "/audio/MUS_game over.wav",
        "/audio/15.mp3",
        "/audio/3.mp3"
    },
    SectionTitles = new[] 
    { 
        "Infinite Football — Game Over Theme", 
        "Jules From Earth — City Pop & Ambient Soundscape",
        "Jules From Earth — Multi-Layered Arrangement"
    },
    Content = new[]
{
    "<p>Live string recordings layered with subtle sound effects, crafted into a seamless loop for a game over screen.</p>",
    "<p>Spatialized environmental audio blended with warm analog textures and a City Pop-inspired arrangement.</p>",
    "<p>Carefully balanced multi-layered instrumentation, combining driving rhythm and dynamic variety without sacrificing clarity.</p>"
},
    StoreUrl = "/#contacto"
},

new ArticleModel
{
    Id = 103,
    Slug = "3d-modeling",
    IsService = true,
    Date = DateTime.Now,
    Title = "3D Modeling & VFXs",
    Description = "We build engaging interactive experiences from prototyping to final release...",
    FirstImageUrl = "/imgs/Services/3D/3d-banner.jpeg",
    FirstSubtitle = "Our Workflow",
    SecondDescription = "From core gameplay loops to optimization and publishing...",
    ImageUrl = new[] { "/imgs/Services/3D/3d-1.png", "/imgs/Services/3D/3d-2.png", "/imgs/Services/3D/3d-3.png" },
    SectionTitles = new[] { "Gameplay & Systems", "Multi-platform Delivery" },
    Content = new[] { "<p>Descripción detallada de sistemas...</p>", "<p>Detalles de publicación...</p>" },
    StoreUrl = "/#contacto" 
},

new ArticleModel
{
    Id = 104,
    Slug = "illustration",
    IsService = true,
    Date = DateTime.Now,
    Title = "2D Art & Concept",
    Description = "From initial sketches to polished final illustrations, we craft distinctive visual identities, memorable characters, and immersive worlds for games and editorial media.",
    FirstImageUrl = "/imgs/Services/2D/2d-banner.jpeg",
    FirstSubtitle = "Visual Storytelling",
    SecondDescription = "Every great world starts on the canvas. Our 2D art pipeline adapts to the tone and target audience of each project—whether dark high-fantasy card games or colorful educational adventures.",
    ImageUrl = new[] 
    { 
        "/imgs/Services/2D/2d-1.png", 
        "/imgs/Services/2D/2d-2.png", 
        "/imgs/Services/2D/2d-3.png",
        "/imgs/Services/2D/2d-4.png", 
        "/imgs/Services/2D/2d-5.png", 
    },
    SectionTitles = new[] 
    { 
        "Character Design & Concept Art", 
        "Environments, UI & Game Assets", 
        "Editorial & Educational Illustration" 
    },
    Content = new[] 
    { 
        "<p>We explore silhouettes, expressions, and color palettes to bring charismatic protagonists, creatures, and heroes to life with clear personality and strong visual readability.</p>", 
        "<p>Detailed backgrounds, custom textures, and cohesive user interfaces designed to elevate gameplay immersion and guide the player's eye naturally.</p>",
        "<p>Richly illustrated worlds and narrative layouts tailored for books and learning experiences, combining clarity, warmth, and engaging visual progression.</p>"
    },
    StoreUrl = "/#contacto"
}

    };

    public ArticleModel? GetById(int id) => _articles.FirstOrDefault(p => p.Id == id);

    public IEnumerable<ArticleModel> GetAll() => _articles;

    public ArticleModel? GetBySlug(string slug) => 
    _articles.FirstOrDefault(p => string.Equals(p.Slug, slug, StringComparison.OrdinalIgnoreCase));
}