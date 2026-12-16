using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;
using System;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.ComponentModel.Design;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework.Audio;
using System.Linq;
using System.Transactions;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Security.Principal;
using System.Net.Mime;

namespace JJK_Undertale_Final
{
    public class Game1 : Game
    {
        Random randomSkill = new Random(), randomWeapon = new Random(), random = new Random(), rarity = new Random();
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Matrix _transformMatrix;
        float shakeTimer = 0f;
        float shakeDuration = 0f;
        float shakeIntensity = 0f;
        Vector2 shakeOffset = Vector2.Zero;
        Random shakeRandom = new Random();
        float scrollPosition = 0f;
        float scrollSpeed = 200f;
        Texture2D titleImg, dodgeBoxT, dodgeBoxInside, soulSpirteT, charHBarT, enemyHBarT, charCEBarT, emptyBox, punchSelection, weaponSelection, skillSelection, barTexture;
        SpriteFont titleFont, stagesFont;
        Song titleSong, menuSong;
        SoundEffect punchSound, weaponSound, hitSound;
        SoundEffectInstance hitInstance;
        bool punchSelectingB = true, weaponSelectingB, skillSelectingB, skillSelecting, stageSelecting = true, weaponSelecting, showSkillMenu, showWeaponMenu, showStagesMenu;
        bool stage1Selecting, stage2Selecting, stage3Selecting, stage4Selecting, stage5Selecting, stage6Selecting, stage7Selecting, stage8Selecting, stage9Selecting, stage10Selecting;
        int skipStageIndex = 0;
        bool skipBattleActive = false;
        bool stage2Unlock, stage3Unlock, stage4Unlock, stage5Unlock, stage6Unlock, stage7Unlock, stage8Unlock, stage9Unlock, stage10Unlock;
        Rectangle window, dodgeBoxR, soulSpriteR, charHR, charHBarR, charCEBarR, enemyHBarR, healthBox, battleMenu, skillBox, weaponBox;
        Rectangle stagesMenuR, skillsMenuR, weaponsMenuR;
        float titleO, titleTime, invincibilityTime;
        Vector2 openingText, controlsText, skipOption, startOption, skillSelectText, weaponSelectText;
        GamePadState gamePadCurrent, gamePadOld;
        KeyboardState keyboardCurrent, keyboardOld;
        charAttack playerAttack;
        ParticleEngine particleEngine;
        ParticleEngine mahitoParticleEngine;
        List<Texture2D> particles;
        enum Screen
        {
            Title, Opening, Menu, Battle, Select, BattleRewards, Win, Lose, Quit, Skip
        }
        Screen screen = Screen.Title;
        Screen previousScreen = Screen.Title;
        enum Battle
        {
            b1, b2, b3, b4, b5, b6, b7, b8, b9, b10
        }
        Battle battle = Battle.b1;
        List<string> skillList = new List<string>();
        List<string> equippedSkills = new List<string>();
        int skillMenuIndex = 0;
        List<string> weaponList = new List<string>();
        int weaponMenuIndex = 0;
        string selectedWeapon = "";
        List<Texture2D> skillIcons = new List<Texture2D>();
        List<Texture2D> weaponIcons = new List<Texture2D>();
        List<Texture2D> enemyTextures = new List<Texture2D>();
        List<Song> battleSongs = new List<Song>();
        List<SoundEffect> skillSounds = new List<SoundEffect>();
        List<Texture2D> backgrounds = new List<Texture2D>();
        List<Texture2D> punchAnimation = new List<Texture2D>();
        List<Texture2D> weaponAnimation = new List<Texture2D>();
        List<Texture2D> BFanimation = new List<Texture2D>();
        List<Texture2D> menuOptions = new List<Texture2D>();
        List<Texture2D> enemyAttacks = new List<Texture2D>();
        List<b1Projectile> b1Projectiles = new List<b1Projectile>();
        List<b2Projectile> b2Projectiles = new List<b2Projectile>();
        List<b3Projectile> b3Projectiles = new List<b3Projectile>();
        List<b4Projectile> b4Projectiles = new List<b4Projectile>();
        List<b5Projectile> b5Projectiles = new List<b5Projectile>();
        List<b6Projectile> b6Projectiles = new List<b6Projectile>();
        List<b7Projectile> b7Projectiles = new List<b7Projectile>();
        List<Texture2D> supernovaFrames = new List<Texture2D>();
        List<Texture2D> mahitoSliceFrames = new List<Texture2D>();
        List<Texture2D> uzumakiFrames = new List<Texture2D>();
        Texture2D chosoHands, chosoCharge, chosoBeam;
        Texture2D kurourushiRoach, kurourushiSlash, kurourushiEgg;
        Texture2D mahitoRockyGround, mahitoWarningCircle, mahitoRockParticle;
        Texture2D jogoEmberInsect, jogoLava, jogoMoltenBarrage, jogoDomainFireball, jogoDomainGround, jogoDomainActivation;
        Song jogoDomainSpeak;
        Texture2D b8Curse1, b8Curse2, b8GravityCurse, b8CentipedeHead, b8CentipedeBody, b8UzumakiBeam, b8UzumakiResidual, b8BlackHole;

        int battleSkillIndex = 0;
        bool choosingBattleSkill = false;
        int charCE = 100;
        int charCEMax = 100;
        int CERegen = 10;
        int speedBoostTurns = 0;
        int defenceBoostTurns = 0;
        int miracleTurns = 0;
        int skillEffectDuration = 3;

        float piercingBloodTimer = 0f;
        float piercingBloodInterval = 1.1f;
        float supernovaTimer = 0f;
        float supernovaInterval = 0.28f;

        float swarmTimer = 0f;
        float swarmInterval = 1.5f;
        float slashTimer = 0f;
        float slashInterval = 5f;
        float swarmAngle = 0f;

        float b6AttackTimer = 0f;
        float b6AttackInterval = 2.75f;
        bool b6Slowed = false;

        enum B7Attack
        {
            emberInsect, moltenBarrage, ironMountainCollapse
        }
        B7Attack b7Attack = B7Attack.emberInsect;
        bool b7DomainActive = false;
        bool b7DomainTransition = false;
        float b7TransitionTimer = 0f;
        float b7AttackTimer = 0f;
        float b7AttackElapsed = 0f;
        float b7InsectInterval = 2f;
        float b7MoltenInterval = 0.45f;
        float b7DomainInterval = 0.5f;
        int b7MaxInsects = 5;
        Rectangle b7SafeBox;
        float b7BurnDuration = 0f;
        float b7BurnTickTimer = 0f;
        float b7BurnTickInterval = 1f;
        float b7LavaDamageTimer = 0f;
        float b7LavaDamageInterval = 1.25f;

        enum B8Attack
        {
            gravity, curses, uzumaki
        }
        B8Attack b8Attack = B8Attack.gravity;
        List<b8Projectile> b8Projectiles = new List<b8Projectile>();
        bool b8Started = false;
        float b8Elapsed = 0f;
        float b8PillarTimer = 0.8f;
        float b8CurseTimer = 0.7f;
        float b8SpecialTimer = 4f;
        float b8ResidualTimer = 0f;
        float b8GravitySpeed = 0f;
        Vector2 b8SoulPosition = Vector2.Zero;
        Vector2 b8Gravity = Vector2.UnitY;
        readonly Vector2[] b8GravityDirections = {Vector2.UnitY, -Vector2.UnitY, -Vector2.UnitX, Vector2.UnitX};

        float b3AttackTimer = 0f;
        float b3AttackInterval = 2.5f;
        bool b3WingKingNext = true;
        float b3PoisonDamageTimer = 0f;

        float b2AttackTime = 8f;
        float b2AttackInterval = 2.5f;
        float b2AttackAngle = 0f;

        float projectileSpeed = 300f;
        float projectileTime = 0f;
        float projectileInterval = 0.8f;
        float particleTime = 0f;

        float soulSpeed = 300f;
        float dodgeTime = 15f;
        int charHealth = 50, charHealthMax = 50;
        bool dodgePhase = true;
        int enemyHealth = 100, enemyHealthMax = 100;
        Rectangle enemyHR;
        Rectangle punchOptionR = new Rectangle(50, 550, 400, 120);
        Rectangle skillOptionR = new Rectangle(500, 550, 400, 120);
        Rectangle weaponOptionR = new Rectangle(950, 550, 400, 120);

        int obtainedSkill, obtainedWeapon, skillRarity, weaponRarity;
        bool rewardsGenerated = false, rewardsAccepted = false;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;

            _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            _graphics.HardwareModeSwitch = false;
            _graphics.IsFullScreen = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            particles = new List<Texture2D>();

            window = new Rectangle(0, 0, 1500, 900);

            openingText = new Vector2(50, 950);
            controlsText = new Vector2(50, 200);
            skipOption = new Vector2(840, 800);
            startOption = new Vector2(400, 800);

            dodgeBoxR = new Rectangle(400, 400, 700, 300);
            charHR = new Rectangle(370, 775, 450, 150);
            charHBarR = new Rectangle(400, 805, 400, 90);
            charCEBarR = new Rectangle(1050, 805, 400, 40);
            healthBox = new Rectangle(-40, 750, 1675, 250);
            battleMenu = new Rectangle(-60, 400, 1625, 650);
            enemyHR = new Rectangle(525, -15, 450, 150);
            enemyHBarR = new Rectangle(537, 48, 425, 30);

            skillBox = new Rectangle(100, 200, 500, 500);
            weaponBox = new Rectangle(800, 200, 500, 500);
            skillSelectText = new Vector2(140, 750);
            weaponSelectText = new Vector2(900, 750);

            stagesMenuR = new Rectangle(60, 20, 500, 230);
            skillsMenuR = new Rectangle(60, 340, 500, 230);
            weaponsMenuR = new Rectangle(60, 640, 500, 230);

            soulSpriteR = new Rectangle(dodgeBoxR.Center.X - 15, dodgeBoxR.Center.Y - 15, 50, 50);
            base.Initialize();

            particleEngine = new ParticleEngine(particles, Vector2.Zero, false, true);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _transformMatrix = Matrix.CreateScale(GraphicsDevice.Viewport.Width / (float)window.Width, GraphicsDevice.Viewport.Height / (float)window.Height, 1f);
            particles.Add(Content.Load<Texture2D>("tile"));

            titleImg = Content.Load<Texture2D>("titleScreen");
            titleSong = Content.Load<Song>("Sounds/titleTheme");
            menuSong = Content.Load<Song>("Sounds/menuMusic");
            titleFont = Content.Load<SpriteFont>("titleFont");
            stagesFont = Content.Load<SpriteFont>("stagesFont");
            dodgeBoxT = Content.Load<Texture2D>("dodgeBox");
            dodgeBoxInside = Content.Load<Texture2D>("dodgeBoxInside");
            soulSpirteT = Content.Load<Texture2D>("soulSprite");
            emptyBox = Content.Load<Texture2D>("emptySlot");

            enemyTextures.Add(Content.Load<Texture2D>("Enemies/firstBattleCurse"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/Grasshopper"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/ChosoBrothers"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/Choso"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/kurourushi"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/mahito"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/Jogo"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/kenjaku"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/mahoraga"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/SukunaFirst"));
            enemyTextures.Add(Content.Load<Texture2D>("Enemies/SukunaFinal"));

            for (int i = 1; i <= 10; i++)
                battleSongs.Add(Content.Load<Song>("Sounds/battle" + i + "Music"));

            punchSound = Content.Load<SoundEffect>("Sounds/punchSound");
            weaponSound = Content.Load<SoundEffect>("Sounds/weaponSound");
            hitSound = Content.Load<SoundEffect>("Sounds/hitSound");
            hitInstance = hitSound.CreateInstance();

            charHBarT = Content.Load<Texture2D>("charHealth");
            charCEBarT = Content.Load<Texture2D>("CEbar");
            barTexture = Content.Load<Texture2D>("tile");
            punchSelection = Content.Load<Texture2D>("Options/punchOption");
            weaponSelection = Content.Load<Texture2D>("Options/weaponOption");
            skillSelection = Content.Load<Texture2D>("Options/skillOption");
            enemyHBarT = Content.Load<Texture2D>("enemyHealth");

            backgrounds.Add(Content.Load<Texture2D>("Backgrounds/menuBg"));
            for (int i = 1; i <= 10; i++)
                backgrounds.Add(Content.Load<Texture2D>("Backgrounds/battle" + i + "Bg"));
            backgrounds.Add(Content.Load<Texture2D>("Backgrounds/battle10MoveBg"));
            backgrounds.Add(Content.Load<Texture2D>("Backgrounds/loseBg"));

            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/explodingFleshIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/strawDollIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/miracleIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/iceIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/bloodIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/projectionIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/ratioIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/RCTIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/curseControlIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/bugArmourIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/graniteBlastIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/dismantleIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/cleaveIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/beastAmberIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/blueIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/redIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/fugaIcon"));
            skillIcons.Add(Content.Load<Texture2D>("SkillIcons/purpleIcon"));

            skillSounds.Add(Content.Load<SoundEffect>("Sounds/explodingFleshSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/strawDollSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/miracleSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/iceSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/bloodSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/projectionSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/ratioSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/RCTSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/rainbowDragonSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/bugArmourSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/graniteBlastSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/dismantleSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/cleaveSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/beastAmberSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/blueSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/redSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/fugaSound"));
            skillSounds.Add(Content.Load<SoundEffect>("Sounds/purpleSound"));

            weaponIcons.Add(Content.Load<Texture2D>("Weapons/slaughterDemon"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/harutaSword"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/miwaSword"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/makiSpear"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/nanamiKnife"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/yutaSword"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/mallet"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/dragonBoneSword"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/splitSoul"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/festeringLife"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/playfulCloud"));
            weaponIcons.Add(Content.Load<Texture2D>("Weapons/invertedSpear"));

            menuOptions.Add(Content.Load<Texture2D>("MenuOptions/SkillsMenu"));
            menuOptions.Add(Content.Load<Texture2D>("MenuOptions/StagesMenu"));
            menuOptions.Add(Content.Load<Texture2D>("MenuOptions/WeaponsMenu"));
            for (int i = 1; i < 11; i++)
                menuOptions.Add(Content.Load<Texture2D>("MenuOptions/stage" + i + "Selection"));
            menuOptions.Add(Content.Load<Texture2D>("MenuOptions/lockedStage"));

            enemyAttacks.Add(Content.Load<Texture2D>("EnemyMoves/b1Attack"));
            enemyAttacks.Add(Content.Load<Texture2D>("EnemyMoves/b2Attack"));
            enemyAttacks.Add(Content.Load<Texture2D>("EnemyMoves/b3Attack1"));
            enemyAttacks.Add(Content.Load<Texture2D>("EnemyMoves/b3Attack2"));
            chosoHands = Content.Load<Texture2D>("EnemyMoves/b4Attack1a");
            chosoCharge = Content.Load<Texture2D>("EnemyMoves/b4Attack1b");
            chosoBeam = Content.Load<Texture2D>("EnemyMoves/b4Attack1c");
            supernovaFrames.Add(Content.Load<Texture2D>("EnemyMoves/b4Attack2a"));
            supernovaFrames.Add(Content.Load<Texture2D>("EnemyMoves/b4Attack2b"));
            supernovaFrames.Add(Content.Load<Texture2D>("EnemyMoves/b4Attack2c"));
            supernovaFrames.Add(Content.Load<Texture2D>("EnemyMoves/b4Attack2d"));
            kurourushiRoach = Content.Load<Texture2D>("EnemyMoves/b5AttackProjectile");
            kurourushiSlash = Content.Load<Texture2D>("EnemyMoves/b5Attack1a");
            kurourushiEgg = Content.Load<Texture2D>("EnemyMoves/b5Attack1b");
            mahitoRockParticle = Content.Load<Texture2D>("EnemyMoves/b6Attack2a");
            mahitoRockyGround = Content.Load<Texture2D>("EnemyMoves/b6Attack2b");
            mahitoWarningCircle = Content.Load<Texture2D>("EnemyMoves/b6Attack2c");
            mahitoParticleEngine = new ParticleEngine(new List<Texture2D> { mahitoRockParticle }, Vector2.Zero, false, false);
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1a"));
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1b"));
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1c"));
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1d"));
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1e"));
            mahitoSliceFrames.Add(Content.Load<Texture2D>("EnemyMoves/b6Attack1f"));
            jogoEmberInsect = Content.Load<Texture2D>("EnemyMoves/b7Attack2a");
            jogoMoltenBarrage = Content.Load<Texture2D>("EnemyMoves/b7Attack1");
            jogoLava = Content.Load<Texture2D>("EnemyMoves/b7Attack2b");
            jogoDomainGround = Content.Load<Texture2D>("EnemyMoves/b7DomainGround");
            jogoDomainFireball = Content.Load<Texture2D>("EnemyMoves/b7DomainAttack");
            jogoDomainActivation = Content.Load<Texture2D>("EnemyMoves/b7DomainActivation");
            jogoDomainSpeak = Content.Load<Song>("Sounds/jogoDomainVoice");
            b8Curse1 = Content.Load<Texture2D>("EnemyMoves/b8Attack1a");
            b8Curse2 = Content.Load<Texture2D>("EnemyMoves/b8Attack2a");
            b8GravityCurse = Content.Load<Texture2D>("EnemyMoves/b8Attack2b");
            b8CentipedeHead = Content.Load<Texture2D>("EnemyMoves/b8Attack1b");
            b8CentipedeBody = Content.Load<Texture2D>("EnemyMoves/b8Attack1c");
            b8UzumakiBeam = Content.Load<Texture2D>("EnemyMoves/b8AttackBeam");
            b8UzumakiResidual = Content.Load<Texture2D>("EnemyMoves/b8BeamResidual");
            b8BlackHole = Content.Load<Texture2D>("EnemyMoves/b8BlackHole");
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3a"));
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3b"));
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3c"));
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3d"));
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3e"));
            uzumakiFrames.Add(Content.Load<Texture2D>("EnemyMoves/b8Attack3f"));

            for (int i = 1; i < 6; i++)
                punchAnimation.Add(Content.Load<Texture2D>("charAttacks/punch" + i));
            for (int i = 1; i < 6; i++)
                BFanimation.Add(Content.Load<Texture2D>("charAttacks/BF" + i));
            for (int i = 1; i < 6; i++)
                weaponAnimation.Add(Content.Load<Texture2D>("charAttacks/weapon" + i));

            playerAttack = new charAttack();
            playerAttack.AddAttack("punch", punchAnimation, 20);
            playerAttack.AddAttack("blackFlash", BFanimation, 500);

            playerAttack.AddAttack("slaughterDemon", weaponAnimation, 25);
            playerAttack.AddAttack("handSword", weaponAnimation, 30);
            playerAttack.AddAttack("basicKatana", weaponAnimation, 35);
            playerAttack.AddAttack("cursedSpear", weaponAnimation, 40);
            playerAttack.AddAttack("ratioKnife", weaponAnimation, 65);
            playerAttack.AddAttack("cursedSword", weaponAnimation, 70);
            playerAttack.AddAttack("mallet", weaponAnimation, 60);
            playerAttack.AddAttack("dragonBone", weaponAnimation, 95);
            playerAttack.AddAttack("splitSoul", weaponAnimation, 100);
            playerAttack.AddAttack("festeringLife", weaponAnimation, 105);
            playerAttack.AddAttack("playfulCloud", weaponAnimation, 125);
            playerAttack.AddAttack("invertedSpear", weaponAnimation, 140);
            RegisterSkills();
            MediaPlayer.Volume = 1f;
            MediaPlayer.IsRepeating = true;
            // TODO: use this.Content to load your game content here
        }
        protected override void Update(GameTime gameTime)
        {
            UpdateScreenShake(gameTime);
            if (battle == Battle.b10 && (screen == Screen.Battle || screen == Screen.Select))
                Scrollb10Bg(gameTime);

            gamePadOld = gamePadCurrent;
            gamePadCurrent = GamePad.GetState(PlayerIndex.One);

            keyboardOld = keyboardCurrent;
            keyboardCurrent = Keyboard.GetState();

            if (screen != Screen.Quit && screen != Screen.Skip && PausePressed())
            {
                previousScreen = screen;
                screen = Screen.Quit;
                return;
            }
            if (screen == Screen.Quit)
            {
                if (SelectPressed())
                    Exit();
                else if (BackPressed() || PausePressed())
                    screen = previousScreen;
                return;
            }
            if (screen != Screen.Skip && SkipPressed())
            {
                previousScreen = screen;
                skipStageIndex = 0;
                screen = Screen.Skip;
                return;
            }
            if (screen == Screen.Skip)
            {
                if (BackPressed() || SkipPressed())
                {
                    screen = previousScreen;
                    return;
                }
                MoveSkipSelection();
                if (SelectPressed())
                    StartSkipBattle(skipStageIndex);
                return;
            }
            if (screen == Screen.Title)
            {
                titleTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

                titleO = 0f;
                if (titleTime <= 0.5f)
                    titleO = titleTime / 0.5f;
                else if (titleTime <= 1.5f)
                    titleO = 1;
                else if (titleTime <= 2f)
                    titleO = 1f - ((titleTime - 1.5f) / 0.5f);
                else
                {
                    titleO = 0;
                    titleTime = 0;
                }

                if (MediaPlayer.State != MediaState.Playing)
                {
                    MediaPlayer.Play(titleSong);
                }
                if (StartPressed())
                {
                    screen = Screen.Opening;
                    titleTime = 0f;
                }
            }
            else if (screen == Screen.Opening)
            {
                float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

                titleTime += deltaTime;
                if (titleTime <= 22f)
                    openingText.Y -= 120f * deltaTime;
                if (SelectPressed())
                    titleTime = 22.1f;

                if (titleTime > 22f && StartPressed())
                {
                    screen = Screen.Battle;
                    battle = Battle.b1;

                    dodgePhase = true;
                    dodgeTime = 15f;
                    projectileTime = 0f;
                    invincibilityTime = 0f;

                    b1Projectiles.Clear();
                    charHealth = charHealthMax;
                    enemyHealth = enemyHealthMax;
                    CERegen = 10;
                    playerAttack.Reset();
                    ResetBattleEffects();
                    MediaPlayer.Stop();
                }
            }
            else if (screen == Screen.Battle)
            {
                float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
                float currentSpeed = speedBoostTurns > 0 ? soulSpeed * 1.5f : soulSpeed;

                float battleTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
                particleEngine.Update();
                mahitoParticleEngine.Update();
                titleTime += (float)gameTime.ElapsedGameTime.TotalSeconds;

                titleO = 0f;
                if (titleTime <= 0.5f)
                    titleO = titleTime / 0.5f;
                else if (titleTime <= 1.5f)
                    titleO = 1;
                else if (titleTime <= 2f)
                    titleO = 1f - ((titleTime - 1.5f) / 0.5f);
                else
                {
                    titleO = 0;
                    titleTime = 0;
                }

                if (battle == Battle.b1 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[0]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * battleTime);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * battleTime);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 50);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 50);

