using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace JJK_Undertale_Final
{
    public class b6Projectile
    {
        public enum AttackType
        {
            Slam, Slice
        }
        public AttackType _type;
        public Vector2 _position;
        public bool _isFinished = false;
        public bool _impactFrame = false;

        private Texture2D _rockyGround, _warningTexture;
        private List<Texture2D> _sliceFrames;
        private Rectangle _dodgeBox;
        private float _timer = 0f;
        private bool _impacted = false;

        private float _slamWarningTime = 0.8f;
        private float _slameDamageTime = 0.2f;
        private float _slamRadius = 120f;
        private float _rockDuration = 6f;

        private float _sliceWarningTime = 0.45f;
        private float _sliceFrameTime = 0.1f;
        private int _sliceHeight = 80;
        private int _currentFrame = 0;

        private bool _verticleSlash = false;

        public int Damage
        {
            get
            {
                if (_type == AttackType.Slam)
                    return 45;
                return 60;
            }
        }
        public bool IsRockyGround
        {
            get
            {
                return _type == AttackType.Slam && _impacted && !_isFinished;
            }
        }
        public b6Projectile(Vector2 position, Texture2D rockyGround, Texture2D warningTexture, Rectangle dodgeBox)
        {
            _type = AttackType.Slam;
            _position = position;
            _rockyGround = rockyGround;
            _warningTexture = warningTexture;
            _dodgeBox = dodgeBox;
        }
        public b6Projectile(Vector2 position, List<Texture2D> sliceFrames, Texture2D warningTexture, Rectangle dodgeBox, bool verticleSlash)
        {
            _type = AttackType.Slice;
            _position = position;
            _sliceFrames = sliceFrames;
            _warningTexture = warningTexture;
            _dodgeBox = dodgeBox;
            _verticleSlash = verticleSlash;
        }
        public void Update(GameTime gameTime)
        {
            _impactFrame = false;
            if (_isFinished)
                return;
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _timer += dt;

            if (_type == AttackType.Slam)
            {
                if (_timer >= _slamWarningTime && !_impacted)
                {
                    _impacted = true;
                    _impactFrame = true;
                }
                if (_timer >= _slamWarningTime + _rockDuration)
                    _isFinished = true;
            }
            else if (_type == AttackType.Slice)
            {
                if (_timer >= _sliceWarningTime)
                {
                    if (!_impacted)
                    {
                        _impacted = true;
                        _impactFrame = true;
                    }
                    _currentFrame = (int)((_timer - _sliceWarningTime) / _sliceFrameTime);

                    if (_currentFrame >= _sliceFrames.Count)
                        _isFinished = true;
                }
            }
        }
        public Rectangle SlamBounds
        {
            get
            {
                return new Rectangle((int)(_position.X - _slamRadius), (int)(_position.Y - _slamRadius), (int)(_slamRadius * 2), (int)(_slamRadius * 2));
            }
        }
        public Rectangle SliceBounds
        {
            get
            {
                if (_verticleSlash)
                    return new Rectangle((int)_position.X - _sliceHeight / 2, _dodgeBox.Top, _sliceHeight, _dodgeBox.Height);
                return new Rectangle(_dodgeBox.Left, (int)_position.Y - _sliceHeight / 2, _dodgeBox.Width, _sliceHeight);
            }
        }
        private bool CircleCollision(Rectangle hitbox, float radius)
        {
            float closestX = MathHelper.Clamp(_position.X, hitbox.Left, hitbox.Right);
            float closestY = MathHelper.Clamp(_position.Y, hitbox.Top, hitbox.Bottom);
            float dx = _position.X - closestX;
            float dy = _position.Y - closestY;
            return dx * dx + dy * dy <= radius * radius;
        }
        public bool SlowsPlayer(Rectangle soulHitBox)
        {
            if (!IsRockyGround)
                return false;
            return CircleCollision(soulHitBox, _slamRadius);
        }
        public bool Collides(Rectangle soulHitBox)
        {
            if (_isFinished)
                return false;
            if (_type == AttackType.Slam)
            {
                if (_timer >= _slamWarningTime && _timer < _slamWarningTime + _slameDamageTime)
                {
                    return CircleCollision(soulHitBox, _slamRadius);
                }
            }
            else if (_type == AttackType.Slice)
            {
                if (_timer >= _sliceWarningTime && _timer < _sliceWarningTime + _slameDamageTime)
                {
                    return SliceBounds.Intersects(soulHitBox);
                }
            }
            return false;
        }
        public void DrawGround(SpriteBatch spriteBatch)
        {
            if (!IsRockyGround)
                return;
            float remainingTime = _slamWarningTime + _rockDuration - _timer;
            float opacity = MathHelper.Clamp(remainingTime / 0.65f, 0f, 1f);
            spriteBatch.Draw(_rockyGround, SlamBounds, Color.White * opacity);
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            if (_isFinished)
                return;
            if (_type == AttackType.Slam)
                DrawSlam(spriteBatch);
            else if (_type == AttackType.Slice)
                DrawSlice(spriteBatch);
        }
        private void DrawSlam(SpriteBatch spriteBatch)
        {
            if (_timer < _slamWarningTime)
            {
                float progress = MathHelper.Clamp(_timer / _slamWarningTime, 0f, 1f);
                float pulse = 0.65f + 0.35f * (float)Math.Sin(_timer * 25f);

                spriteBatch.Draw(_warningTexture, SlamBounds, Color.Red * pulse);
                float radius = _slamRadius * progress;

                Rectangle innerCircle = new Rectangle((int)(_position.X - radius), (int)(_position.Y - radius), (int)(radius * 2), (int)(radius * 2));
                spriteBatch.Draw(_warningTexture, innerCircle, Color.OrangeRed * 0.7f);
            }
            else if (_timer < _slamWarningTime + _slameDamageTime)
            {
                float progress = (_timer - _slamWarningTime) / _slameDamageTime;
                spriteBatch.Draw(_warningTexture, SlamBounds, Color.White * (1f - progress));
            }
        }
        private void DrawSlice(SpriteBatch spriteBatch)
        {
            if (_timer < _sliceWarningTime)
            {
                float pulse = 0.6f + 0.4f * (float)Math.Sin(_timer * 35f);
                spriteBatch.Draw(_warningTexture, SliceBounds, Color.Red * pulse);
            }
            else
            {
                int frame = Math.Clamp(_currentFrame, 0, _sliceFrames.Count - 1);
                Texture2D texture = _sliceFrames[frame];

                if (_verticleSlash)
                {
                    Vector2 origin = new Vector2(texture.Width / 2f, texture.Height / 2f);
                    Vector2 scale = new Vector2((float)_dodgeBox.Height / texture.Width, (float)_sliceHeight / texture.Height);
                    Vector2 center = new Vector2(SliceBounds.Center.X, SliceBounds.Center.Y);

                    spriteBatch.Draw(texture, center, null, Color.White, MathHelper.PiOver2, origin, scale, SpriteEffects.None, 0f);
                }
                else
                    spriteBatch.Draw(texture, SliceBounds, Color.White);
            }
        }
    }
}
