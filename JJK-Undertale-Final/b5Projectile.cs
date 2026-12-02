using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace JJK_Undertale_Final
{
    public class b5Projectile
    {
        public enum AttackType { Swarm, Slash }
        public AttackType _type;
        public Vector2 _position;
        public bool _isFinished;
        public int Damage = 12;

        Texture2D roachTexture, slashTexture, eggTexture, warningTexture;
        Rectangle dodgeBox;
        float timer = 0f;
        float rotation;
        bool released = false;
        Vector2 slashStart, slashEnd;
        float slashLength;
        List<Vector2> eggs = new List<Vector2>();
        List<Cockroach> roaches = new List<Cockroach>();

        class Cockroach
        {
            public Vector2 position, start, direction;
            public float angle, delay, speed;
            public bool incoming;
        }

        public b5Projectile(Vector2 position, float angle, Texture2D roachTexture, Rectangle dodgeBox)
        {
            _type = AttackType.Swarm;
            _position = position;
            rotation = angle;
            this.roachTexture = roachTexture;
            this.dodgeBox = dodgeBox;
            CreateSwarm();
        }

        public b5Projectile(Vector2 position, float angle, Texture2D slashTexture,
            Texture2D eggTexture, Texture2D roachTexture, Texture2D warningTexture, Rectangle dodgeBox)
        {
            _type = AttackType.Slash;
            _position = position;
            rotation = angle;
            this.slashTexture = slashTexture;
            this.eggTexture = eggTexture;
            this.roachTexture = roachTexture;
            this.warningTexture = warningTexture;
            this.dodgeBox = dodgeBox;
            CreateSlash();
        }

        Vector2 GetDirection(float angle)
        {
            return new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        void CreateSwarm()
        {
            Vector2 direction = GetDirection(rotation);
            Vector2 sideways = GetDirection(rotation + MathHelper.PiOver2);
            Vector2 center = new Vector2(dodgeBox.Center.X, dodgeBox.Center.Y);
            float distance = Math.Max(dodgeBox.Width, dodgeBox.Height) + 60;

            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 15; i++)
                {
                    Cockroach roach = new Cockroach();
                    roach.start = center + direction * distance * side
                        + sideways * (i % 5 - 2) * 25;
                    roach.position = roach.start;
                    roach.delay = (i / 5) * 0.12f + (i % 5) * 0.025f;
                    roach.incoming = true;
                    roaches.Add(roach);
                }
            }
        }

        Vector2 FindWall(Vector2 direction)
        {
            float distance = float.MaxValue;
            if (direction.X > 0.0001f)
                distance = (dodgeBox.Right - _position.X) / direction.X;
            else if (direction.X < -0.0001f)
                distance = (dodgeBox.Left - _position.X) / direction.X;

            if (direction.Y > 0.0001f)
                distance = Math.Min(distance, (dodgeBox.Bottom - _position.Y) / direction.Y);
            else if (direction.Y < -0.0001f)
                distance = Math.Min(distance, (dodgeBox.Top - _position.Y) / direction.Y);

            return _position + direction * distance;
        }

        void CreateSlash()
        {
            Vector2 direction = GetDirection(rotation);
            slashStart = FindWall(-direction);
            slashEnd = FindWall(direction);
            slashLength = Vector2.Distance(slashStart, slashEnd);

            for (int i = 1; i <= 5; i++)
                eggs.Add(Vector2.Lerp(slashStart, slashEnd, i / 6f));
        }

        void SpawnRoach(Vector2 position, float angle, float speed)
        {
            Cockroach roach = new Cockroach();
            roach.position = position;
            roach.direction = GetDirection(angle);
            roach.angle = angle + MathHelper.PiOver2;
            roach.speed = speed;
            roach.incoming = false;
            roaches.Add(roach);
        }

        public void Update(GameTime gameTime)
        {
            if (_isFinished)
                return;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            timer += dt;

            if (_type == AttackType.Swarm && timer >= 2.6f && !released)
            {
                released = true;
                roaches.Clear();
                for (int i = 0; i < 12; i++)
                    SpawnRoach(_position, rotation + i * MathHelper.TwoPi / 12f, 220f);
            }
            else if (_type == AttackType.Slash && timer >= 1.45f && !released)
            {
                released = true;
                foreach (Vector2 egg in eggs)
                {
                    for (int i = 0; i < 4; i++)
                        SpawnRoach(egg, rotation + MathHelper.PiOver4 + i * MathHelper.PiOver2, 200f);
                }
                eggs.Clear();
            }

            for (int i = roaches.Count - 1; i >= 0; i--)
            {
                Cockroach roach = roaches[i];
                if (roach.incoming)
                {
                    if (timer < roach.delay)
                        continue;

                    float progress = MathHelper.Clamp((timer - roach.delay) / 2.2f, 0f, 1f);
                    roach.position = Vector2.Lerp(roach.start, _position, progress);
                    Vector2 direction = _position - roach.start;
                    roach.angle = (float)Math.Atan2(direction.Y, direction.X) + MathHelper.PiOver2;
                }
                else
                {
                    roach.position += roach.direction * roach.speed * dt;
                    if (roach.position.X < dodgeBox.Left - 40 || roach.position.X > dodgeBox.Right + 40 ||
                        roach.position.Y < dodgeBox.Top - 40 || roach.position.Y > dodgeBox.Bottom + 40)
                        roaches.RemoveAt(i);
                }
            }

            if (released && roaches.Count == 0)
                _isFinished = true;
        }

        public bool Collides(Rectangle soulHitbox)
        {
            if (_isFinished)
                return false;

            if (_type == AttackType.Slash && timer >= 0.5f && timer < 0.65f)
            {
                int steps = Math.Max(1, (int)Math.Ceiling(slashLength / 10f));
                for (int i = 0; i <= steps; i++)
                {
                    Vector2 point = Vector2.Lerp(slashStart, slashEnd, i / (float)steps);
                    Rectangle hitbox = new Rectangle((int)point.X - 15, (int)point.Y - 15, 30, 30);
                    if (hitbox.Intersects(soulHitbox))
                    {
                        Damage = 30;
                        return true;
                    }
                }
            }

            foreach (Cockroach roach in roaches)
            {
                if (timer < roach.delay || !dodgeBox.Contains((int)roach.position.X, (int)roach.position.Y))
                    continue;

                Rectangle hitbox = new Rectangle((int)roach.position.X - 7, (int)roach.position.Y - 9, 14, 18);
                if (hitbox.Intersects(soulHitbox))
                {
                    Damage = 12;
                    return true;
                }
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_isFinished)
                return;

            if (_type == AttackType.Slash)
            {
                if (timer < 0.5f)
                    DrawSlash(spriteBatch, warningTexture, 3f, Color.Red);
                else if (timer < 0.65f)
                    DrawSlash(spriteBatch, slashTexture, 30f, Color.White);
                else if (!released)
                {
                    foreach (Vector2 egg in eggs)
                    {
                        Rectangle eggR = new Rectangle((int)egg.X - 9, (int)egg.Y - 12, 18, 24);
                        spriteBatch.Draw(eggTexture, eggR, Color.White);
                    }
                }
            }

            foreach (Cockroach roach in roaches)
            {
                if (timer < roach.delay || !dodgeBox.Contains((int)roach.position.X, (int)roach.position.Y))
                    continue;

                Rectangle roachR = new Rectangle((int)roach.position.X, (int)roach.position.Y, 24, 30);
                Vector2 origin = new Vector2(roachTexture.Width / 2f, roachTexture.Height / 2f);
                spriteBatch.Draw(roachTexture, roachR, null, Color.White, roach.angle, origin, SpriteEffects.None, 0f);
            }
        }

        void DrawSlash(SpriteBatch spriteBatch, Texture2D texture, float thickness, Color color)
        {
            Vector2 origin = new Vector2(0, texture.Height / 2f);
            Vector2 scale = new Vector2(slashLength / texture.Width, thickness / texture.Height);
            spriteBatch.Draw(texture, slashStart, null, color, rotation, origin, scale, SpriteEffects.None, 0f);
        }
    }
}