using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace JJK_Undertale_Final
{
    public class b8Projectile
    {
        public enum ProjectileType
        {
            Pillar, Curse, Centipede, BlackHole, AbsorbedCurse, Uzumaki, GravityCircle, Residual
        }
        public ProjectileType _type;
        public Vector2 _position;
        public bool _isFinished = false;
        private Vector2 _direction, _target;
        private Texture2D _texture, _bodyTexture, _beamTexture;
        private List<Texture2D> _frames;
        private Rectangle _dodgeBox;
        private float _timer, _speed, _rotation, _angle, _fireAngle;
        private int _width, _height;
        private bool _reverse;
        public const float FireTime = 10f;

        public int Damage
        {
            get
            {
                if (_type == ProjectileType.Uzumaki) 
                    return 35;
                if (_type == ProjectileType.Pillar) 
                    return 20;
                if (_type == ProjectileType.Centipede) 
                    return 25;
                return 15;
            }
        }

        public b8Projectile(ProjectileType type, Vector2 position, Vector2 direction, Texture2D texture, Rectangle dodgeBox, int width, int height, float speed, float rotation = 0f)
        {
            _type = type;
            _position = position;
            _direction = direction;
            _texture = texture;
            _dodgeBox = dodgeBox;
            _width = width;
            _height = height;
            _speed = speed;
            _rotation = rotation;
        }

        public b8Projectile(Texture2D head, Texture2D body, Rectangle dodgeBox, bool reverse)
        {
            _type = ProjectileType.Centipede;
            _texture = head;
            _bodyTexture = body;
            _dodgeBox = dodgeBox;
            _reverse = reverse;
            _position = CentipedePosition(0);
        }

        public b8Projectile(Vector2 position, List<Texture2D> frames, Texture2D beam, Rectangle dodgeBox)
        {
            _type = ProjectileType.Uzumaki;
            _position = position;
            _frames = frames;
            _beamTexture = beam;
            _dodgeBox = dodgeBox;
        }

        private Vector2 DirectionTo(Vector2 from, Vector2 to)
        {
            Vector2 direction = to - from;
            if (direction.LengthSquared() > 0.001f) 
                direction.Normalize();
            return direction;
        }

        private Vector2 CentipedePosition(int segment)
        {
            float distance = _timer * 180f - segment * 32f;
            float x = _reverse ? _dodgeBox.Right + 35 - distance : _dodgeBox.Left - 35 + distance;
            float y = _dodgeBox.Center.Y + (float)Math.Sin(distance / 85f) * (_dodgeBox.Height / 2f - 35f);
            return new Vector2(x, y);
        }

        public bool IsFiring
        {
            get { return _type == ProjectileType.Uzumaki && _timer >= FireTime && !_isFinished; }
        }

        public Vector2 BeamDirection
        {
            get { return new Vector2((float)Math.Cos(_rotation), (float)Math.Sin(_rotation)); }
        }

        public void Update(GameTime gameTime, Vector2 soulPosition)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _timer += dt;
            Vector2 centre = new Vector2(_dodgeBox.Center.X, _dodgeBox.Center.Y);
            if (_type == ProjectileType.Centipede)
            {
                _position = CentipedePosition(0);
                if (_timer * 180f > _dodgeBox.Width + 70 + 7 * 32) 
                    _isFinished = true;
            }
            else if (_type == ProjectileType.BlackHole)
            {
                if (_timer >= 6f) 
                    _isFinished = true;
            }
            else if (_type == ProjectileType.GravityCircle)
            {
                _angle = _timer * 1.4f + _direction.X;
                _position = centre + new Vector2((float)Math.Cos(_angle) * (_dodgeBox.Width / 2f - 45), (float)Math.Sin(_angle) * (_dodgeBox.Height / 2f - 45));
                if (_timer >= 15f)
                    _isFinished = true;
            }
            else if (_type == ProjectileType.Uzumaki)
            {
                if (_timer < FireTime)
                {
                    _rotation = (float)Math.Atan2(soulPosition.Y - _position.Y, soulPosition.X - _position.X);
                    _fireAngle = _rotation;
                }
                else
                    _rotation = _fireAngle + MathHelper.Lerp(0f, MathHelper.Pi * 1.5f, MathHelper.Clamp((_timer - FireTime) / 4.5f, 0f, 1f));
                if (_timer >= 14.5f) 
                    _isFinished = true;
            }
            else if (_type == ProjectileType.AbsorbedCurse)
            {
                _target = centre;
                if (Vector2.Distance(_position, _target) <= _speed * dt + 25f) 
                    _isFinished = true;
                else 
                    _position += DirectionTo(_position, _target) * _speed * dt;
            }
            else
            {
                _position += _direction * _speed * dt;
                if (_position.X < _dodgeBox.Left - 180 || _position.X > _dodgeBox.Right + 180 || _position.Y < _dodgeBox.Top - 180 || _position.Y > _dodgeBox.Bottom + 180) 
                    _isFinished = true;
            }
        }

        public Vector2 Pull(Vector2 soulPosition)
        {
            if (_isFinished) 
                return Vector2.Zero;
            if (_type == ProjectileType.BlackHole || _type == ProjectileType.GravityCircle)
            {
                float distance = Vector2.Distance(soulPosition, _position);
                return DirectionTo(soulPosition, _position) * MathHelper.Clamp(1f - distance / 280f, 0f, 1f) * 150f;
            }
            if (IsFiring)
            {
                Vector2 direction = BeamDirection;
                float along = MathHelper.Clamp(Vector2.Dot(soulPosition - _position, direction), 0f, BeamLength());
                return DirectionTo(soulPosition, _position + direction * along) * 230f;
            }
            return Vector2.Zero;
        }

        private float BeamLength()
        {
            Vector2 direction = BeamDirection;
            float x = float.MaxValue, y = float.MaxValue;
            if (direction.X > 0.001f) 
                x = (_dodgeBox.Right - _position.X) / direction.X;
            else if (direction.X < -0.001f) 
                x = (_dodgeBox.Left - _position.X) / direction.X;
            if (direction.Y > 0.001f) 
                y = (_dodgeBox.Bottom - _position.Y) / direction.Y;
            else if (direction.Y < -0.001f) 
                y = (_dodgeBox.Top - _position.Y) / direction.Y;
            return Math.Min(x, y);
        }

        private Rectangle MakeHitbox(Vector2 position, int width, int height)
        {
            return new Rectangle((int)position.X - width / 2, (int)position.Y - height / 2, width, height);
        }

        public Rectangle Hitbox
        {
            get { return MakeHitbox(_position, _width, _height); }
        }

        public bool Collides(Rectangle soulHitbox)
        {
            if (_isFinished) return false;
            if (_type == ProjectileType.Uzumaki)
            {
                if (!IsFiring) return false;
                Vector2 offset = new Vector2(soulHitbox.Center.X, soulHitbox.Center.Y) - _position;
                float along = Vector2.Dot(offset, BeamDirection);
                return along >= 0 && along <= BeamLength() && (offset - BeamDirection * along).Length() <= 36f;
            }
            if (_type == ProjectileType.Centipede)
            {
                for (int i = 0; i < 8; i++)
                    if (MakeHitbox(CentipedePosition(i), 30, 30).Intersects(soulHitbox)) 
                        return true;
                return false;
            }
            if (_type == ProjectileType.BlackHole || _type == ProjectileType.GravityCircle)
                return MakeHitbox(_position, 24, 24).Intersects(soulHitbox);
            return Hitbox.Intersects(soulHitbox);
        }
        private void DrawInside(SpriteBatch spriteBatch, Texture2D texture, Rectangle destination, Color color)
        {
            Rectangle visible = Rectangle.Intersect(destination, _dodgeBox);
            if (visible.Width <= 0 || visible.Height <= 0) 
                return;
            Rectangle source = new Rectangle((visible.X - destination.X) * texture.Width / destination.Width, (visible.Y - destination.Y) * texture.Height / destination.Height, Math.Max(1, visible.Width * texture.Width / destination.Width), Math.Max(1, visible.Height * texture.Height / destination.Height));
            spriteBatch.Draw(texture, visible, source, color);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (_isFinished) return;
            if (_type == ProjectileType.Centipede)
            {
                for (int i = 7; i >= 0; i--)
                    DrawInside(spriteBatch, i == 0 ? _texture : _bodyTexture, MakeHitbox(CentipedePosition(i), 42, 42), Color.White);
            }
            else if (_type == ProjectileType.Uzumaki)
            {
                int size = (int)MathHelper.Lerp(30, 180, MathHelper.Clamp(_timer / 8f, 0f, 1f));
                if (_timer >= 8f)
                {
                    float thickness = IsFiring ? 72f : 8f;
                    spriteBatch.Draw(_beamTexture, _position, null, IsFiring ? Color.White : Color.White * 0.35f, _rotation, new Vector2(0, _beamTexture.Height / 2f), new Vector2(BeamLength() / _beamTexture.Width, thickness / _beamTexture.Height), SpriteEffects.None, 0f);
                }
                int frame = (int)(_timer / 0.1f) % _frames.Count;
                DrawInside(spriteBatch, _frames[frame], MakeHitbox(_position, size, size), Color.White);
            }
            else if (_type == ProjectileType.Pillar)
            {
                bool sideways = _rotation == MathHelper.PiOver2 || _rotation == -MathHelper.PiOver2;
                Vector2 origin = new Vector2( _texture.Width / 2f, _texture.Height / 2f);
                Vector2 scale = new Vector2((sideways ? _height : _width) / (float)_texture.Width, (sideways ? _width : _height) / (float)_texture.Height);
                spriteBatch.Draw(_texture, _position, null, Color.White, _rotation, origin, scale, SpriteEffects.None, 0f);
            }
            else
                DrawInside(spriteBatch, _texture, Hitbox, Color.White);
        }
    }
}