                    projectileTime += battleTime;
                    if (projectileTime >= projectileInterval)
                    {
                        Spawnb1Projectiles();
                        projectileTime = 0f;
                    }

                    for (int i = b1Projectiles.Count - 1; i >= 0; i--)
                    {
                        b1Projectile projectile = b1Projectiles[i];
                        projectile.Position += projectile.Direction * projectileSpeed * battleTime;
                        Rectangle projectileR = new Rectangle((int)projectile.Position.X - 12, (int)projectile.Position.Y - 12, 24, 24);
                        if (projectileR.Intersects(soulSpriteR) && invincibilityTime <= 0f)
                        {
                            hitSound.Play();
                            TakeDamage(5);
                            b1Projectiles.RemoveAt(i);
                            particleEngine.Enabled = true;
                            particleEngine.EmitterLocation = new Vector2(soulSpriteR.Center.X, soulSpriteR.Center.Y);
                            particleTime = 0;
                            continue;
                        }
                        if (particleEngine.Enabled)
                        {
                            particleTime += (float)gameTime.ElapsedGameTime.TotalSeconds;
                            if (particleTime >= 0.1f)
                                particleEngine.Enabled = false;
                        }
                        if (projectile.Position.X < dodgeBoxR.Left - 60 || projectile.Position.X > dodgeBoxR.Right + 60 || projectile.Position.Y < dodgeBoxR.Top - 60 || projectile.Position.Y > dodgeBoxR.Bottom + 60)
                            b1Projectiles.RemoveAt(i);
                    }

                    if (invincibilityTime > 0f)
                        invincibilityTime -= battleTime;
                    dodgeTime -= battleTime;

