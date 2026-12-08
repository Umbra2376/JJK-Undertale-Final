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
using System.Data.Common;

namespace JJK_Undertale_Final
{
    public class b7Projectile
    {
        public enum AttackType
        {
            EmberInsect, LavaTrail, MoltenBarrage, DomainFireball
        }
        public AttackType _type;
        public Vector2 _position;
        public bool _isFinished = false;
        public bool _leaveLava = false;

        private Vector2 _direction;
        private Texture2D _texture;
        private Rectangle _dodgeBox;
        private float _speed;
        private float _roation;
        private float _radius;
        private float _timer;

        private float _lavaTimer = 0f;
        private float _lavaInterval = 0.12f;
        private float _lavaDuration = 4.2f;

        private float _insectSpeed = 165f;
        private float _insectTurnSpeed = 3f;
        private float _insectDuration = 15f;

        private float _moltenWarningTime = 0.55f;

        public int Damage
        {
            get
            {
                if (_type == AttackType.EmberInsect) return 25;
                if (_type == AttackType.LavaTrail) return 8;
                if (_type == AttackType.MoltenBarrage) return 35;
                return 40;
            }
        }
        public bool IsLava
        {
            get { return _type == AttackType.LavaTrail; }
        }
        public b7Projectile(Vector2 position, Vector2 direction, Texture2D texture, Rectangle dodgeBox)
        {
            _type = AttackType.EmberInsect;
            _position = position;
            _direction = direction;
            _texture = texture;
            _dodgeBox = dodgeBox;

            _radius = 17f;
            _speed = _insectSpeed;
            _roation = (float)Math.Atan2(direction.Y, direction.X);
        }
        public b7Projectile(Vector2 position, Texture2D texture, Rectangle dodgeBox)
        {
            _type = AttackType.LavaTrail;
            _position = position;
            _texture = texture;
            _dodgeBox = dodgeBox;

            _radius = 19f;
        }
        public b7Projectile(Vector2 position, Vector2 direction, Texture2D texture, Rectangle dodgeBox, float speed, bool domainFireball)
        {
            _type = domainFireball ? AttackType.DomainFireball : AttackType.MoltenBarrage;
            _position = position;
            _direction = direction;
            _texture = texture;
            _dodgeBox = dodgeBox;
            _speed = speed;

            _radius = domainFireball ? 13f : 18f;
            _roation = (float)Math.Atan2(direction.Y, direction.X);
        }
        public void Update(GameTime gameTime, Vector2 soulPosition)
        {
            _leaveLava = false;

            if (_isFinished)
                return;
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _timer += dt;

            if (_type == AttackType.EmberInsect)
                UpdateEmberInsect(dt, soulPosition);
            else if (_type == AttackType.LavaTrail)
            {
                if (_timer >= _lavaDuration)
                    _isFinished = true;
            }
            else if (_type == AttackType.MoltenBarrage)
                UpdateMoltenBarrage(dt);
            else if (_type == AttackType.DomainFireball)
                UpdateDomainFireball(dt);
        }
        private void UpdateEmberInsect(float dt, Vector2 soulPosition)
        {
            Vector2 targetDirection = soulPosition - _position;
            if (targetDirection.LengthSquared() > 0.001f)
            {
                float targetRotation = (float)Math.Atan2(targetDirection.Y, targetDirection.X);
                float difference = MathHelper.WrapAngle(targetRotation - _roation);

                _roation += MathHelper.Clamp(difference, -_insectTurnSpeed * dt, _insectTurnSpeed * dt);
            }
            _direction = new Vector2((float)Math.Cos(_roation), (float)Math.Sin(_roation));
            _position += _direction * _speed * dt;

            _position.X = MathHelper.Clamp(_position.X, _dodgeBox.Left + _radius, _dodgeBox.Right - _radius);
            _position.Y = MathHelper.Clamp(_position.Y, _dodgeBox.Top + _radius, _dodgeBox.Bottom - _radius);

            _lavaTimer += dt;
            if (_lavaTimer >= _lavaInterval)
            {
                _lavaTimer -= _lavaInterval;
                _leaveLava = true;
            }
            if (_timer >= _insectDuration)
                _isFinished = true;
        }
        private void UpdateMoltenBarrage(float dt)
        {
            if (_timer < _moltenWarningTime)
                return;
            _position += _direction * _speed * dt;
            if (_position.Y > _dodgeBox.Bottom + 80)
                _isFinished = true;
        }
        private void UpdateDomainFireball(float dt)
        {
            _position += _direction * _speed * dt;

            if (_position.X < _dodgeBox.Left - 100 || _position.X > _dodgeBox.Right + 100 || _position.Y < _dodgeBox.Top - 100 || _position.Y > _dodgeBox.Bottom + 100)
                _isFinished = true;
            if (_timer >= 6f)
                _isFinished = true;
        }
        public Rectangle Hitbox
        {
            get
            {
                if (_isFinished)
                    return Rectangle.Empty;

                if (_type == AttackType.MoltenBarrage && _timer < _moltenWarningTime)
                    return Rectangle.Empty;
                return new Rectangle((int)(_position.X - _radius), (int)(_position.Y - _radius), (int)(_radius * 2), (int)(_radius * 2));
            }
        }
        public bool Collides(Rectangle soulHitbox)
        {
            if (_isFinished)
                return false;
            if (_type == AttackType.MoltenBarrage && _timer < _moltenWarningTime)
                return false;

            float closestX = MathHelper.Clamp(_position.X, soulHitbox.Left, soulHitbox.Right);
            float closestY = MathHelper.Clamp(_position.Y, soulHitbox.Top, soulHitbox.Bottom);

            float dx = _position.X - closestX;
            float dy = _position.Y - closestY;
            return dx * dx + dy * dy <= _radius * _radius;
        }
        public void DrawGround(SpriteBatch spriteBatch)
        {
            if (!IsLava || _isFinished)
                return;
            float remainingTime = _lavaDuration - _timer;
            float opacity = MathHelper.Clamp(remainingTime / 0.65f, 0f, 1f);

            spriteBatch.Draw(_texture, Hitbox, Color.White * opacity);
        }
        public void Draw(SpriteBatch spriteBatch, Texture2D warningTexture)
        {
            if (_isFinished || IsLava)
                return;
            if (_type == AttackType.EmberInsect)
                DrawEmberInsect(spriteBatch);
            else if (_type == AttackType.MoltenBarrage)
                DrawMoltenBarrage(spriteBatch, warningTexture);
            else if (_type == AttackType.DomainFireball)
                DrawDomainFireball(spriteBatch);
        }
        private void DrawEmberInsect(SpriteBatch spriteBatch)
        {
            Vector2 origin = new Vector2(_texture.Width / 2f, _texture.Height / 2f);
            Vector2 scale = new Vector2(48f / _texture.Width, 48f / _texture.Height);

            spriteBatch.Draw(_texture, _position, null, Color.White, _roation + MathHelper.PiOver2, origin, scale, SpriteEffects.None, 0f);
        }
        private void DrawMoltenBarrage(SpriteBatch spriteBatch, Texture2D warningTexture)
        {
            if (_timer < _moltenWarningTime)
            {
                float pulse = 0.3f + 0.25f * (float)Math.Sin(_timer * 35f);
                Rectangle warningR = new Rectangle((int)_position.X - 20, _dodgeBox.Top, 40, _dodgeBox.Height);

                spriteBatch.Draw(warningTexture, warningR, Color.OrangeRed * pulse);
                return;
            }
            spriteBatch.Draw(_texture, new Rectangle((int)_position.X - 20, (int)_position.Y - 50, 40, 70), Color.White);
        }
        private void DrawDomainFireball(SpriteBatch spriteBatch)
        {
            Vector2 origin = new Vector2(_texture.Width / 2f, _texture.Height / 2f);
            Vector2 scale = new Vector2(36f / _texture.Width, 36f / _texture.Height);

            spriteBatch.Draw(_texture, _position, null, Color.White, _roation + MathHelper.PiOver2, origin, scale, SpriteEffects.None, 0f);
        }
    }
}