using System;
using UnityEngine;
using UnityEngine.Events;

namespace Boreal
{
    /// <summary>
    /// Gun with fire rate, magazine, reload, spread and pellets.
    /// Use it on the player with Player Controlled, or call TryFire from an AI.
    /// </summary>
    [AddComponentMenu("Boreal/Combat/Weapon")]
    public class Weapon : MonoBehaviour
    {
        [Serializable] public class AmmoEvent : UnityEvent<int, int> { }

        [Header("Shot")]
        public Projectile Projectile;
        [Tooltip("Where bullets appear. Uses this object when empty.")]
        public Transform FirePoint;
        [Min(0f)] public float Damage = 10f;
        [Min(0f)] public float ProjectileSpeed = 25f;
        [Min(0.01f)] public float ShotsPerSecond = 5f;
        [Min(1)] public int Pellets = 1;
        [Tooltip("Random angle in degrees.")]
        [Min(0f)] public float Spread;

        [Header("Ammo")]
        public bool InfiniteAmmo;
        [Min(1)] public int MagazineSize = 12;
        [Tooltip("Ammo carried besides the magazine.")]
        [Min(0)] public int ReserveAmmo = 48;
        [Min(0f)] public float ReloadTime = 1.2f;
        public bool AutoReload = true;

        [Header("Control")]
        public bool PlayerControlled = true;
        [Tooltip("Keep firing while the button is held.")]
        public bool Automatic = true;
        [Tooltip("2D only: turn the weapon towards the mouse.")]
        public bool AimAtPointer2D;

        public AudioClip FireSound;
        public GameObject MuzzleEffect;

        public UnityEvent OnFire = new UnityEvent();
        [Tooltip("Sends magazine and reserve ammo.")]
        public AmmoEvent OnAmmoChanged = new AmmoEvent();

        public int Magazine { get; private set; }
        public bool IsReloading { get; private set; }

        float nextShotTime;
        float reloadDoneTime;
        Camera view;

        void Awake()
        {
            Magazine = MagazineSize;
            view = Camera.main;
            if (FirePoint == null) FirePoint = transform;
        }

        void OnEnable() => OnAmmoChanged.Invoke(Magazine, ReserveAmmo);

        void OnDisable() => IsReloading = false;

        void Update()
        {
            if (IsReloading && Time.time >= reloadDoneTime) FinishReload();
            if (!PlayerControlled || Time.timeScale == 0f) return;
            if (AimAtPointer2D && view != null) AimAt(view.ScreenToWorldPoint(GameInput.PointerPosition));
            if (Automatic ? GameInput.GetButton(GameButton.Fire) : GameInput.GetButtonDown(GameButton.Fire)) TryFire();
        }

        /// <summary>2D: turns the weapon so that its right side points at a world position.</summary>
        public void AimAt(Vector2 worldPosition)
        {
            Vector2 direction = worldPosition - (Vector2)transform.position;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }

        /// <summary>Returns true when a shot was fired.</summary>
        public bool TryFire()
        {
            if (Projectile == null || IsReloading || Time.time < nextShotTime) return false;
            if (!InfiniteAmmo && Magazine <= 0)
            {
                if (AutoReload) Reload();
                return false;
            }

            nextShotTime = Time.time + 1f / ShotsPerSecond;
            for (int i = 0; i < Pellets; i++) FireOne();
            if (MuzzleEffect != null) Pool.Spawn(MuzzleEffect, FirePoint.position, FirePoint.rotation);
            AudioManager.Play(FireSound);
            OnFire.Invoke();

            if (!InfiniteAmmo)
            {
                Magazine--;
                OnAmmoChanged.Invoke(Magazine, ReserveAmmo);
                if (Magazine <= 0 && AutoReload) Reload();
            }
            return true;
        }

        void FireOne()
        {
            Vector3 direction;
            if (Projectile.Is2D)
                direction = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(-Spread, Spread) * 0.5f) * FirePoint.right;
            else
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * Spread * 0.5f;
                direction = FirePoint.rotation * Quaternion.Euler(offset.x, offset.y, 0f) * Vector3.forward;
            }
            GameObject bullet = Pool.Spawn(Projectile.gameObject, FirePoint.position, FirePoint.rotation);
            bullet.GetComponent<Projectile>().Launch(direction * ProjectileSpeed, Damage, transform.root);
        }

        public void Reload()
        {
            if (IsReloading || InfiniteAmmo || Magazine >= MagazineSize || ReserveAmmo <= 0) return;
            IsReloading = true;
            reloadDoneTime = Time.time + ReloadTime;
        }

        void FinishReload()
        {
            IsReloading = false;
            int moved = Mathf.Min(MagazineSize - Magazine, ReserveAmmo);
            Magazine += moved;
            ReserveAmmo -= moved;
            OnAmmoChanged.Invoke(Magazine, ReserveAmmo);
        }

        public void AddAmmo(int amount)
        {
            ReserveAmmo = Mathf.Max(0, ReserveAmmo + amount);
            OnAmmoChanged.Invoke(Magazine, ReserveAmmo);
        }
    }
}