                    if (charHealth <= 0)
                        screen = Screen.Lose;
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        b1Projectiles.Clear();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b2 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[1]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * battleTime);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * battleTime);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    b2AttackTime += battleTime;
                    if (b2AttackTime >= b2AttackInterval)
                    {
                        SpawnB2Projectiles();
                        b2AttackTime = 0f;
                    }

                    for (int i = b2Projectiles.Count - 1; i >= 0; i--)
                    {
                        b2Projectile projectile = b2Projectiles[i];
                        projectile.Update(gameTime);

                        Rectangle b2SoulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y - 2, 12, 18);

                        if (projectile.Hitbox.Intersects(b2SoulHitbox) && invincibilityTime <= 0f)
                        {
                            hitSound.Play();
                            TakeDamage(10);
                            b2Projectiles.RemoveAt(i);
                            continue;
                        }

                        if (projectile.Position.X < dodgeBoxR.Left - 300 || projectile.Position.X > dodgeBoxR.Right + 300 || projectile.Position.Y < dodgeBoxR.Top - 300 || projectile.Position.Y > dodgeBoxR.Bottom + 300)
                            b2Projectiles.RemoveAt(i);
                    }

                    if (invincibilityTime > 0f)
                        invincibilityTime -= battleTime;

                    dodgeTime -= battleTime;
                    if (charHealth <= 0)
                        screen = Screen.Lose;
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        b2Projectiles.Clear();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b3 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[2]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);
                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);
                    b3AttackTimer += dt;

                    if (b3AttackTimer >= b3AttackInterval)
                    {
                        if (b3WingKingNext)
                            SpawnB3Projectiles1();
                        else
                            SpawnB3Projectiles2();

                        b3WingKingNext = !b3WingKingNext;
                        b3AttackTimer = 0f;
                    }

                    if (invincibilityTime > 0f)
                        invincibilityTime -= dt;

                    b3PoisonDamageTimer -= dt;

                    Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y - 2, 12, 18);

                    for (int i = b3Projectiles.Count - 1; i >= 0; i--)
                    {
                        b3Projectile projectile = b3Projectiles[i];
                        projectile.Update(gameTime);

                        if (projectile.IsFinished)
                        {
                            b3Projectiles.RemoveAt(i);
                            continue;
                        }

                        if (projectile.Hitbox.Intersects(soulHitbox))
                        {
                            hitInstance.Play();
                            if (projectile.IsPoisonZone)
                            {
                                if (b3PoisonDamageTimer <= 0f && invincibilityTime <= 0f)
                                {
                                    TakeDamage(5);
                                    b3PoisonDamageTimer = 0.75f;
                                }
                            }
                            else if (invincibilityTime <= 0f)
                            {
                                TakeDamage(15);
                                if (projectile._type == b3Projectile.ProjectileType.WingKing)
                                {
                                    b3Projectiles.RemoveAt(i);
                                    continue;
                                }
                            }
                        }
                        if (projectile._position.X < dodgeBoxR.Left - 350 || projectile._position.X > dodgeBoxR.Right + 350 || projectile._position.Y < dodgeBoxR.Top - 350 || projectile._position.Y > dodgeBoxR.Bottom + 350)
                            b3Projectiles.RemoveAt(i);
                    }

                    dodgeTime -= dt;

                    if (charHealth <= 0)
                    {
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        b3Projectiles.Clear();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b4 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[3]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    piercingBloodTimer += dt;
                    if (piercingBloodTimer >= piercingBloodInterval)
                    {
                        SpawnB4Projectiles1();
                        piercingBloodTimer -= piercingBloodInterval;
                    }

                    supernovaTimer += dt;
                    if (supernovaTimer >= supernovaInterval)
                    {
                        SpawnB4Projectiles2();
                        supernovaTimer -= supernovaInterval;
                    }

                    if (invincibilityTime > 0f)
                        invincibilityTime -= dt;

                    Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y + 1, 12, 18);
                    for (int i = b4Projectiles.Count - 1; i >= 0; i--)
                    {
                        b4Projectile projectile = b4Projectiles[i];
                        projectile.Update(gameTime);

                        if (projectile._isFinished)
                        {
                            b4Projectiles.RemoveAt(i);
                            continue;
                        }
                        if (projectile.Collides(soulHitbox) && invincibilityTime <= 0f)
                        {
                            hitSound.Play();
                            TakeDamage(projectile.Damage);
                        }
                    }

                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        b4Projectiles.Clear();
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        b4Projectiles.Clear();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b5 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[4]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    swarmTimer += dt;
                    if (swarmTimer >= swarmInterval)
                    {
                        SpawnB5Projectiles1();
                        swarmTimer -= swarmInterval;
                    }

                    slashTimer += dt;
                    if (slashTimer >= slashInterval)
                    {
                        SpawnB5Projectiles2();
                        slashTimer -= slashInterval;
                    }
                    if (invincibilityTime > 0f)
                        invincibilityTime -= dt;
                    Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y + 1, 12, 18);

                    for (int i = b5Projectiles.Count - 1; i >= 0; i--)
                    {
                        b5Projectile projectile = b5Projectiles[i];
                        projectile.Update(gameTime);

                        if (projectile._isFinished)
                        {
                            b5Projectiles.RemoveAt(i);
                            continue;
                        }
                        if (projectile.Collides(soulHitbox) && invincibilityTime <= 0f)
                        {
                            hitSound.Play();
                            TakeDamage(projectile.Damage);
                        }
                    }
                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        ResetB5Attacks();
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        ResetB5Attacks();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b6 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[5]);
                    }
                    Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y + 1, 12, 18);
                    b6Slowed = false;

                    foreach (b6Projectile projectile in b6Projectiles)
                    {
                        if (projectile.SlowsPlayer(soulHitbox))
                        {
                            b6Slowed = true;
                            break;
                        }
                    }
                    float mahitoMovementSpeed = currentSpeed;
                    if (b6Slowed)
                        mahitoMovementSpeed *= 0.5f;
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * mahitoMovementSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * mahitoMovementSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    bool enraged = enemyHealth <= enemyHealthMax * 0.5f;
                    b6AttackInterval = enraged ? 1.8f : 2f;
                    b6AttackTimer += dt;
                    if (b6AttackTimer >= b6AttackInterval)
                    {
                        int attack = random.Next(100);
                        if (attack < 45)
                            SpawnB6Projectiles2();
                        else if (attack < 90)
                            SpawnB6Projectiles1();
                        else
                        {
                            SpawnB6Projectiles2();
                            SpawnB6Projectiles1();
                        }
                        b6AttackTimer -= b6AttackInterval;
                    }
                    if (invincibilityTime > 0f)
                        invincibilityTime -= dt;
                    for (int i = b6Projectiles.Count - 1; i >= 0; i--)
                    {
                        b6Projectile projectile = b6Projectiles[i];
                        projectile.Update(gameTime);

                        if (projectile._isFinished)
                        {
                            b6Projectiles.RemoveAt(i);
                            continue;
                        }
                        if (projectile._impactFrame)
                        {
                            if (projectile._type == b6Projectile.AttackType.Slam)
                            {
                                mahitoParticleEngine.Enabled = true;
                                mahitoParticleEngine.GravityEnabled = false;
                                mahitoParticleEngine.EmitterLocation = projectile._position;

                                particleTime = 0f;
                                StartScreenShake(0.35f, 22f);
                            }
                        }
                        if (projectile.Collides(soulHitbox) && invincibilityTime <= 0f)
                        {
                            hitSound.Play();
                            TakeDamage(projectile.Damage);
                        }
                    }
                    if (mahitoParticleEngine.Enabled)
                    {
                        particleTime += dt;

                        if (particleTime >= 0.25f)
                        {
                            mahitoParticleEngine.Enabled = false;
                            mahitoParticleEngine.GravityEnabled = true;
                        }
                    }
                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        ResetB6Attacks();
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        ResetB6Attacks();
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b7 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing && !b7DomainTransition)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[6]);
                    }
                    if (invincibilityTime > 0f)
                        invincibilityTime -= dt;

                    UpdateB7Burn(dt);
                    if (enemyHealth <= 350 && !b7DomainActive)
                    {
                        b7DomainActive = true;
                        b7DomainTransition = true;
                        b7TransitionTimer = 6f;
                        b7Attack = B7Attack.ironMountainCollapse;
                        ResetB7Attacks();
                        dodgeTime = 18f;
                        b7BurnDuration = 0f;
                        b7BurnTickTimer = 0f;

                        MediaPlayer.Stop();
                        MediaPlayer.IsRepeating = false;
                        MediaPlayer.Play(jogoDomainSpeak);

                        StartScreenShake(1.5f, 30f);
                        return;
                    }
                    if (b7DomainTransition)
                    {
                        b7TransitionTimer -= dt;
                        if (b7TransitionTimer <= 0f)
                        {
                            b7DomainTransition = false;
                            soulSpriteR.X = dodgeBoxR.Center.X - 10;
                            soulSpriteR.Y = dodgeBoxR.Center.Y - 10;
                            invincibilityTime = 1.5f;

                            MediaPlayer.Stop();
                            MediaPlayer.IsRepeating = true;
                            MediaPlayer.Play(battleSongs[6]);
                        }
                        return;
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);
                    Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y + 1, 12, 18);
                    Vector2 soulPosition = new Vector2(soulHitbox.Center.X, soulHitbox.Center.Y);

                    b7AttackElapsed += dt;
                    b7AttackTimer += dt;
                    b7LavaDamageTimer -= dt;

                    if (!b7DomainActive)
                    {
                        if (b7Attack == B7Attack.emberInsect)
                        {
                            if (b7AttackTimer >= b7InsectInterval)
                            {
                                SpawnB7Projectiles1();
                                b7AttackTimer -= b7InsectInterval;
                            }
                        }
                        else if (b7Attack == B7Attack.moltenBarrage)
                        {
                            float interval = b7AttackElapsed > 10f ? 0.7f : b7MoltenInterval;
                            if (b7AttackTimer >= interval)
                            {
                                SpawnB7Projectiles2();
                                b7AttackTimer -= interval;
                            }
                        }
                    }
                    else
                    {
                        UpdateB7DomainWalls();
                        float intensity = MathHelper.Clamp((350f - enemyHealth) / 350f, 0f, 1f);
                        float interval = b7DomainInterval - intensity * 0.25f;

                        if (b7AttackElapsed >= 12f)
                            interval *= 0.9f;
                        if (b7AttackTimer >= interval)
                        {
                            SpawnB7Projectiles3();
                            b7AttackTimer -= interval;
                        }
                        if (!b7SafeBox.Contains(soulHitbox))
                        {
                            if (b7LavaDamageTimer <= 0f && invincibilityTime <= 0f)
                            {
                                hitSound.Play();
                                TakeDamage(6);
                                ApplyB7Burn();
                                b7LavaDamageTimer = b7LavaDamageInterval;
                            }
                        }
                    }
                    List<b7Projectile> newLava = new List<b7Projectile>();
                    for (int i = b7Projectiles.Count - 1; i >= 0; i--)
                    {
                        b7Projectile projectile = b7Projectiles[i];
                        projectile.Update(gameTime, soulPosition);

                        if (projectile._isFinished)
                        {
                            b7Projectiles.RemoveAt(i);
                            continue;
                        }
                        if (projectile._leaveLava)
                            newLava.Add(new b7Projectile(projectile._position, jogoLava, dodgeBoxR));
                        if (projectile.Collides(soulHitbox) && invincibilityTime <= 0f)
                        {
                            if (projectile.IsLava)
                            {
                                if (b7LavaDamageTimer <= 0f)
                                {
                                    hitSound.Play();
                                    TakeDamage(projectile.Damage);
                                    ApplyB7Burn();
                                    b7LavaDamageTimer = b7LavaDamageInterval;
                                }
                            }
                            else
                            {
                                hitSound.Play();
                                TakeDamage(projectile.Damage);
                                ApplyB7Burn();
                                if (projectile._type == b7Projectile.AttackType.MoltenBarrage || projectile._type == b7Projectile.AttackType.DomainFireball)
                                    b7Projectiles.RemoveAt(i);
                            }
                        }
                    }
                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    b7Projectiles.AddRange(newLava);

                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        if (!b7DomainActive)
                        {
                            if (b7Attack == B7Attack.emberInsect)
                                b7Attack = B7Attack.moltenBarrage;
                            else b7Attack = B7Attack.emberInsect;
                        }
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b8 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[7]);
                    }
                    UpdateB8Attacks(gameTime, currentSpeed);
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        ResetB8Attacks();
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        ResetB8Attacks();
                        if (b8Attack == B8Attack.gravity)
                            b8Attack = B8Attack.curses;
                        else if (b8Attack == B8Attack.curses)
                            b8Attack = B8Attack.uzumaki;
                        else
                            b8Attack = B8Attack.gravity;
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b9 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[8]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
                else if (battle == Battle.b10 && dodgePhase)
                {
                    if (MediaPlayer.State != MediaState.Playing)
                    {
                        MediaPlayer.IsRepeating = true;
                        MediaPlayer.Play(battleSongs[9]);
                    }
                    Vector2 movement = GetMovement();

                    soulSpriteR.X += (int)(movement.X * currentSpeed * dt);
                    soulSpriteR.Y += (int)(movement.Y * currentSpeed * dt);

                    soulSpriteR.X = Math.Clamp(soulSpriteR.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
                    soulSpriteR.Y = Math.Clamp(soulSpriteR.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);

                    dodgeTime -= dt;
                    if (charHealth <= 0)
                    {
                        screen = Screen.Lose;
                    }
                    else if (dodgeTime <= 0f)
                    {
                        EndTurn();
                        dodgePhase = false;
                        screen = Screen.Select;
                        titleTime = 0f;
                    }
                }
            }
            else if (screen == Screen.Lose)
            {
                if (StartPressed())
                {
                    ResetGameProgress();
                    screen = Screen.Title;
                }
            }
            else if (screen == Screen.Select)
            {
                particleEngine.Enabled = false;
                if (battle == Battle.b7)
                {
                    float burnDt = (float)gameTime.ElapsedGameTime.TotalSeconds;

                    if (invincibilityTime > 0f)
                        invincibilityTime -= burnDt;
                    UpdateB7Burn(burnDt);
                    if (charHealth <= 0)
                    {
                        ResetB7Attacks();
                        playerAttack.Reset();
                        screen = Screen.Lose;
                        return;
                    }
                }

                if (!playerAttack.IsAttacking && !choosingBattleSkill && RightPressed())
                {
                    if (punchSelectingB && equippedSkills.Count != 0)
                    {
                        punchSelectingB = false;
                        skillSelectingB = true;
                    }
                    else if (punchSelectingB && equippedSkills.Count == 0 && selectedWeapon != "")
                    {
                        punchSelectingB = false;
                        weaponSelectingB = true;
                    }
                    else if (skillSelectingB && selectedWeapon != "")
                    {
                        skillSelectingB = false;
                        weaponSelectingB = true;
                    }
                }
                else if (!playerAttack.IsAttacking && !choosingBattleSkill && LeftPressed())
                {
                    if (weaponSelectingB && equippedSkills.Count != 0)
                    {
                        weaponSelectingB = false;
                        skillSelectingB = true;
                    }
                    else if (weaponSelectingB && equippedSkills.Count == 0)
                    {
                        weaponSelectingB = false;
                        punchSelectingB = true;
                    }
                    else if (skillSelectingB)
                    {
                        skillSelectingB = false;
                        punchSelectingB = true;
                    }
                }

                bool confirmPressed = SelectPressed();
                if (choosingBattleSkill && BackPressed())
                    choosingBattleSkill = false;

                if (!playerAttack.IsAttacking)
                {
                    if (punchSelectingB && confirmPressed)
                    {
                        playerAttack.StartPunch();
                        punchSound.Play();
                    }
                    else if (weaponSelectingB && confirmPressed)
                    {
                        if (!string.IsNullOrEmpty(selectedWeapon))
                        {
                            playerAttack.StartWeapon(selectedWeapon);
                            weaponSound.Play();
                        }
                    }
                    else if (skillSelectingB)
                    {
                        if (!choosingBattleSkill && confirmPressed)
                        {
                            if (equippedSkills.Count > 0)
                            {
                                choosingBattleSkill = true;
                                battleSkillIndex = 0;
                            }
                        }
                        else if (choosingBattleSkill)
                        {
                            if (DownPressed())
                                battleSkillIndex = (battleSkillIndex + 1) % equippedSkills.Count;
                            else if (UpPressed())
                                battleSkillIndex = (battleSkillIndex - 1 + equippedSkills.Count) % equippedSkills.Count;

                            if (confirmPressed)
                            {
                                string skill = equippedSkills[battleSkillIndex];
                                if (playerAttack.StartSkill(skill, ref charCE))
                                {
                                    PlaySkillSound(skill);
                                    choosingBattleSkill = false;
                                }
                            }
                        }
                    }
                }
                if (playerAttack.Update(gameTime))
                {
                    if (playerAttack.Damage > 0)
                    {
                        float intensity = MathHelper.Clamp(playerAttack.Damage * 0.12f, 5f, 35f);
                        float duration = MathHelper.Clamp(playerAttack.Damage * 0.002f, 0.15f, 0.6f);
                        if (playerAttack.Damage >= 300)
                            StartScreenShake(0.7f, 45f);
                        else
                            StartScreenShake(duration, intensity);
                    }
                    enemyHealth -= playerAttack.Damage;
                    enemyHealth = Math.Max(0, enemyHealth);
                    switch (playerAttack.CurrentEffect)
                    {
                        case charAttack.EffectType.Heal:
                            charHealth = Math.Min(charHealthMax, charHealth + 100);
                            break;
                        case charAttack.EffectType.Speed:
                            speedBoostTurns = skillEffectDuration;
                            break;
                        case charAttack.EffectType.Defence:
                            defenceBoostTurns = skillEffectDuration;
                            break;
                        case charAttack.EffectType.Miracle:
                            miracleTurns = skillEffectDuration;
                            break;
                    }
                    if (enemyHealth <= 0)
                    {
                        if (skipBattleActive)
                        {
                            ResetGameProgress();
                            screen = Screen.Title;
                            return;
                        }
                        if (battle == Battle.b1 && !stage2Unlock)
                        {
                            stage2Unlock = true;
                            charHealthMax = 100;
                            charCEMax = 100;
                            CERegen = 15;
                        }
                        else if (battle == Battle.b2 && !stage3Unlock)
                        {
                            stage3Unlock = true;
                            charHealthMax = 150;
                            charCEMax = 150;
                            CERegen = 20;
                        }
                        else if (battle == Battle.b3 && !stage4Unlock)
                        {
                            stage4Unlock = true;
                            charHealthMax = 200;
                            charCEMax = 200;
                        }
                        else if (battle == Battle.b4 && !stage5Unlock)
                        {
                            stage5Unlock = true;
                            charHealthMax = 250;
                            charCEMax = 250;
                            CERegen = 25;
                        }
                        else if (battle == Battle.b5 && !stage6Unlock)
                        {
                            stage6Unlock = true;
                            charHealthMax = 300;
                            charCEMax = 300;
                            CERegen = 30;
                        }
                        else if (battle == Battle.b6 && !stage7Unlock)
                        {
                            stage7Unlock = true;
                            charHealthMax = 350;
                            charCEMax = 350;
                            CERegen = 35;
                        }
                        else if (battle == Battle.b7 && !stage8Unlock)
                        {
                            stage8Unlock = true;
                            charHealthMax = 400;
                            charCEMax = 400;
                            CERegen = 40;
                        }
                        else if (battle == Battle.b8 && !stage9Unlock)
                        {
                            stage9Unlock = true;
                            charHealthMax = 450;
                            charCEMax = 450;
                            CERegen = 45;
                        }
                        else if (battle == Battle.b9 && !stage10Unlock)
                        {
                            stage10Unlock = true;
                            charHealthMax = 500;
                            charCEMax = 500;
                            CERegen = 50;
                        }
                        else if (battle == Battle.b10)
                        {
                            charHealthMax = 550;
                            charCEMax = 550;
                            CERegen = 550;
                        }
                        rewardsGenerated = false;
                        rewardsAccepted = false;
                        choosingBattleSkill = false;

                        screen = Screen.BattleRewards;
                        MediaPlayer.Stop();
                    }
                    else
                    {
                        choosingBattleSkill = false;
                        screen = Screen.Battle;

                        dodgePhase = true;
                        dodgeTime = 15f;
                        projectileTime = 0f;
                        titleTime = 0f;

                        b1Projectiles.Clear();
                        b2Projectiles.Clear();
                        b3Projectiles.Clear();
                        b4Projectiles.Clear();
                        ResetB5Attacks();
                        ResetB6Attacks();
                        ResetB7Attacks();

                        b2AttackTime = 0f;
                        b2AttackAngle = 0f;

                        b3AttackTimer = 0f;
                        b3PoisonDamageTimer = 0f;
                        b3WingKingNext = true;

                        piercingBloodTimer = 0f;
                        supernovaTimer = 0f;
                    }

                    playerAttack.Reset();
                }
            }
            else if (screen == Screen.BattleRewards)
            {
                if (skipBattleActive)
                {
                    ResetGameProgress();
                    screen = Screen.Title;
                    return;
                }
                if (MediaPlayer.State != MediaState.Playing)
                {
                    MediaPlayer.IsRepeating = true;
                    MediaPlayer.Play(menuSong);
                }
                if (!rewardsGenerated)
                    GenerateRewards();
                AddSkillandWeapons();
                if (rewardsGenerated && rewardsAccepted && StartPressed())
                    screen = Screen.Menu;
            }
            else if (screen == Screen.Menu)
            {
                particleEngine.Enabled = false;
                if (!showSkillMenu && !showStagesMenu && !showWeaponMenu)
                    MoveInMenu();
                if (stageSelecting && SelectPressed())
                {
                    stageSelecting = false;
                    showStagesMenu = true;
                    stage1Selecting = true;
                }
                else if (weaponSelecting && SelectPressed())
                {
                    showWeaponMenu = true;
                    weaponSelecting = false;
                    weaponMenuIndex = 0;
                }
                else if (skillSelecting && SelectPressed())
                {
                    showSkillMenu = true;
                    skillSelecting = false;
                    skillMenuIndex = 0;
                }
                else if (showStagesMenu)
                {
                    if (BackPressed())
                    {
                        showStagesMenu = false;
                        stage1Selecting = false;
                        stage2Selecting = false;
                        stage3Selecting = false;
                        stage4Selecting = false;
                        stage5Selecting = false;
                        stage6Selecting = false;
                        stage7Selecting = false;
                        stage8Selecting = false;
                        stage9Selecting = false;
                        stage10Selecting = false;
                        stageSelecting = true;
                    }
                    MoveStagesSelection();
                    if (stage1Selecting && SelectPressed())
                    {

                        showStagesMenu = false;
                        stage1Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b1;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        projectileTime = 0f;
                        invincibilityTime = 0f;

                        b1Projectiles.Clear();
                        charHealth = charHealthMax;
                        enemyHealthMax = 100;
                        enemyHealth = enemyHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage2Selecting && SelectPressed())
                    {

                        showStagesMenu = false;
                        stage2Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b2;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        projectileTime = 0f;
                        invincibilityTime = 0f;

                        b2Projectiles.Clear();
                        charHealth = charHealthMax;
                        enemyHealthMax = 200;
                        enemyHealth = enemyHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }

                    if (stage3Selecting && stage3Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage3Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b3;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        b3Projectiles.Clear();
                        b3AttackTimer = 0f;
                        b3PoisonDamageTimer = 0f;
                        b3WingKingNext = true;
                        enemyHealthMax = 300;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage4Selecting && stage4Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage4Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b4;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;
                        b4Projectiles.Clear();
                        piercingBloodTimer = piercingBloodInterval;
                        supernovaTimer = supernovaInterval;

                        enemyHealthMax = 400;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage5Selecting && stage5Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage5Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b5;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 500;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage6Selecting && stage6Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage6Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b6;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 600;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage7Selecting && stage7Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage7Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b7;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 700;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage8Selecting && stage8Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage8Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b8;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 800;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage9Selecting && stage9Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage9Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b9;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 900;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                    if (stage10Selecting && stage10Unlock && SelectPressed())
                    {
                        showStagesMenu = false;
                        stage10Selecting = false;
                        stageSelecting = true;
                        screen = Screen.Battle;
                        battle = Battle.b10;
                        dodgePhase = true;
                        dodgeTime = 15f;
                        invincibilityTime = 0f;

                        enemyHealthMax = 1000;
                        enemyHealth = enemyHealthMax;
                        charHealth = charHealthMax;
                        playerAttack.Reset();
                        choosingBattleSkill = false;
                        ResetBattleEffects();
                        MediaPlayer.Stop();
                    }
                }
                else if (showWeaponMenu)
                {
                    if (BackPressed())
                    {
                        showWeaponMenu = false;
                        weaponSelecting = true;
                    }

                    if (weaponList.Count > 0)
                    {
                        if (RightPressed())
                        {
                            weaponMenuIndex++;

                            if (weaponMenuIndex >= weaponList.Count)
                                weaponMenuIndex = 0;
                        }
                        else if (LeftPressed())
                        {
                            weaponMenuIndex--;

                            if (weaponMenuIndex < 0)
                                weaponMenuIndex = weaponList.Count - 1;
                        }

                        if (DownPressed())
                        {
                            weaponMenuIndex += 4;

                            if (weaponMenuIndex >= weaponList.Count)
                                weaponMenuIndex = 0;
                        }
                        else if (UpPressed())
                        {
                            weaponMenuIndex -= 4;

                            if (weaponMenuIndex < 0)
                                weaponMenuIndex = weaponList.Count - 1;
                        }

                        if (SelectPressed())
                        {
                            string weapon = weaponList[weaponMenuIndex];
                            selectedWeapon = selectedWeapon == weapon ? "" : weapon;
                        }
                    }
                }
                else if (showSkillMenu)
                {
                    if (BackPressed())
                    {
                        showSkillMenu = false;
                        skillSelecting = true;
                    }

                    if (skillList.Count > 0)
                    {
                        if (RightPressed())
                        {
                            skillMenuIndex++;

                            if (skillMenuIndex >= skillList.Count)
                                skillMenuIndex = 0;
                        }
                        else if (LeftPressed())
                        {
                            skillMenuIndex--;

                            if (skillMenuIndex < 0)
                                skillMenuIndex = skillList.Count - 1;
                        }
                        if (DownPressed())
                        {
                            skillMenuIndex += 4;

                            if (skillMenuIndex >= skillList.Count)
                                skillMenuIndex = 0;
                        }
                        else if (UpPressed())
                        {
                            skillMenuIndex -= 4;

                            if (skillMenuIndex < 0)
                                skillMenuIndex = skillList.Count - 1;
                        }
                        if (SelectPressed())
                        {
                            string skill = skillList[skillMenuIndex];

                            if (equippedSkills.Contains(skill))
                            {
                                equippedSkills.Remove(skill);
                            }
                            else if (equippedSkills.Count < 3)
                            {
                                equippedSkills.Add(skill);
                            }
                        }
                    }
                }
            }
            base.Update(gameTime);
        }
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here
            Matrix shakeMatrix = Matrix.CreateTranslation(shakeOffset.X, shakeOffset.Y, 0f);
            _spriteBatch.Begin(transformMatrix: shakeMatrix * _transformMatrix);

            if (screen == Screen.Title)
            {
                _spriteBatch.Draw(titleImg, window, Color.White * titleO);
                _spriteBatch.DrawString(titleFont, "Press Space / START to start", startOption, Color.White);
            }
            else if (screen == Screen.Quit)
            {
                _spriteBatch.DrawString(titleFont, "You are trying to quit. Are you sure?", new Vector2(350, 100), Color.White);
                _spriteBatch.DrawString(titleFont, "Press A/Enter to quit and B/Backspace to continue the game", new Vector2(30, 650), Color.White);
            }
            else if (screen == Screen.Skip)
            {
                string[] names = { "Grade 4 Curse", "Grasshopper Curse", "Brothers Curses", "Choso", "Kurourushi", "Mahito", "Jogo", "Kenjaku", "Mahoraga", "Sukuna" };
                _spriteBatch.DrawString(titleFont, "BATTLE SKIP", new Vector2(30, 40), Color.White);
                _spriteBatch.DrawString(stagesFont, "Joystick/WASD: Select\nA/Enter: Start battle\nB/Backspace / LB/Tab: Back", new Vector2(30, 150), Color.White);
                _spriteBatch.DrawString(stagesFont, "Temporary loadout:\nCleave\nDismantle\nFuga\nInverted Spear", new Vector2(30, 350), Color.White);
                _spriteBatch.DrawString(stagesFont, "WARNING:\nStarting a skipped battle resets all game progress.\nNo rewards or stage unlocks.", new Vector2(30, 600), Color.Red);

                for (int i = 0; i < names.Length; i++)
                {
                    int x = 700 + (i / 5) * 450;
                    int y = 15 + (i % 5) * 175;

                    Color tint = i == skipStageIndex ? Color.Yellow : Color.White;
                    _spriteBatch.Draw(menuOptions[i + 3], new Rectangle(x, y, 300, 120), tint);
                }
            }
            else if (screen == Screen.Opening)
            {
                DrawOpeningText();
            }
            else if (screen == Screen.Battle)
            {
                if (battle == Battle.b1)
                {
                    _spriteBatch.Draw(backgrounds[1], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[0], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b1Projectile b1projectile in b1Projectiles)
                    {
                        _spriteBatch.Draw(enemyAttacks[0], b1projectile.Position, null, Color.White, b1projectile.Rotation, new Vector2(enemyAttacks[0].Width / 2f, enemyAttacks[0].Height / 2f), 0.5f, SpriteEffects.None, 0f);
                    }
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, soulSpriteR, Color.White);
                    particleEngine.Draw(_spriteBatch);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b2)
                {
                    _spriteBatch.Draw(backgrounds[2], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[1], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b2Projectile projectile in b2Projectiles)
                    {
                        projectile.Draw(_spriteBatch);
                    }
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    particleEngine.Draw(_spriteBatch);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b3)
                {
                    _spriteBatch.Draw(backgrounds[3], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[2], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b3Projectile projectile in b3Projectiles)
                        projectile.Draw(_spriteBatch);
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b4)
                {
                    _spriteBatch.Draw(backgrounds[4], window, Color.WhiteSmoke);
                    _spriteBatch.Draw(enemyTextures[3], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b4Projectile projectile in b4Projectiles)
                        projectile.Draw(_spriteBatch);
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b5)
                {
                    _spriteBatch.Draw(backgrounds[5], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[4], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b5Projectile projectile in b5Projectiles)
                        projectile.Draw(_spriteBatch);
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b6)
                {
                    _spriteBatch.Draw(backgrounds[6], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[5], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b6Projectile projectile in b6Projectiles)
                        projectile.DrawGround(_spriteBatch);
                    foreach (b6Projectile projectile in b6Projectiles)
                        projectile.Draw(_spriteBatch);
                    mahitoParticleEngine.Draw(_spriteBatch);
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    particleEngine.Draw(_spriteBatch);
                    mahitoParticleEngine.Draw(_spriteBatch);
                    if (b6Slowed)
                        _spriteBatch.DrawString(stagesFont, "SLOWED -50%", new Vector2(dodgeBoxR.Left, dodgeBoxR.Bottom + 10), Color.Orange);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b7)
                {
                    _spriteBatch.Draw(backgrounds[7], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[6], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    if (b7DomainActive)
                    {
                        DrawB7DomainLava();
                        _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.DarkRed);
                    }
                    else
                    {
                        _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                        _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    }
                    foreach (b7Projectile projectile in b7Projectiles)
                        projectile.DrawGround(_spriteBatch);
                    foreach (b7Projectile projectile in b7Projectiles)
                        projectile.Draw(_spriteBatch, barTexture);
                    Color soulColor = Color.White;
                    if (b7BurnDuration > 0f)
                    {
                        float pulse = 0.5f + 0.5f * (float)Math.Sin(b7BurnDuration * 18f);
                        soulColor = Color.Lerp(Color.White, Color.OrangeRed, pulse);
                    }
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), soulColor);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                    if (b7DomainTransition)
                    {
                        float fade = MathHelper.Clamp(b7TransitionTimer / 3f, 0f, 1f);
                        _spriteBatch.Draw(jogoDomainActivation, window, Color.White * fade);
                        _spriteBatch.Draw(barTexture, window, Color.Black * (0.3f + fade * 0.4f));
                        string domainText = "DOMAIN EXPANSION";
                        string domainName = "COFFIN OF THE IRON MOUNTAIN";
                        Vector2 textSize = titleFont.MeasureString(domainText);
                        Vector2 nameSize = stagesFont.MeasureString(domainName);

                        _spriteBatch.DrawString(titleFont, domainText, new Vector2(window.Center.X - textSize.X / 2f, 390), Color.OrangeRed);
                        _spriteBatch.DrawString(stagesFont, domainName, new Vector2(window.Center.X - nameSize.X / 2f, 460), Color.Orange);
                    }
                }
                else if (battle == Battle.b8)
                {
                    _spriteBatch.Draw(backgrounds[8], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[7], new Rectangle(575, 140, 350, 400), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);
                    foreach (b8Projectile projectile in b8Projectiles)
                        projectile.Draw(_spriteBatch);
                    if (b8Attack == B8Attack.gravity)
                    {
                        string gravityText = b8Gravity.Y > 0 ? "Gravity: DOWN" : b8Gravity.Y < 0 ? "Gravity: UP" : b8Gravity.X < 0 ? "Gravity: LEFT" : "Gravity: RIGHT";
                        _spriteBatch.DrawString(stagesFont, gravityText + " | SPACE / A to jump", new Vector2(dodgeBoxR.Left, dodgeBoxR.Bottom + 5), Color.Cyan);
                    }
                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b9)
                {
                    _spriteBatch.Draw(backgrounds[9], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[8], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);

                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b10)
                {
                    Drawb10Bg();
                    _spriteBatch.Draw(backgrounds[10], window, Color.White);
                    if (enemyHealth > 500)
                        _spriteBatch.Draw(enemyTextures[9], new Rectangle(600, 100, 300, 300), Color.White);
                    else if (enemyHealth <= 500)
                        _spriteBatch.Draw(enemyTextures[10], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));
                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(dodgeBoxInside, dodgeBoxR, Color.White);
                    _spriteBatch.Draw(dodgeBoxT, dodgeBoxR, Color.White * titleO);

                    if (invincibilityTime <= 0f || (int)(invincibilityTime * 10) % 2 == 0)
                        _spriteBatch.Draw(soulSpirteT, new Rectangle(soulSpriteR.X, soulSpriteR.Y, 20, 20), Color.White);
                    _spriteBatch.Draw(emptyBox, healthBox, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
            }
            else if (screen == Screen.Select)
            {
                if (battle == Battle.b1)
                {
                    _spriteBatch.Draw(backgrounds[1], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[0], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b2)
                {
                    _spriteBatch.Draw(backgrounds[2], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[1], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b3)
                {
                    _spriteBatch.Draw(backgrounds[3], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[2], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b4)
                {
                    _spriteBatch.Draw(backgrounds[4], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[3], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b5)
                {
                    _spriteBatch.Draw(backgrounds[5], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[4], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b6)
                {
                    _spriteBatch.Draw(backgrounds[6], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[5], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b7)
                {
                    _spriteBatch.Draw(backgrounds[7], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[6], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b8)
                {
                    _spriteBatch.Draw(backgrounds[8], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[7], new Rectangle(575, 140, 350, 400), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b9)
                {
                    _spriteBatch.Draw(backgrounds[9], window, Color.White);
                    _spriteBatch.Draw(enemyTextures[8], new Rectangle(550, 100, 400, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
                else if (battle == Battle.b10)
                {
                    Drawb10Bg();
                    _spriteBatch.Draw(backgrounds[10], window, Color.White);
                    if (enemyHealth > 500)
                        _spriteBatch.Draw(enemyTextures[9], new Rectangle(600, 100, 300, 300), Color.White);
                    else if (enemyHealth <= 500)
                        _spriteBatch.Draw(enemyTextures[10], new Rectangle(600, 100, 300, 300), Color.White);
                    _spriteBatch.Draw(barTexture, enemyHBarR, Color.DarkRed);
                    int enemyBarWidth = (int)(enemyHBarR.Width * ((float)enemyHealth / enemyHealthMax));

                    if (enemyBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(enemyHBarR.X, enemyHBarR.Y, enemyBarWidth, enemyHBarR.Height), Color.Red);
                    _spriteBatch.Draw(enemyHBarT, enemyHR, Color.White);
                    _spriteBatch.DrawString(titleFont, "Enemy HP: " + enemyHealth + "/" + enemyHealthMax, new Vector2(50, 35), Color.White);
                    _spriteBatch.Draw(emptyBox, battleMenu, Color.White);
                    _spriteBatch.Draw(barTexture, charHBarR, Color.DarkRed);
                    int playerBarWidth = (int)(charHBarR.Width * ((float)charHealth / charHealthMax));
                    if (playerBarWidth > 0)
                        _spriteBatch.Draw(barTexture, new Rectangle(charHBarR.X, charHBarR.Y, playerBarWidth, charHBarR.Height), Color.Green);
                    _spriteBatch.DrawString(titleFont, "HP: " + charHealth + "/" + charHealthMax, new Vector2(50, 800), Color.White);
                    _spriteBatch.Draw(charHBarT, charHR, Color.White);
                    if (punchSelectingB)
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.Yellow);
                    else
                        _spriteBatch.Draw(punchSelection, punchOptionR, Color.White);
                    _spriteBatch.Draw(weaponSelection, weaponOptionR, weaponSelectingB ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(skillSelection, skillOptionR, skillSelectingB ? Color.Yellow : Color.White);
                    if (equippedSkills.Count == 0)
                        _spriteBatch.Draw(menuOptions[13], skillOptionR, Color.White * 0.3f);
                    if (selectedWeapon == "")
                        _spriteBatch.Draw(menuOptions[13], weaponOptionR, Color.White * 0.3f);
                    playerAttack.Draw(_spriteBatch);
                    DrawBattleSkillSelector();
                    DrawCursedEnergy();
                    DrawActiveEffects();
                }
            }
            else if (screen == Screen.BattleRewards)
            {
                if (battle == Battle.b1)
                    _spriteBatch.DrawString(titleFont, "You have defeated the grade 4 curse and got rewards!", new Vector2(150, 35), Color.White);
                else if (battle == Battle.b2)
                    _spriteBatch.DrawString(titleFont, "You have defeated the Grasshopper Curse and got rewards!", new Vector2(140, 35), Color.White);
                else if (battle == Battle.b3)
                    _spriteBatch.DrawString(titleFont, "You have defeated Choso's Brothers and got rewards!", new Vector2(170, 35), Color.White);
                else if (battle == Battle.b4)
                    _spriteBatch.DrawString(titleFont, "You have defeated Choso and got rewards!", new Vector2(200, 35), Color.White);
                else if (battle == Battle.b5)
                    _spriteBatch.DrawString(titleFont, "You have defeated Kurourushi and got rewards!", new Vector2(190, 35), Color.White);
                else if (battle == Battle.b6)
                    _spriteBatch.DrawString(titleFont, "You have defeated Mahito and got rewards!", new Vector2(205, 35), Color.White);
                else if (battle == Battle.b7)
                    _spriteBatch.DrawString(titleFont, "You have defeated Jogo and got rewards!", new Vector2(210, 35), Color.White);
                else if (battle == Battle.b8)
                    _spriteBatch.DrawString(titleFont, "You have defeated Kenjaku and got rewards!", new Vector2(200, 35), Color.White);
                else if (battle == Battle.b9)
                    _spriteBatch.DrawString(titleFont, "You have defeated Mahoraga and got rewards!", new Vector2(200, 35), Color.White);
                else if (battle == Battle.b10)
                    _spriteBatch.DrawString(titleFont, "You have defeated Sukuna and got rewards!", new Vector2(210, 35), Color.White);
                _spriteBatch.DrawString(titleFont, "Press A/Enter to accept rewards then START/Space", new Vector2(70, 90), Color.White);
                DrawRewards();
            }
            else if (screen == Screen.Menu)
            {
                _spriteBatch.Draw(backgrounds[0], window, Color.White);
                if (skillSelecting)
                    _spriteBatch.Draw(menuOptions[0], skillsMenuR, Color.Yellow);
                else
                    _spriteBatch.Draw(menuOptions[0], skillsMenuR, Color.White);
                if (stageSelecting)
                    _spriteBatch.Draw(menuOptions[1], stagesMenuR, Color.Yellow);
                else
                    _spriteBatch.Draw(menuOptions[1], stagesMenuR, Color.White);
                if (weaponSelecting)
                    _spriteBatch.Draw(menuOptions[2], weaponsMenuR, Color.Yellow);
                else
                    _spriteBatch.Draw(menuOptions[2], weaponsMenuR, Color.White);
                if (showStagesMenu)
                {
                    if (stage1Selecting)
                        _spriteBatch.Draw(menuOptions[3], new Rectangle(700, 25, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[3], new Rectangle(700, 25, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Grade 4 Curse", new Vector2(750, 160), Color.White);
                    if (stage2Selecting)
                        _spriteBatch.Draw(menuOptions[4], new Rectangle(700, 200, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[4], new Rectangle(700, 200, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Grasshopper Curse", new Vector2(720, 335), Color.White);
                    if (stage3Selecting)
                        _spriteBatch.Draw(menuOptions[5], new Rectangle(700, 375, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[5], new Rectangle(700, 375, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Brothers Curses", new Vector2(730, 510), Color.White);
                    if (stage4Selecting)
                        _spriteBatch.Draw(menuOptions[6], new Rectangle(700, 550, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[6], new Rectangle(700, 550, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Choso", new Vector2(800, 685), Color.White);
                    if (stage5Selecting)
                        _spriteBatch.Draw(menuOptions[7], new Rectangle(700, 725, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[7], new Rectangle(700, 725, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Kurourushi", new Vector2(790, 855), Color.White);
                    if (stage6Selecting)
                        _spriteBatch.Draw(menuOptions[8], new Rectangle(1150, 25, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[8], new Rectangle(1150, 25, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Mahito", new Vector2(1255, 160), Color.White);
                    if (stage7Selecting)
                        _spriteBatch.Draw(menuOptions[9], new Rectangle(1150, 200, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[9], new Rectangle(1150, 200, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Jogo", new Vector2(1255, 335), Color.White);
                    if (stage8Selecting)
                        _spriteBatch.Draw(menuOptions[10], new Rectangle(1150, 375, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[10], new Rectangle(1150, 375, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Kenj aku", new Vector2(1235, 510), Color.White);
                    if (stage9Selecting)
                        _spriteBatch.Draw(menuOptions[11], new Rectangle(1150, 550, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[11], new Rectangle(1150, 550, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Mahoraga", new Vector2(1235, 685), Color.White);
                    if (stage10Selecting)
                        _spriteBatch.Draw(menuOptions[12], new Rectangle(1150, 725, 300, 130), Color.Yellow);
                    else
                        _spriteBatch.Draw(menuOptions[12], new Rectangle(1150, 725, 300, 130), Color.White);
                    _spriteBatch.DrawString(stagesFont, "Sukuna", new Vector2(1220, 855), Color.White);
                    if (!stage3Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(700, 375, 300, 130), Color.White * 0.7f);
                    if (!stage4Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(700, 550, 300, 130), Color.White * 0.7f);
                    if (!stage5Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(700, 725, 300, 130), Color.White * 0.7f);
                    if (!stage6Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(1150, 25, 300, 130), Color.White * 0.7f);
                    if (!stage7Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(1150, 200, 300, 130), Color.White * 0.7f);
                    if (!stage8Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(1150, 375, 300, 130), Color.White * 0.7f);
                    if (!stage9Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(1150, 550, 300, 130), Color.White * 0.7f);
                    if (!stage10Unlock)
                        _spriteBatch.Draw(menuOptions[13], new Rectangle(1150, 725, 300, 130), Color.White * 0.7f);
                }
                else if (showWeaponMenu)
                    DrawWeaponMenu();
                else if (showSkillMenu)
                    DrawSkillMenu();
            }
            else if (screen == Screen.Lose)
            {
                _spriteBatch.Draw(backgrounds[12], window, Color.White);
                _spriteBatch.DrawString(titleFont, "Press START/Space to restart", new Vector2(skipOption.X - 50, skipOption.Y), Color.White);
            }
            _spriteBatch.End();
            base.Draw(gameTime);
        }
        void DrawOpeningText()
        {
            if (titleTime <= 22f)
            {
                _spriteBatch.DrawString(titleFont, "Press Enter / A to skip", skipOption, Color.White * 0.5f);
                _spriteBatch.DrawString(titleFont, "Welcome to the Culling Games!", openingText, Color.White);
                _spriteBatch.DrawString(titleFont, "Curses are going around like crazy!", new Vector2(openingText.X, openingText.Y + 300), Color.White);
                _spriteBatch.DrawString(titleFont, "It's your job to stop them.", new Vector2(openingText.X, openingText.Y + 500), Color.White);
                _spriteBatch.DrawString(titleFont, "You will get skills and items as you fight.", new Vector2(openingText.X, openingText.Y + 700), Color.White);
                _spriteBatch.DrawString(titleFont, "Avoid attacks as best you can.", new Vector2(openingText.X, openingText.Y + 900), Color.White);
                _spriteBatch.DrawString(titleFont, "Enemies will get progressively harder!", new Vector2(openingText.X, openingText.Y + 1100), Color.White);
                _spriteBatch.DrawString(titleFont, "I'll give you an easy enemy to start.", new Vector2(openingText.X, openingText.Y + 1300), Color.White);
                _spriteBatch.DrawString(titleFont, "Good Luck!", new Vector2(openingText.X, openingText.Y + 1500), Color.White);
            }
            else
            {
                _spriteBatch.DrawString(titleFont, "CONTROLS",
                    new Vector2(600, 50), Color.White);

                _spriteBatch.DrawString(titleFont, "KEYBOARD",
                    new Vector2(100, 150), Color.Yellow);

                _spriteBatch.DrawString(titleFont, "CONTROLLER",
                    new Vector2(800, 150), Color.Yellow);

                string keyboardControls =
                    "Move: WASD / Arrow Keys\n\n" +
                    "Select: Enter\n\n" +
                    "Back: Backspace\n\n" +
                    "Pause: Escape\n\n" +
                    "Skip Battle: Tab\n\n" +
                    "Start: Space";

                string controllerControls =
                    "Move: Joystick\n\n" +
                    "Select: A\n\n" +
                    "Back: B\n\n" +
                    "Pause: Z(on back of controller)\n\n" +
                    "Skip Battle: LB(button on top of controller)\n\n" +
                    "Start: START";

                _spriteBatch.DrawString(stagesFont, keyboardControls, new Vector2(100, 250), Color.White);
                _spriteBatch.DrawString(stagesFont, controllerControls, new Vector2(800, 250), Color.White);
                _spriteBatch.DrawString(titleFont, "Press SPACE / START to begin", new Vector2(400, 800), Color.White);
            }
        }
        void Spawnb1Projectiles()
        {
            Vector2 spawnPosition = Vector2.Zero;
            int side = random.Next(4);
            switch (side)
            {
                case 0:
                    spawnPosition = new Vector2(random.Next(dodgeBoxR.Left, dodgeBoxR.Right), dodgeBoxR.Top - 40);
                    break;

                case 1:
                    spawnPosition = new Vector2(random.Next(dodgeBoxR.Left, dodgeBoxR.Right), dodgeBoxR.Bottom + 40);
                    break;

                case 2:
                    spawnPosition = new Vector2(dodgeBoxR.Left - 40, random.Next(dodgeBoxR.Top, dodgeBoxR.Bottom));
                    break;

                case 3:
                    spawnPosition = new Vector2(dodgeBoxR.Right + 40, random.Next(dodgeBoxR.Top, dodgeBoxR.Bottom));
                    break;
            }
            Vector2 soulCenter = new Vector2(soulSpriteR.Center.X, soulSpriteR.Center.Y);
            Vector2 direction = soulCenter - spawnPosition;
            direction.Normalize();

            float rotation = (float)Math.Atan2(direction.Y, direction.X);

            b1Projectiles.Add(new b1Projectile(spawnPosition, direction, rotation));
        }
        void SpawnB2Projectiles()
        {
            Vector2 soulCenter = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);

            int projectileCount = 10;
            float radius = 250f;

            for (int i = 0; i < projectileCount; i++)
            {
                float angle = MathHelper.TwoPi * i / projectileCount + b2AttackAngle;

                Vector2 spawnPosition = soulCenter + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
                Vector2 direction = soulCenter - spawnPosition;
                direction.Normalize();

                float rotation = (float)Math.Atan2(direction.Y, direction.X);

                b2Projectiles.Add(new b2Projectile(spawnPosition, direction, rotation, enemyAttacks[1]));
            }
            b2AttackAngle += 0.25f;
        }
        void SpawnB3Projectiles1()
        {
            bool fromLeft = random.Next(2) == 0;

            Vector2 spawnPosition = new Vector2(fromLeft ? dodgeBoxR.Left - 35 : dodgeBoxR.Right + 35, dodgeBoxR.Center.Y);
            Vector2 target = new Vector2(soulSpriteR.Center.X, soulSpriteR.Center.Y);
            Vector2 baseDirection = target - spawnPosition;
            baseDirection.Normalize();

            float baseAngle = (float)Math.Atan2(baseDirection.Y, baseDirection.X);
            int projectileCount = 7;
            float angleSpacing = 0.17f;

            for (int i = 0; i < projectileCount; i++)
            {
                float angle = baseAngle + (i - projectileCount / 2) * angleSpacing;

                Vector2 direction = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));

                b3Projectiles.Add(new b3Projectile(spawnPosition, direction, b3Projectile.ProjectileType.WingKing, enemyAttacks[2]));
            }
        }
        void SpawnB3Projectiles2()
        {
            Vector2 target = new Vector2(soulSpriteR.Center.X, soulSpriteR.Center.Y);
            for (int i = 0; i < 3; i++)
            {
                Vector2 spawnPosition = new Vector2(dodgeBoxR.Left + 100 + i * 230, dodgeBoxR.Top - 35);
                Vector2 direction = target - spawnPosition;
                if (direction.LengthSquared() > 0f)
                    direction.Normalize();
                else
                    direction = Vector2.UnitY;
                b3Projectiles.Add(new b3Projectile(spawnPosition, direction, b3Projectile.ProjectileType.RottingBlood, enemyAttacks[3]));
            }
        }
        void SpawnB4Projectiles1()
        {
            int side = random.Next(0, 4);

            Vector2 position = Vector2.Zero;
            Vector2 direction = Vector2.Zero;
            int x = random.Next(dodgeBoxR.Left + 20, dodgeBoxR.Right - 20);
            int y = random.Next(dodgeBoxR.Top + 20, dodgeBoxR.Bottom - 20);

            switch (side)
            {
                case 0:
                    position = new Vector2(dodgeBoxR.Left, y);
                    direction = Vector2.UnitX;
                    break;

                case 1:
                    position = new Vector2(dodgeBoxR.Right, y);
                    direction = -Vector2.UnitX;
                    break;

                case 2:
                    position = new Vector2(x, dodgeBoxR.Top);
                    direction = Vector2.UnitY;
                    break;

                case 3:
                    position = new Vector2(x, dodgeBoxR.Bottom);
                    direction = -Vector2.UnitY;
                    break;
            }
            b4Projectiles.Add(new b4Projectile(position, direction, chosoHands, chosoCharge, chosoBeam, dodgeBoxR));
        }
        void SpawnB4Projectiles2()
        {
            for (int i = 0; i < 2; i++)
            {
                Vector2 position = new Vector2(random.Next(dodgeBoxR.Left + 35, dodgeBoxR.Right - 35), random.Next(dodgeBoxR.Top + 35, dodgeBoxR.Bottom - 35));
                b4Projectiles.Add(new b4Projectile(position, chosoCharge, supernovaFrames));
            }
        }
        void SpawnB5Projectiles1()
        {
            Vector2 target = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);

            b5Projectiles.Add(new b5Projectile(target, swarmAngle, kurourushiRoach, dodgeBoxR));
            swarmAngle += MathHelper.PiOver4;

            if (swarmAngle >= MathHelper.TwoPi)
                swarmAngle -= MathHelper.TwoPi;
        }
        void SpawnB5Projectiles2()
        {
            Vector2 target = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);
            float angle = random.Next(0, 4) * MathHelper.PiOver4;

            b5Projectiles.Add(
                new b5Projectile(target, angle, kurourushiSlash, kurourushiEgg, kurourushiRoach, barTexture, dodgeBoxR));

            if (enemyHealth <= enemyHealthMax * 0.3f)
            {
                b5Projectiles.Add(new b5Projectile(target, angle = MathHelper.PiOver2, kurourushiSlash, kurourushiEgg, kurourushiRoach, barTexture, dodgeBoxR));
            }
        }
        void SpawnB6Projectiles1()
        {
            bool verticleSlice = random.NextDouble() < 0.4;
            Vector2 target = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);
            b6Projectiles.Add(new b6Projectile(target, mahitoSliceFrames, mahitoWarningCircle, dodgeBoxR, verticleSlice));
        }
        void SpawnB6Projectiles2()
        {
            Vector2 target = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);
            target.X = MathHelper.Clamp(target.X, dodgeBoxR.Left + 60, dodgeBoxR.Right - 60);
            target.Y = MathHelper.Clamp(target.Y, dodgeBoxR.Top + 60, dodgeBoxR.Bottom - 60);
            b6Projectiles.Add(new b6Projectile(target, mahitoRockyGround, mahitoWarningCircle, dodgeBoxR));

            bool enraged = enemyHealth <= enemyHealthMax * 0.5f;
            double doubleSlamChance = enraged ? 0.35 : 0.15;
            if (random.NextDouble() < doubleSlamChance)
            {
                Vector2 secondTarget = target;

                secondTarget.X += random.Next(2) == 0 ? -230f : 230f;
                secondTarget.X = MathHelper.Clamp(secondTarget.X, dodgeBoxR.Left + 60, dodgeBoxR.Right - 60);
                secondTarget.Y = MathHelper.Clamp(secondTarget.Y + random.Next(-70, 71), dodgeBoxR.Top + 60, dodgeBoxR.Bottom - 60);

                if (Vector2.Distance(target, secondTarget) >= 150f)
                    b6Projectiles.Add(new b6Projectile(secondTarget, mahitoRockyGround, mahitoWarningCircle, dodgeBoxR));
            }
        }
        void SpawnB7Projectiles1()
        {
            int insectCount = 0;
            foreach (b7Projectile projectile in b7Projectiles)
            {
                if (projectile._type == b7Projectile.AttackType.EmberInsect)
                    insectCount++;
            }
            if (insectCount >= b7MaxInsects)
                return;
            Vector2 position = GetB7EdgePosition();
            Vector2 soulPosition = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);
            if (Vector2.Distance(position, soulPosition) < 150f)
            {
                if (soulPosition.X > dodgeBoxR.Center.X)
                    position.X = dodgeBoxR.Left + 20;
                else
                    position.X = dodgeBoxR.Right + 20;
            }
            Vector2 direction = soulPosition - position;

            if (direction.LengthSquared() > 0.001f)
                direction.Normalize();
            else
                direction = Vector2.UnitX;

            b7Projectiles.Add(new b7Projectile(position, direction, jogoEmberInsect, dodgeBoxR));
        }
        Vector2 GetB7EdgePosition()
        {
            int side = random.Next(4);
            if (side == 0)
                return new Vector2(dodgeBoxR.Left - 30, random.Next(dodgeBoxR.Top + 20, dodgeBoxR.Bottom - 20));

            if (side == 1)
                return new Vector2(dodgeBoxR.Right + 30, random.Next(dodgeBoxR.Top + 20, dodgeBoxR.Bottom - 20));
            if (side == 2)
                return new Vector2(random.Next(dodgeBoxR.Left + 20, dodgeBoxR.Right - 20), dodgeBoxR.Top - 30);
            return new Vector2(random.Next(dodgeBoxR.Left + 20, dodgeBoxR.Right - 20), dodgeBoxR.Bottom + 30);
        }
        void SpawnB7Projectiles2()
        {
            int projectileCount = b7AttackElapsed >= 18f ? 3 : 2;
            int lanes = 20;
            float laneWidth = (float)dodgeBoxR.Width / lanes;
            List<int> usedLanes = new List<int>();
            for (int i = 0; i < projectileCount; i++)
            {
                int lane;
                do
                {
                    lane = random.Next(lanes);
                }
                while (usedLanes.Contains(lane));
                usedLanes.Add(lane);
                float x = dodgeBoxR.Left + laneWidth * lane + laneWidth / 2f;

                Vector2 position = new Vector2(x, dodgeBoxR.Top - 60);
                Vector2 direction = Vector2.UnitY;
                float speed = random.Next(300, 500);

                if (b7AttackElapsed >= 10f)
                    speed *= 1.1f;
                b7Projectiles.Add(new b7Projectile(position, direction, jogoMoltenBarrage, dodgeBoxR, speed, false));
            }
        }
        void UpdateB7DomainWalls()
        {
            float progress = MathHelper.Clamp(b7AttackElapsed / 18f, 0f, 1f);
            float intensity = MathHelper.Clamp((350f - enemyHealth) / 350f, 0f, 1f);

            float width = MathHelper.Lerp(dodgeBoxR.Width - 50f, dodgeBoxR.Width * 0.38f, progress);
            float height = MathHelper.Lerp(dodgeBoxR.Height - 30f, dodgeBoxR.Height * 0.42f, progress);

            width += (float)Math.Sin(b7AttackElapsed * 1.8f) * 45f;
            height += (float)Math.Sin(b7AttackElapsed * 2.2f) * 25f;

            width -= intensity * 60f;
            height -= intensity * 20f;

            width = MathHelper.Clamp(width, 180f, dodgeBoxR.Width);
            height = MathHelper.Clamp(height, 100f, dodgeBoxR.Height);

            float centerX = dodgeBoxR.Center.X + (float)Math.Sin(b7AttackElapsed * 1.1f) * (60f + 80f * progress);
            float centerY = dodgeBoxR.Center.Y + (float)Math.Cos(b7AttackElapsed * 1.4f) * (20f + 35f * progress);
            float x = centerX - width / 2f;
            float y = centerY - height / 2f;
            x = MathHelper.Clamp(x, dodgeBoxR.Left, dodgeBoxR.Right - width);
            y = MathHelper.Clamp(y, dodgeBoxR.Top, dodgeBoxR.Bottom - height);

            b7SafeBox = new Rectangle((int)x, (int)y, (int)width, (int)height);
        }
        void SpawnB7Projectiles3()
        {
            Vector2 soulPosition = new Vector2(soulSpriteR.X + 10, soulSpriteR.Y + 10);
            Vector2 position = GetB7EdgePosition();

            for (int i = 0; i < 10; i++)
            {
                if (Vector2.Distance(position, soulPosition) >= 180f)
                    break;
                position = GetB7EdgePosition();
            }
            if (Vector2.Distance(position, soulPosition) < 180f)
                position.X = soulPosition.X > dodgeBoxR.Center.X ? dodgeBoxR.Left - 30 : dodgeBoxR.Right + 30;

            Vector2 direction = soulPosition - position;
            if (direction.LengthSquared() > 0.001f)
                direction.Normalize();
            else
                direction = Vector2.UnitX;

            float intensity = MathHelper.Clamp((350f - enemyHealth) / 350f, 0f, 1f);
            float speed = 200f + intensity * 40f;
            float angle = (float)Math.Atan2(direction.Y, direction.X);

            if (b7AttackElapsed < 8f)
                b7Projectiles.Add(new b7Projectile(position, direction, jogoDomainFireball, dodgeBoxR, speed, true));
            else
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    float spreadAngle = angle + i * 0.35f;
                    Vector2 spreadDirection = new Vector2((float)Math.Cos(spreadAngle), (float)Math.Sin(spreadAngle));
                    b7Projectiles.Add(new b7Projectile(position, spreadDirection, jogoDomainFireball, dodgeBoxR, speed, true));
                }
            }
        }
        void ApplyB7Burn()
        {
            if (b7BurnDuration <= 0f)
                b7BurnTickTimer = 0f;
            b7BurnDuration = b7DomainActive ? 6f : 5f;
        }
        void UpdateB7Burn(float dt)
        {
            if (b7BurnDuration <= 0f)
                return;

            float elapsed = Math.Min(dt, b7BurnDuration);
            b7BurnDuration -= elapsed;
            b7BurnTickTimer += elapsed;

            while (b7BurnTickTimer >= b7BurnTickInterval)
            {
                b7BurnTickTimer -= b7BurnTickInterval;

                int damagePerTick = b7DomainActive ? 3 : 2;
                int totalDamage = damagePerTick;

                TakeDamage(totalDamage, false);
            }

            if (b7BurnDuration <= 0f)
            {
                b7BurnDuration = 0f;
                b7BurnTickTimer = 0f;
            }
        }
        void DrawB7DomainLava()
        {
            Rectangle topLava = new Rectangle(dodgeBoxR.Left, dodgeBoxR.Top, dodgeBoxR.Width, Math.Max(0, b7SafeBox.Top - dodgeBoxR.Top));
            Rectangle bottomLava = new Rectangle(dodgeBoxR.Left, b7SafeBox.Bottom, dodgeBoxR.Width, Math.Max(0, dodgeBoxR.Bottom - b7SafeBox.Bottom));
            Rectangle leftLava = new Rectangle(dodgeBoxR.Left, b7SafeBox.Top, Math.Max(0, b7SafeBox.Left - dodgeBoxR.Left), b7SafeBox.Height);
            Rectangle rightLava = new Rectangle(b7SafeBox.Right, b7SafeBox.Top, Math.Max(0, dodgeBoxR.Right - b7SafeBox.Right), b7SafeBox.Height);

            DrawB7LavaRegion(topLava);
            DrawB7LavaRegion(bottomLava);
            DrawB7LavaRegion(leftLava);
            DrawB7LavaRegion(rightLava);

            _spriteBatch.Draw(dodgeBoxInside, b7SafeBox, Color.White);
            _spriteBatch.Draw(dodgeBoxT, b7SafeBox, Color.OrangeRed);
        }
        void DrawB7LavaRegion(Rectangle region)
        {
            if (region.Width <= 0 || region.Height <= 0)
                return;
            _spriteBatch.Draw(barTexture, region, Color.DarkRed);
            float pulse = 0.65f + 0.25f * (float)Math.Sin(b7AttackElapsed * 6f);

            _spriteBatch.Draw(jogoDomainGround, region, Color.White * pulse);
        }
        Vector2 B8Direction(Vector2 position, Vector2 target)
        {
            Vector2 direction = target - position;
            if (direction.LengthSquared() > 0.001f)
                direction.Normalize();
            return direction;
        }
        Vector2 B8EdgePosition()
        {
            int side = random.Next(4);
            if (side == 0) 
                return new Vector2(dodgeBoxR.Left - 25, random.Next(dodgeBoxR.Top, dodgeBoxR.Bottom));
            if (side == 1) 
                return new Vector2(dodgeBoxR.Right + 25, random.Next(dodgeBoxR.Top, dodgeBoxR.Bottom));
            if (side == 2) 
                return new Vector2(random.Next(dodgeBoxR.Left, dodgeBoxR.Right), dodgeBoxR.Top - 25);
            return new Vector2(random.Next(dodgeBoxR.Left, dodgeBoxR.Right), dodgeBoxR.Bottom + 25);
        }
        void SpawnB8Curse(Texture2D texture, bool absorbed, Vector2 soulPosition)
        {
            Vector2 position = B8EdgePosition();
            b8Projectile.ProjectileType type = absorbed ? b8Projectile.ProjectileType.AbsorbedCurse : b8Projectile.ProjectileType.Curse;
            b8Projectiles.Add(new b8Projectile(type, position, B8Direction(position, soulPosition), texture, dodgeBoxR, 44, 44, absorbed ? 190f : 220f));
        }
        void SpawnB8Pillar()
        {
            int depth = random.Next(55, 115);
            int thickness = random.Next(42, 76);
            bool forward = random.Next(2) == 0;
            bool vertical = b8Gravity.Y != 0f;
            int width = vertical ? thickness : depth;
            int height = vertical ? depth : thickness;
            Vector2 position, direction;
            if (vertical)
            {
                position = new Vector2(forward ? dodgeBoxR.Left - width : dodgeBoxR.Right + width, b8Gravity.Y > 0 ? dodgeBoxR.Bottom - height / 2f : dodgeBoxR.Top + height / 2f);
                direction = new Vector2(forward ? 1 : -1, 0);
            }
            else
            {
                position = new Vector2(b8Gravity.X > 0 ? dodgeBoxR.Right - width / 2f : dodgeBoxR.Left + width / 2f, forward ? dodgeBoxR.Top - height : dodgeBoxR.Bottom + height);
                direction = new Vector2(0, forward ? 1 : -1);
            }
            float rotation = 0f;
            if (b8Gravity.Y > 0)
                rotation = 0f;
            else if (b8Gravity.Y < 0)
                rotation = MathHelper.Pi;
            else if (b8Gravity.X < 0)
                rotation = MathHelper.PiOver2;
            else if (b8Gravity.X > 0)
                rotation = -MathHelper.PiOver2;
            b8Projectiles.Add(new b8Projectile(b8Projectile.ProjectileType.Pillar, position, direction, b8GravityCurse, dodgeBoxR, width, height, 190f, rotation));
        }
        bool B8Grounded()
        {
            if (b8Gravity.Y > 0) 
                return b8SoulPosition.Y >= dodgeBoxR.Bottom - 20;
            if (b8Gravity.Y < 0) 
                return b8SoulPosition.Y <= dodgeBoxR.Top;
            if (b8Gravity.X > 0) 
                return b8SoulPosition.X >= dodgeBoxR.Right - 20;
            return b8SoulPosition.X <= dodgeBoxR.Left;
        }
        void UpdateB8Attacks(GameTime gameTime, float currentSpeed)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            Vector2 centre = new Vector2(dodgeBoxR.Center.X, dodgeBoxR.Center.Y);
            if (!b8Started)
            {
                b8Started = true;
                b8SoulPosition = centre - new Vector2(10, 10);
                if (b8Attack == B8Attack.gravity)
                    b8SoulPosition.Y = dodgeBoxR.Bottom - 20;
                if (b8Attack == B8Attack.uzumaki)
                {
                    b8Projectiles.Add(new b8Projectile(centre, uzumakiFrames, b8UzumakiBeam, dodgeBoxR));
                    for (int i = 0; i < 2; i++)
                        b8Projectiles.Add(new b8Projectile(b8Projectile.ProjectileType.GravityCircle, centre, new Vector2(i * MathHelper.Pi, 0), b8BlackHole, dodgeBoxR, 70, 70, 0f));
                }
            }
            b8Elapsed += dt;
            b8PillarTimer += dt;
            b8CurseTimer += dt;
            b8SpecialTimer += dt;
            b8ResidualTimer += dt;
            Vector2 soulPosition = b8SoulPosition + new Vector2(10, 10);
            Vector2 movement = GetMovement();
            if (b8Attack == B8Attack.gravity)
            {
                Vector2 gravity = b8GravityDirections[Math.Min(3, (int)(b8Elapsed / 4f))];
                if (gravity != b8Gravity)
                {
                    b8Gravity = gravity;
                    b8GravitySpeed = 0f;
                }
                bool grounded = B8Grounded();
                if (grounded && b8GravitySpeed > 0f) b8GravitySpeed = 0f;
                bool jump = (keyboardCurrent.IsKeyDown(Keys.Space) && keyboardOld.IsKeyUp(Keys.Space)) || (gamePadCurrent.Buttons.B == ButtonState.Pressed && gamePadOld.Buttons.B == ButtonState.Released);
                if (grounded && jump)
                    b8GravitySpeed = -520f;
                b8GravitySpeed += 950f * dt;
                Vector2 sideways = movement - b8Gravity * Vector2.Dot(movement, b8Gravity);
                b8SoulPosition += (sideways * currentSpeed + b8Gravity * b8GravitySpeed) * dt;
                if (b8PillarTimer >= 1.25f)
                {
                    SpawnB8Pillar();
                    b8PillarTimer = 0f;
                }
                if (b8CurseTimer >= 1.6f)
                {
                    SpawnB8Curse(b8Curse1, false, soulPosition);
                    b8CurseTimer = 0f;
                }
            }
            else
            {
                b8SoulPosition += movement * currentSpeed * dt;
                if (b8Attack == B8Attack.curses)
                {
                    if (b8CurseTimer >= 0.95f)
                    {
                        SpawnB8Curse(b8Curse2, false, soulPosition);
                        b8CurseTimer = 0f;
                    }
                    if (b8SpecialTimer >= 5f)
                    {
                        b8Projectiles.Add(new b8Projectile(b8CentipedeHead, b8CentipedeBody, dodgeBoxR, random.Next(2) == 0));
                        Vector2 hole = new Vector2(random.Next(dodgeBoxR.Left + 60, dodgeBoxR.Right - 60), random.Next(dodgeBoxR.Top + 45, dodgeBoxR.Bottom - 45));
                        b8Projectiles.Add(new b8Projectile(b8Projectile.ProjectileType.BlackHole, hole, Vector2.Zero, b8BlackHole, dodgeBoxR, 90, 90, 0f));
                        b8SpecialTimer = 0f;
                    }
                }
                else if (b8Elapsed < 7f && b8CurseTimer >= 0.65f)
                {
                    SpawnB8Curse(b8Curse1, true, soulPosition);
                    SpawnB8Curse(b8Curse2, true, soulPosition);
                    b8CurseTimer = 0f;
                }
            }

            List<b8Projectile> residuals = new List<b8Projectile>();
            Vector2 pull = Vector2.Zero;
            for (int i = b8Projectiles.Count - 1; i >= 0; i--)
            {
                b8Projectile projectile = b8Projectiles[i];
                projectile.Update(gameTime, b8SoulPosition + new Vector2(10, 10));
                if (projectile._isFinished)
                {
                    b8Projectiles.RemoveAt(i);
                    continue;
                }
                pull += projectile.Pull(b8SoulPosition + new Vector2(10, 10));
                if (projectile.IsFiring && b8ResidualTimer >= 0.16f)
                {
                    Vector2 direction = projectile.BeamDirection;
                    Vector2 perpendicular = new Vector2(-direction.Y, direction.X);
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Vector2 position = projectile._position + direction * 65f;
                        Vector2 residualDirection = B8Direction(Vector2.Zero, direction + perpendicular * j * 0.8f);
                        residuals.Add(new b8Projectile(b8Projectile.ProjectileType.Residual,
                            position, residualDirection, b8UzumakiResidual, dodgeBoxR, 25, 25, 280f));
                    }
                    b8ResidualTimer = 0f;
                }
            }
            b8SoulPosition += pull * dt;
            b8SoulPosition.X = MathHelper.Clamp(b8SoulPosition.X, dodgeBoxR.Left, dodgeBoxR.Right - 20);
            b8SoulPosition.Y = MathHelper.Clamp(b8SoulPosition.Y, dodgeBoxR.Top, dodgeBoxR.Bottom - 20);
            soulSpriteR.X = (int)b8SoulPosition.X;
            soulSpriteR.Y = (int)b8SoulPosition.Y;
            Rectangle soulHitbox = new Rectangle(soulSpriteR.X + 4, soulSpriteR.Y + 1, 12, 18);
            if (invincibilityTime > 0f)
                invincibilityTime -= dt;
            foreach (b8Projectile projectile in b8Projectiles)
            {
                if (projectile.Collides(soulHitbox) && invincibilityTime <= 0f)
                {
                    hitSound.Play();
                    TakeDamage(projectile.Damage);
                }
            }
            b8Projectiles.AddRange(residuals);
        }
        void ResetB5Attacks()
        {
            b5Projectiles.Clear();

            swarmTimer = 0f;
            slashTimer = 0f;
            swarmAngle = 0f;
        }
        void ResetB6Attacks()
        {
            b6Projectiles.Clear();
            b6AttackTimer = 1.2f;
            b6AttackInterval = 1.8f;
            b6Slowed = false;
            particleEngine.Enabled = false;
            mahitoParticleEngine.Enabled = false;
            particleTime = 0f;
        }
        void ResetB7Attacks()
        {
            b7Projectiles.Clear();
            b7AttackTimer = 0f;
            b7AttackElapsed = 0f;
            b7LavaDamageTimer = 0f;
            b7SafeBox = dodgeBoxR;
        }
        void ResetB7Battle()
        {
            ResetB7Attacks();

            b7Attack = B7Attack.emberInsect;
            b7DomainActive = false;
            b7DomainTransition = false;
            b7TransitionTimer = 0f;

            b7BurnDuration = 0f;
            b7BurnTickTimer = 0f;
            b7BurnTickInterval = 1f;

            b7LavaDamageTimer = 0f;
        }
        void ResetB8Attacks()
        {
            b8Projectiles.Clear();
            b8Elapsed = 0f;
            b8PillarTimer = 0.8f;
            b8CurseTimer = 0.7f;
            b8SpecialTimer = 4f;
            b8ResidualTimer = 0f;
            b8GravitySpeed = 0f;
            b8Gravity = Vector2.UnitY;
            b8Started = false;
        }
        void AddSkillandWeapons()
        {
            if (SelectPressed() && !rewardsAccepted)
            {
                if (skillRarity <= 55)
                {
                    if (obtainedSkill == 1 && !skillList.Contains("explodingFlesh"))
                        skillList.Add("explodingFlesh");
                    else if (obtainedSkill == 2 && !skillList.Contains("strawDoll"))
                        skillList.Add("strawDoll");
                    else if (obtainedSkill == 3 && !skillList.Contains("miracle"))
                        skillList.Add("miracle");
                }
                else if (skillRarity <= 80)
                {
                    if (obtainedSkill == 1 && !skillList.Contains("ice"))
                        skillList.Add("ice");
                    else if (obtainedSkill == 2 && !skillList.Contains("blood"))
                        skillList.Add("blood");
                    else if (obtainedSkill == 3 && !skillList.Contains("projection"))
                        skillList.Add("projection");
                    else if (obtainedSkill == 4 && !skillList.Contains("ratio"))
                        skillList.Add("ratio");
                }
                else if (skillRarity <= 95)
                {
                    if (obtainedSkill == 1 && !skillList.Contains("RCT"))
                        skillList.Add("RCT");
                    else if (obtainedSkill == 2 && !skillList.Contains("curseControl"))
                        skillList.Add("curseControl");
                    else if (obtainedSkill == 3 && !skillList.Contains("bugArmour"))
                        skillList.Add("bugArmour");
                    else if (obtainedSkill == 4 && !skillList.Contains("graniteBlast"))
                        skillList.Add("graniteBlast");
                }
                else if (skillRarity <= 100 && skillRarity > 95)
                {
                    if (obtainedSkill == 1 && !skillList.Contains("dismantle"))
                        skillList.Add("dismantle");
                    else if (obtainedSkill == 2 && !skillList.Contains("cleave"))
                        skillList.Add("cleave");
                    else if (obtainedSkill == 3 && !skillList.Contains("beastAmber"))
                        skillList.Add("beastAmber");
                    else if (obtainedSkill == 4 && !skillList.Contains("blue"))
                        skillList.Add("blue");
                    else if (obtainedSkill == 5 && !skillList.Contains("red"))
                        skillList.Add("red");
                }

                if (weaponRarity <= 55)
                {
                    if (obtainedWeapon == 1 && !weaponList.Contains("slaughterDemon"))
                        weaponList.Add("slaughterDemon");
                    else if (obtainedWeapon == 2 && !weaponList.Contains("handSword"))
                        weaponList.Add("handSword");
                    else if (obtainedWeapon == 3 && !weaponList.Contains("basicKatana"))
                        weaponList.Add("basicKatana");
                    else if (obtainedWeapon == 4 && !weaponList.Contains("cursedSpear"))
                        weaponList.Add("cursedSpear");
                }
                else if (weaponRarity <= 80)
                {
                    if (obtainedWeapon == 1 && !weaponList.Contains("ratioKnife"))
                        weaponList.Add("ratioKnife");
                    else if (obtainedWeapon == 2 && !weaponList.Contains("cursedSword"))
                        weaponList.Add("cursedSword");
                    else if (obtainedWeapon == 3 && !weaponList.Contains("mallet"))
                        weaponList.Add("mallet");
                }
                else if (weaponRarity <= 95)
                {
                    if (obtainedWeapon == 1 && !weaponList.Contains("dragonBone"))
                        weaponList.Add("dragonBone");
                    else if (obtainedWeapon == 2 && !weaponList.Contains("splitSoul"))
                        weaponList.Add("splitSoul");
                    else if (obtainedWeapon == 3 && !weaponList.Contains("festeringLife"))
                        weaponList.Add("festeringLife");
                }
                else if (weaponRarity <= 100)
                {
                    if (obtainedWeapon == 1 && !weaponList.Contains("playfulCloud"))
                        weaponList.Add("playfulCloud");
                    else if (obtainedWeapon == 2 && !weaponList.Contains("invertedSpear"))
                        weaponList.Add("invertedSpear");
                }
                if (skillList.Contains("dismantle") && skillList.Contains("cleave") && !skillList.Contains("fuga"))
                    skillList.Add("fuga");
                if (skillList.Contains("blue") && skillList.Contains("red") && !skillList.Contains("purple"))
                    skillList.Add("purple");
                rewardsAccepted = true;
            }
        }
        void DrawRewards()
        {
            _spriteBatch.Draw(dodgeBoxT, window, Color.White);
            if (skillRarity <= 55)
            {
                if (obtainedSkill == 1)
                {
                    if (skillList.Contains("explodingFlesh"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[0], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Exploding Flesh", skillSelectText, Color.White);
                    }
                }
                else if (obtainedSkill == 2)
                {
                    if (skillList.Contains("strawDoll"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[1], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Straw Doll", skillSelectText, Color.White);
                    }
                }
                else if (obtainedSkill == 3)
                {
                    if (skillList.Contains("miracle"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[2], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Miracle", skillSelectText, Color.White);
                    }
                }
            }
            else if (skillRarity <= 80 && skillRarity > 55)
            {
                if (obtainedSkill == 1)
                {
                    if (skillList.Contains("ice"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[3], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Ice", skillSelectText, Color.Blue);
                    }
                }
                else if (obtainedSkill == 2)
                {
                    if (skillList.Contains("blood"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[4], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Blood", skillSelectText, Color.Blue);
                    }
                }
                else if (obtainedSkill == 3)
                {
                    if (skillList.Contains("projection"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[5], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Projection", skillSelectText, Color.Blue);
                    }
                }
                else if (obtainedSkill == 4)
                {
                    if (skillList.Contains("ratio"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[6], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Ratio", skillSelectText, Color.Blue);
                    }
                }
            }
            else if (skillRarity <= 95 && skillRarity > 80)
            {
                if (obtainedSkill == 1)
                {
                    if (skillList.Contains("RCT"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[7], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "RCT", skillSelectText, Color.Purple);
                    }
                }
                else if (obtainedSkill == 2)
                {
                    if (skillList.Contains("curseControl"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[8], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Curse Control", skillSelectText, Color.Purple);
                    }
                }
                else if (obtainedSkill == 3)
                {
                    if (skillList.Contains("bugArmour"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[9], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Bug Armour", skillSelectText, Color.Purple);
                    }
                }
                else if (obtainedSkill == 4)
                {
                    if (skillList.Contains("graniteBlast"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[10], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Granite Blast", skillSelectText, Color.Purple);
                    }
                }
            }
            else if (skillRarity <= 100 && skillRarity > 95)
            {
                if (obtainedSkill == 1)
                {
                    if (skillList.Contains("dismantle"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[11], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Dismantle", skillSelectText, Color.Yellow);
                    }
                }
                else if (obtainedSkill == 2)
                {
                    if (skillList.Contains("cleave"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[12], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Cleave", skillSelectText, Color.Yellow);
                    }
                }
                else if (obtainedSkill == 3)
                {
                    if (skillList.Contains("beastAmber"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[13], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Beast Amber", skillSelectText, Color.Yellow);
                    }
                }
                else if (obtainedSkill == 4)
                {
                    if (skillList.Contains("blue"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[14], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Blue", skillSelectText, Color.Yellow);
                    }
                }
                else if (obtainedSkill == 5)
                {
                    if (skillList.Contains("red"))
                    {
                        _spriteBatch.Draw(emptyBox, skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this skill", new Vector2(skillSelectText.X - 100, skillSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(skillIcons[15], skillBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Red", skillSelectText, Color.Yellow);
                    }
                }
            }
            if (weaponRarity <= 55)
            {
                if (obtainedWeapon == 1)
                {
                    if (weaponList.Contains("slaughterDemon"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[0], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Slaughter Demon", weaponSelectText, Color.White);
                    }
                }
                else if (obtainedWeapon == 2)
                {
                    if (weaponList.Contains("handSword"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[1], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Hand Sword", weaponSelectText, Color.White);
                    }
                }
                else if (obtainedWeapon == 3)
                {
                    if (weaponList.Contains("basicKatana"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[2], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Basic Katana", weaponSelectText, Color.White);
                    }
                }
                else if (obtainedWeapon == 4)
                {
                    if (weaponList.Contains("cursedSpear"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[3], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Cursed Spear", weaponSelectText, Color.White);
                    }
                }
            }
            else if (weaponRarity <= 80 && weaponRarity > 55)
            {
                if (obtainedWeapon == 1)
                {
                    if (weaponList.Contains("ratioKnife"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[4], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Ratio Knife", weaponSelectText, Color.Blue);
                    }
                }
                else if (obtainedWeapon == 2)
                {
                    if (weaponList.Contains("cursedSword"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[5], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Cursed Sword", weaponSelectText, Color.Blue);
                    }
                }
                else if (obtainedWeapon == 3)
                {
                    if (weaponList.Contains("mallet"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[6], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Mallet", weaponSelectText, Color.Blue);
                    }
                }
            }
            else if (weaponRarity <= 95 && weaponRarity > 80)
            {
                if (obtainedWeapon == 1)
                {
                    if (weaponList.Contains("dragonBone"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[7], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Dragon Bone", weaponSelectText, Color.Purple);
                    }
                }
                else if (obtainedWeapon == 2)
                {
                    if (weaponList.Contains("splitSoul"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[8], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Split Soul", weaponSelectText, Color.Purple);
                    }
                }
                else if (obtainedWeapon == 3)
                {
                    if (weaponList.Contains("festeringLife"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[9], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Festering Life", weaponSelectText, Color.Purple);
                    }
                }
            }
            else if (weaponRarity <= 100 && weaponRarity > 95)
            {
                if (obtainedWeapon == 1)
                {
                    if (weaponList.Contains("playfulCloud"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[10], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Playful Cloud", weaponSelectText, Color.Yellow);
                    }
                }
                else if (obtainedWeapon == 2)
                {
                    if (weaponList.Contains("invertedSpear"))
                    {
                        _spriteBatch.Draw(emptyBox, weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "You already have this weapon", new Vector2(weaponSelectText.X - 100, weaponSelectText.Y), Color.White);
                    }
                    else
                    {
                        _spriteBatch.Draw(weaponIcons[11], weaponBox, Color.White);
                        _spriteBatch.DrawString(titleFont, "Inverted Spear", weaponSelectText, Color.Yellow);
                    }
                }
            }
        }
        void GenerateRewards()
        {
            skillRarity = randomSkill.Next(1, 101);
            weaponRarity = randomWeapon.Next(1, 101);

            if (skillRarity <= 55)
                obtainedSkill = randomSkill.Next(1, 4);
            else if (skillRarity <= 80)
                obtainedSkill = randomSkill.Next(1, 5);
            else if (skillRarity <= 95)
                obtainedSkill = randomSkill.Next(1, 5);
            else if (skillRarity <= 100 && skillRarity > 95)
                obtainedSkill = randomSkill.Next(1, 6);

            if (weaponRarity <= 55)
                obtainedWeapon = randomWeapon.Next(1, 5);
            else if (weaponRarity <= 80)
                obtainedWeapon = randomWeapon.Next(1, 4);
            else if (weaponRarity <= 95)
                obtainedWeapon = randomWeapon.Next(1, 4);
            else if (weaponRarity <= 100)
                obtainedWeapon = randomWeapon.Next(1, 3);
            rewardsGenerated = true;
        }
        void MoveInMenu()
        {
            if (stageSelecting && DownPressed())
            {
                stageSelecting = false;
                skillSelecting = true;
            }
            else if (skillSelecting && DownPressed())
            {
                skillSelecting = false;
                weaponSelecting = true;
            }
            else if (skillSelecting && UpPressed())
            {
                stageSelecting = true;
                skillSelecting = false;
            }
            else if (weaponSelecting && UpPressed())
            {
                weaponSelecting = false;
                skillSelecting = true;
            }
        }
        void MoveStagesSelection()
        {
            if (stage1Selecting && DownPressed())
            {
                stage1Selecting = false;
                stage2Selecting = true;
            }
            else if (stage2Selecting && DownPressed() && stage3Unlock)
            {
                stage2Selecting = false;
                stage3Selecting = true;
            }
            else if (stage3Selecting && DownPressed() && stage4Unlock)
            {
                stage3Selecting = false;
                stage4Selecting = true;
            }
            else if (stage4Selecting && DownPressed() && stage5Unlock)
            {
                stage4Selecting = false;
                stage5Selecting = true;
            }
            else if (stage5Selecting && UpPressed() && stage4Unlock)
            {
                stage5Selecting = false;
                stage4Selecting = true;
            }
            else if (stage4Selecting && UpPressed() && stage3Unlock)
            {
                stage4Selecting = false;
                stage3Selecting = true;
            }
            else if (stage3Selecting && UpPressed())
            {
                stage3Selecting = false;
                stage2Selecting = true;
            }
            else if (stage2Selecting && UpPressed())
            {
                stage2Selecting = false;
                stage1Selecting = true;
            }
            else if (stage1Selecting && RightPressed() && stage6Unlock)
            {
                stage1Selecting = false;
                stage6Selecting = true;
            }
            else if (stage2Selecting && RightPressed() && stage7Unlock)
            {
                stage2Selecting = false;
                stage7Selecting = true;
            }
            else if (stage3Selecting && RightPressed() && stage8Unlock)
            {
                stage3Selecting = false;
                stage8Selecting = true;
            }
            else if (stage4Selecting && RightPressed() && stage9Unlock)
            {
                stage4Selecting = false;
                stage9Selecting = true;
            }
            else if (stage5Selecting && RightPressed() && stage10Unlock)
            {
                stage5Selecting = false;
                stage10Selecting = true;
            }
            else if (stage6Selecting && LeftPressed())
            {
                stage6Selecting = false;
                stage1Selecting = true;
            }
            else if (stage7Selecting && LeftPressed())
            {
                stage7Selecting = false;
                stage2Selecting = true;
            }
            else if (stage8Selecting && LeftPressed() && stage3Unlock)
            {
                stage8Selecting = false;
                stage3Selecting = true;
            }
            else if (stage9Selecting && LeftPressed() && stage4Unlock)
            {
                stage9Selecting = false;
                stage4Selecting = true;
            }
            else if (stage10Selecting && LeftPressed() && stage5Unlock)
            {
                stage10Selecting = false;
                stage5Selecting = true;
            }
            else if (stage6Selecting && DownPressed() && stage7Unlock)
            {
                stage6Selecting = false;
                stage7Selecting = true;
            }
            else if (stage7Selecting && DownPressed() && stage8Unlock)
            {
                stage7Selecting = false;
                stage8Selecting = true;
            }
            else if (stage8Selecting && DownPressed() && stage9Unlock)
            {
                stage8Selecting = false;
                stage9Selecting = true;
            }
            else if (stage9Selecting && DownPressed() && stage10Unlock)
            {
                stage9Selecting = false;
                stage10Selecting = true;
            }
            else if (stage10Selecting && UpPressed() && stage9Unlock)
            {
                stage10Selecting = false;
                stage9Selecting = true;
            }
            else if (stage9Selecting && UpPressed() && stage8Unlock)
            {
                stage9Selecting = false;
                stage8Selecting = true;
            }
            else if (stage8Selecting && UpPressed() && stage7Unlock)
            {
                stage8Selecting = false;
                stage7Selecting = true;
            }
            else if (stage7Selecting && UpPressed() && stage6Unlock)
            {
                stage7Selecting = false;
                stage6Selecting = true;
            }
            else if (stage6Selecting && UpPressed() && stage5Unlock)
            {
                stage6Selecting = false;
                stage5Selecting = true;
            }
        }
        void MoveSkipSelection()
        {
            int row = skipStageIndex % 5;
            int column = skipStageIndex / 5;

            if (RightPressed())
                column = 1;

            else if (LeftPressed())
                column = 0;

            else if (DownPressed())
                row = Math.Min(4, row + 1);

            else if (UpPressed())
                row = Math.Max(0, row - 1);

            skipStageIndex = column * 5 + row;
        }
        void StartSkipBattle(int index)
        {
            if (index < 0)
                return;

            ResetGameProgress();
            skipBattleActive = true;

            equippedSkills.Add("cleave");
            equippedSkills.Add("RCT");
            equippedSkills.Add("fuga");
            selectedWeapon = "invertedSpear";

            charHealthMax = 50 * (index + 1);
            charCEMax = 300;

            charHealth = charHealthMax;
            charCE = charCEMax;
            CERegen = 60;

            battle = (Battle)index;
            enemyHealthMax = 100 * (index + 1);
            enemyHealth = enemyHealthMax;

            dodgePhase = true;
            dodgeTime = 15f;

            MediaPlayer.Stop();
            screen = Screen.Battle;
        }
        void ResetGameProgress()
        {
            skipBattleActive = false;

            battle = Battle.b1;

            charHealthMax = 50;
            charCEMax = 100;
            enemyHealthMax = 100;

            charHealth = charHealthMax;
            charCE = charCEMax;
            enemyHealth = enemyHealthMax;

            skillList.Clear();
            weaponList.Clear();
            equippedSkills.Clear();
            selectedWeapon = "";

            stage2Unlock = false;
            stage3Unlock = false;
            stage4Unlock = false;
            stage5Unlock = false;
            stage6Unlock = false;
            stage7Unlock = false;
            stage8Unlock = false;
            stage9Unlock = false;
            stage10Unlock = false;

            skillMenuIndex = 0;
            weaponMenuIndex = 0;
            battleSkillIndex = 0;
            choosingBattleSkill = false;

            punchSelectingB = true;
            skillSelectingB = false;
            weaponSelectingB = false;

            showStagesMenu = false;
            showSkillMenu = false;
            showWeaponMenu = false;

            stageSelecting = true;
            skillSelecting = false;
            weaponSelecting = false;

            stage1Selecting = stage2Selecting =
            stage3Selecting = stage4Selecting =
            stage5Selecting = stage6Selecting =
            stage7Selecting = stage8Selecting =
            stage9Selecting = stage10Selecting = false;

            rewardsGenerated = false;
            rewardsAccepted = false;

            obtainedSkill = 0;
            obtainedWeapon = 0;
            skillRarity = 0;
            weaponRarity = 0;

            b1Projectiles.Clear();
            b2Projectiles.Clear();
            b3Projectiles.Clear();
            b4Projectiles.Clear();
            ResetB5Attacks();
            ResetB6Attacks();
            ResetB7Attacks();
            ResetB7Battle();
            ResetB8Attacks();
            b8Attack = B8Attack.gravity;

            b2AttackTime = 0f;
            b2AttackAngle = 0f;

            b3AttackTimer = 0f;
            b3PoisonDamageTimer = 0f;
            b3WingKingNext = true;

            piercingBloodTimer = 0f;
            piercingBloodInterval = 1.1f;

            supernovaTimer = 0f;
            supernovaInterval = 0.28f;

            dodgePhase = true;
            dodgeTime = 15f;
            projectileTime = 0f;
            invincibilityTime = 0f;

            titleTime = 0f;
            titleO = 0f;
            openingText = new Vector2(50, 950);

            soulSpriteR.X = dodgeBoxR.Center.X - soulSpriteR.Width / 2;
            soulSpriteR.Y = dodgeBoxR.Center.Y - soulSpriteR.Height / 2;

            shakeTimer = 0f;
            shakeDuration = 0f;
            shakeIntensity = 0f;
            shakeOffset = Vector2.Zero;
            scrollPosition = 0f;

            particleTime = 0f;
            particleEngine.Enabled = false;

            playerAttack.Reset();
            ResetBattleEffects();

            MediaPlayer.Stop();
        }
        int GetWeaponIconIndex(string weapon)
        {
            switch (weapon)
            {
                case "slaughterDemon": return 0;
                case "handSword": return 1;
                case "basicKatana": return 2;
                case "cursedSpear": return 3;
                case "ratioKnife": return 4;
                case "cursedSword": return 5;
                case "mallet": return 6;
                case "dragonBone": return 7;
                case "splitSoul": return 8;
                case "festeringLife": return 9;
                case "playfulCloud": return 10;
                case "invertedSpear": return 11;

                default: return -1;
            }
        }
        string GetWeaponName(string weapon)
        {
            switch (weapon)
            {
                case "slaughterDemon": return "Slaughter Demon";
                case "handSword": return "Hand Sword";
                case "basicKatana": return "Basic Katana";
                case "cursedSpear": return "Cursed Spear";
                case "ratioKnife": return "Ratio Knife";
                case "cursedSword": return "Cursed Sword";
                case "mallet": return "Mallet";
                case "dragonBone": return "Dragon Bone";
                case "splitSoul": return "Split Soul";
                case "festeringLife": return "Festering Life";
                case "playfulCloud": return "Playful Cloud";
                case "invertedSpear": return "Inverted Spear";

                default: return "Unknown Weapon";
            }
        }
        void DrawWeaponMenu()
        {
            _spriteBatch.Draw(emptyBox, new Rectangle(400, 40, 1050, 820), Color.White);
            _spriteBatch.DrawString(titleFont, "WEAPON SELECTION", new Vector2(700, 70), Color.White);

            if (weaponList.Count == 0)
            {
                _spriteBatch.DrawString(titleFont, "You haven't obtained any weapons!", new Vector2(650, 400), Color.White);
                return;
            }

            for (int i = 0; i < weaponList.Count; i++)
            {
                string weapon = weaponList[i];
                string rarity = GetWeaponRarity(weapon);
                Color rarityColor = GetRarityColor(rarity);

                int x = 500 + (i % 4 * 230);
                int y = 150 + (i / 4 * 210);

                Rectangle weaponR = new Rectangle(x, y, 200, 190);

                if (i == weaponMenuIndex)
                    _spriteBatch.Draw(emptyBox, weaponR, Color.Yellow);
                else
                    _spriteBatch.Draw(emptyBox, weaponR, rarityColor);

                int iconIndex = GetWeaponIconIndex(weapon);
                if (iconIndex != -1)
                    _spriteBatch.Draw(weaponIcons[iconIndex], new Rectangle(x + 30, y + 5, 140, 85), Color.White);

                _spriteBatch.DrawString(stagesFont, GetWeaponName(weapon), new Vector2(x + 10, y + 90), Color.White);
                _spriteBatch.DrawString(stagesFont, rarity.ToUpper(), new Vector2(x + 10, y + 113), rarityColor);
                _spriteBatch.DrawString(stagesFont, "DMG: " + GetWeaponDamage(weapon), new Vector2(x + 10, y + 136), Color.IndianRed);

                if (selectedWeapon == weapon)
                    _spriteBatch.DrawString(stagesFont, "EQUIPPED", new Vector2(x + 10, y + 159), Color.LimeGreen);
            }
            _spriteBatch.DrawString(stagesFont, "A/Enter - Equip/Unequip     B/Backspace - Back", new Vector2(700, 850), Color.White);
        }
        int GetWeaponDamage(string weapon)
        {
            switch (weapon)
            {
                case "slaughterDemon": return 25;
                case "handSword": return 30;
                case "basicKatana": return 35;
                case "cursedSpear": return 40;
                case "ratioKnife": return 65;
                case "cursedSword": return 70;
                case "mallet": return 60;
                case "dragonBone": return 95;
                case "splitSoul": return 100;
                case "festeringLife": return 105;
                case "playfulCloud": return 125;
                case "invertedSpear": return 140;

                default: return 0;
            }
        }
        int GetSkillIconIndex(string skill)
        {
            switch (skill)
            {
                case "explodingFlesh": return 0;
                case "strawDoll": return 1;
                case "miracle": return 2;
                case "ice": return 3;
                case "blood": return 4;
                case "projection": return 5;
                case "ratio": return 6;
                case "RCT": return 7;
                case "curseControl": return 8;
                case "bugArmour": return 9;
                case "graniteBlast": return 10;
                case "dismantle": return 11;
                case "cleave": return 12;
                case "beastAmber": return 13;
                case "blue": return 14;
                case "red": return 15;
                case "fuga": return 16;
                case "purple": return 17;

                default: return -1;
            }
        }
        string GetSkillName(string skill)
        {
            switch (skill)
            {
                case "explodingFlesh": return "Exploding Flesh";
                case "strawDoll": return "Straw Doll";
                case "miracle": return "Miracle";
                case "ice": return "Ice";
                case "blood": return "Blood";
                case "projection": return "Projection";
                case "ratio": return "Ratio";
                case "RCT": return "RCT";
                case "curseControl": return "Curse Control";
                case "bugArmour": return "Bug Armour";
                case "graniteBlast": return "Granite Blast";
                case "dismantle": return "Dismantle";
                case "cleave": return "Cleave";
                case "beastAmber": return "Beast Amber";
                case "blue": return "Blue";
                case "red": return "Red";
                case "fuga": return "Fuga";
                case "purple": return "Purple";

                default: return "Unknown Skill";
            }
        }
        void DrawSkillMenu()
        {
            _spriteBatch.Draw(emptyBox, new Rectangle(400, 40, 1050, 820), Color.White);
            _spriteBatch.DrawString(titleFont, "SKILL SELECTION", new Vector2(700, 70), Color.White);
            _spriteBatch.DrawString(stagesFont, "Equipped: " + equippedSkills.Count + "/3", new Vector2(800, 130), Color.White);

            if (skillList.Count == 0)
            {
                _spriteBatch.DrawString(titleFont, "You haven't obtained any skills!", new Vector2(600, 400), Color.White);
                return;
            }

            for (int i = 0; i < skillList.Count; i++)
            {
                string skill = skillList[i];
                string rarity = GetSkillRarity(skill);
                Color rarityColor = GetRarityColor(rarity);

                int x = 500 + (i % 4 * 230);
                int y = 170 + (i / 4 * 130);
                Rectangle skillR = new Rectangle(x, y, 200, 125);

                if (i == skillMenuIndex)
                    _spriteBatch.Draw(emptyBox, skillR, Color.Yellow);
                else
                    _spriteBatch.Draw(emptyBox, skillR, rarityColor);

                int iconIndex = GetSkillIconIndex(skill);
                if (iconIndex != -1)
                    _spriteBatch.Draw(skillIcons[iconIndex], new Rectangle(x + 140, y + 35, 50, 50), Color.White);

                _spriteBatch.DrawString(stagesFont, GetSkillName(skill), new Vector2(x + 8, y + 5), Color.White);
                _spriteBatch.DrawString(stagesFont, rarity.ToUpper(), new Vector2(x + 8, y + 28), rarityColor);
                _spriteBatch.DrawString(stagesFont, GetSkillStat(skill), new Vector2(x + 8, y + 50), GetSkillDamage(skill) > 0 ? Color.IndianRed : Color.LightGreen);

                int cost = playerAttack.GetCursedEnergyCost(skill);
                _spriteBatch.DrawString(stagesFont, cost == int.MaxValue ? "Unavailable" : "CE: " + cost, new Vector2(x + 8, y + 72), Color.Cyan);

                if (equippedSkills.Contains(skill))
                {
                    _spriteBatch.DrawString(stagesFont, "EQUIPPED", new Vector2(x + 8, y + 94), Color.LimeGreen);
                }
            }
            _spriteBatch.DrawString(stagesFont, "A/Enter - Equip/Unequip     B/Backspace - Back", new Vector2(700, 850), Color.White);
        }
        int GetSkillDamage(string skill)
        {
            switch (skill)
            {
                case "explodingFlesh": return 65;
                case "strawDoll": return 70;
                case "miracle": return 0;
                case "ice": return 90;
                case "blood": return 95;
                case "projection": return 0;
                case "ratio": return 100;
                case "RCT": return 0;
                case "curseControl": return 130;
                case "bugArmour": return 0;
                case "graniteBlast": return 135;
                case "dismantle": return 190;
                case "cleave": return 200;
                case "beastAmber": return 185;
                case "blue": return 190;
                case "red": return 200;
                case "fuga": return 500;
                case "purple": return 525;

                default: return 0;
            }
        }
        private void DrawBattleSkillSelector()
        {
            if (!choosingBattleSkill || equippedSkills.Count == 0)
                return;
            _spriteBatch.Draw(barTexture, new Rectangle(420, 410, 650, 225), Color.Black * 0.9f);
            _spriteBatch.DrawString(stagesFont, "CHOOSE SKILL", new Vector2(490, 425), Color.White);

            for (int i = 0; i < equippedSkills.Count; i++)
            {
                string skill = equippedSkills[i];
                int cost = playerAttack.GetCursedEnergyCost(skill);

                bool available = cost != int.MaxValue;
                bool canAfford = available && charCE >= cost;
                Color color = Color.White;
                if (!canAfford)
                    color = Color.Gray;
                else if (i == battleSkillIndex)
                    color = Color.Yellow;

                string prefix = i == battleSkillIndex ? "> " : "  ";
                string costText = available ? " [" + GetSkillStat(skill) + " | " + cost + " CE]" : " [Unavailable]";
                _spriteBatch.DrawString(stagesFont, prefix + GetSkillName(skill) + costText, new Vector2(450, 465 + i * 43), color);
            }
            _spriteBatch.DrawString(stagesFont, "B: Use   A: Cancel", new Vector2(780, 575), Color.White);
        }
        private List<Texture2D> LoadAttackFrames(string folder, string prefix, int frameCount)
        {
            List<Texture2D> frames = new List<Texture2D>();

            for (int i = 1; i <= frameCount; i++)
            {
                string path = folder + "/" + prefix + i;
                try
                {
                    frames.Add(Content.Load<Texture2D>(path));
                }
                catch (Microsoft.Xna.Framework.Content.ContentLoadException ex)
                {
                    System.Diagnostics.Debug.WriteLine("FAILED TO LOAD: " + path);
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                    throw;
                }
            }
            return frames;
        }
        private void PlaySkillSound(string skill)
        {
            string[] skillNames = { "explodingFlesh", "strawDoll", "miracle", "ice", "blood", "projection", "ratio", "RCT", "curseControl", "bugArmour", "graniteBlast", "dismantle", "cleave", "beastAmber", "blue", "red", "fuga", "purple" };
            int index = Array.IndexOf(skillNames, skill);
            if (index >= 0 && index < skillSounds.Count)
                skillSounds[index].Play();
        }
        private void RegisterSkills()
        {
            TryRegisterSkill("explodingFlesh", 7, 65, 25);
            TryRegisterSkill("strawDoll", 6, 70, 26);
            TryRegisterSkill("miracle", 6, 0, 30, charAttack.EffectType.Miracle);
            TryRegisterSkill("ice", 6, 90, 50);
            TryRegisterSkill("blood", 8, 95, 55);
            TryRegisterSkill("projection", 9, 0, 40, charAttack.EffectType.Speed);
            TryRegisterSkill("ratio", 8, 100, 60);
            TryRegisterSkill("RCT", 9, 0, 75, charAttack.EffectType.Heal);
            TryRegisterSkill("curseControl", 8, 130, 85);
            TryRegisterSkill("bugArmour", 9, 0, 55, charAttack.EffectType.Defence);
            TryRegisterSkill("graniteBlast", 8, 135, 90);
            TryRegisterSkill("dismantle", 8, 190, 110);
            TryRegisterSkill("cleave", 8, 200, 115);
            TryRegisterSkill("beastAmber", 8, 185, 105);
            TryRegisterSkill("blue", 9, 190, 120);
            TryRegisterSkill("red", 9, 200, 130);
            TryRegisterSkill("fuga", 9, 500, 250);
            TryRegisterSkill("purple", 9, 525, 300);
        }
        private void TryRegisterSkill(string name, int frames, int damage, int cursedEnergyCost, charAttack.EffectType effect = charAttack.EffectType.None)
        {
            try
            {
                playerAttack.AddAttack(name, LoadAttackFrames("Skills", name, frames), damage, 0.12f, effect, cursedEnergyCost);
            }
            catch (Microsoft.Xna.Framework.Content.ContentLoadException)
            {
                System.Diagnostics.Debug.WriteLine("Missing skill animation: " + name);
            }
        }
        string GetWeaponRarity(string weapon)
        {
            int index = GetWeaponIconIndex(weapon);

            if (index < 0) return "Unknown";
            if (index <= 3) return "Common";
            if (index <= 6) return "Rare";
            if (index <= 9) return "Epic";

            return "Legendary";
        }
        string GetSkillRarity(string skill)
        {
            int index = GetSkillIconIndex(skill);

            if (index < 0) return "Unknown";
            if (index <= 2) return "Common";
            if (index <= 6) return "Rare";
            if (index <= 10) return "Epic";
            if (index <= 15) return "Legendary";

            return "Mythic";
        }
        Color GetRarityColor(string rarity)
        {
            switch (rarity)
            {
                case "Common": return Color.White;
                case "Rare": return Color.CornflowerBlue;
                case "Epic": return Color.MediumPurple;
                case "Legendary": return Color.Gold;
                case "Mythic": return Color.Red;

                default: return Color.Gray;
            }
        }
        string GetSkillStat(string skill)
        {
            switch (skill)
            {
                case "miracle": return "Survive 1 HP";
                case "projection": return "Speed +50%";
                case "RCT": return "Heal: 100 HP";
                case "bugArmour": return "Defence Boost";

                default: return "DMG: " + GetSkillDamage(skill);
            }
        }
        private void EndTurn()
        {
            if (speedBoostTurns > 0)
                speedBoostTurns--;
            if (defenceBoostTurns > 0)
                defenceBoostTurns--;
            if (miracleTurns > 0)
                miracleTurns--;
            charCE = Math.Min(charCEMax, charCE + CERegen);
        }
        private void TakeDamage(int damage, bool grantInvincibility = true)
        {
            if (damage <= 0 || charHealth <= 0)
                return;
            if (defenceBoostTurns > 0)
                damage = (int)Math.Ceiling(damage * 0.5f);
            if (miracleTurns > 0 && charHealth - damage <= 0)
            {
                charHealth = 1;
                miracleTurns = 0;
                invincibilityTime = 2f;

                return;
            }
            charHealth = Math.Max(0, charHealth - damage);
            if (grantInvincibility)
                invincibilityTime = 1f;
        }
        private void ResetBattleEffects()
        {
            charCE = charCEMax;

            speedBoostTurns = 0;
            defenceBoostTurns = 0;
            miracleTurns = 0;

            invincibilityTime = 0f;
            ResetB7Battle();
            ResetB8Attacks();
            b8Attack = B8Attack.gravity;
            scrollPosition = 0f;
        }
        private void DrawCursedEnergy()
        {
            _spriteBatch.Draw(barTexture, charCEBarR, Color.DarkBlue);
            int ceWidth = (int)(charCEBarR.Width * ((float)charCE / charCEMax));
            if (ceWidth > 0)
                _spriteBatch.Draw(barTexture, new Rectangle(charCEBarR.X, charCEBarR.Y, ceWidth, charCEBarR.Height), Color.CornflowerBlue);
            _spriteBatch.Draw(charCEBarT, charCEBarR, Color.White);
            _spriteBatch.DrawString(stagesFont, "CE: " + charCE + "/" + charCEMax, new Vector2(1050, 765), Color.White);
        }
        private void DrawActiveEffects()
        {
            int y = 100;
            if (speedBoostTurns > 0)
            {
                _spriteBatch.DrawString(stagesFont, "Speed: " + speedBoostTurns + " turns", new Vector2(50, y), Color.Cyan);
                y += 40;
            }
            if (defenceBoostTurns > 0)
            {
                _spriteBatch.DrawString(stagesFont, "Defence: " + defenceBoostTurns + " turns", new Vector2(50, y), Color.Orange);
                y += 40;
            }
            if (miracleTurns > 0)
            {
                _spriteBatch.DrawString(stagesFont, "Miracle: " + miracleTurns + " turns", new Vector2(50, y), Color.Violet);
                y += 40;
            }
            if (battle == Battle.b7 && b7BurnDuration > 0f)
            {
                int damagePerTick = b7DomainActive ? 3 : 2;
                _spriteBatch.DrawString(stagesFont, "BURNING", new Vector2(50, y), Color.OrangeRed);
                y += 40;
                _spriteBatch.DrawString(stagesFont, "-" + damagePerTick + "HP/sec", new Vector2(50, y), Color.Orange);
                y += 40;
                _spriteBatch.DrawString(stagesFont, b7BurnDuration.ToString("0.0") + "s", new Vector2(50, y), Color.Yellow);
            }
        }
        private void StartScreenShake(float duration, float intensity)
        {
            shakeTimer = duration;
            shakeDuration = duration;
            shakeIntensity = intensity;
        }
        private void UpdateScreenShake(GameTime gameTime)
        {
            if (shakeTimer > 0f)
            {
                shakeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                float strength = shakeIntensity * Math.Max(0f, shakeTimer / shakeDuration);
                shakeOffset = new Vector2(((float)shakeRandom.NextDouble() * 2f - 1f) * strength, ((float)shakeRandom.NextDouble() * 2f - 1f) * strength);
            }
            else
                shakeOffset = Vector2.Zero;
        }
        bool SelectPressed()
        {
            return (gamePadCurrent.Buttons.B == ButtonState.Pressed && gamePadOld.Buttons.B == ButtonState.Released) || (keyboardCurrent.IsKeyDown(Keys.Enter) && keyboardOld.IsKeyUp(Keys.Enter));
        }
        bool BackPressed()
        {
            return (gamePadCurrent.Buttons.A == ButtonState.Pressed && gamePadOld.Buttons.A == ButtonState.Released) || (keyboardCurrent.IsKeyDown(Keys.Back) && keyboardOld.IsKeyUp(Keys.Back));
        }
        bool StartPressed()
        {
            return (gamePadCurrent.Buttons.BigButton == ButtonState.Pressed && gamePadOld.Buttons.BigButton == ButtonState.Released) || (keyboardCurrent.IsKeyDown(Keys.Space) && keyboardOld.IsKeyUp(Keys.Space));
        }
        bool PausePressed()
        {
            return (gamePadCurrent.Triggers.Left > 0.5f && gamePadOld.Triggers.Left <= 0.5f) || (keyboardCurrent.IsKeyDown(Keys.Escape) && keyboardOld.IsKeyUp(Keys.Escape));
        }
        bool SkipPressed()
        {
            return (gamePadCurrent.Buttons.LeftShoulder == ButtonState.Pressed && gamePadOld.Buttons.LeftShoulder == ButtonState.Released) || (keyboardCurrent.IsKeyDown(Keys.Tab) && keyboardOld.IsKeyUp(Keys.Tab));
        }
        bool UpPressed()
        {
            return (gamePadCurrent.ThumbSticks.Left.Y > 0.5f && gamePadOld.ThumbSticks.Left.Y <= 0.5f) || (keyboardCurrent.IsKeyDown(Keys.W) && keyboardOld.IsKeyUp(Keys.W)) || (keyboardCurrent.IsKeyDown(Keys.Up) && keyboardOld.IsKeyUp(Keys.Up));
        }
        bool DownPressed()
        {
            return (gamePadCurrent.ThumbSticks.Left.Y < -0.5f && gamePadOld.ThumbSticks.Left.Y >= -0.5f) || (keyboardCurrent.IsKeyDown(Keys.S) && keyboardOld.IsKeyUp(Keys.S)) || (keyboardCurrent.IsKeyDown(Keys.Down) && keyboardOld.IsKeyUp(Keys.Down));
        }
        bool LeftPressed()
        {
            return (gamePadCurrent.ThumbSticks.Left.X < -0.5f && gamePadOld.ThumbSticks.Left.X >= -0.5f) || (keyboardCurrent.IsKeyDown(Keys.A) && keyboardOld.IsKeyUp(Keys.A)) || (keyboardCurrent.IsKeyDown(Keys.Left) && keyboardOld.IsKeyUp(Keys.Left));
        }
        bool RightPressed()
        {
            return (gamePadCurrent.ThumbSticks.Left.X > 0.5f && gamePadOld.ThumbSticks.Left.X <= 0.5f) || (keyboardCurrent.IsKeyDown(Keys.D) && keyboardOld.IsKeyUp(Keys.D)) || (keyboardCurrent.IsKeyDown(Keys.Right) && keyboardOld.IsKeyUp(Keys.Right));
        }
        Vector2 GetMovement()
        {
            Vector2 movement = gamePadCurrent.ThumbSticks.Left;
            movement.Y *= -1;

            if (keyboardCurrent.IsKeyDown(Keys.W) || keyboardCurrent.IsKeyDown(Keys.Up))
                movement.Y -= 1;
            if (keyboardCurrent.IsKeyDown(Keys.S) || keyboardCurrent.IsKeyDown(Keys.Down))
                movement.Y += 1;
            if (keyboardCurrent.IsKeyDown(Keys.A) || keyboardCurrent.IsKeyDown(Keys.Left))
                movement.X -= 1;
            if (keyboardCurrent.IsKeyDown(Keys.D) || keyboardCurrent.IsKeyDown(Keys.Right))
                movement.X += 1;
            if (movement.LengthSquared() > 1f)
                movement.Normalize();

            return movement;
        }
        void Scrollb10Bg(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            scrollPosition += scrollSpeed * dt;
            scrollPosition %= window.Width;
        }
        void Drawb10Bg()
        {
            int x = (int)scrollPosition;

            _spriteBatch.Draw(backgrounds[11], new Rectangle(-x, 0, window.Width, window.Height / 2 + 60), Color.White);
            _spriteBatch.Draw(backgrounds[11], new Rectangle(window.Width - x, 0, window.Width, window.Height / 2 + 60), Color.White);
        }
    }
}