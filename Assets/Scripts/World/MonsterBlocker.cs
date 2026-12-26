using System.Collections.Generic;
using InTheGame.Player;
using UnityEngine;

namespace InTheGame.World
{
    /// <summary>
    /// Barreira seletiva da Vila: permite passagem livre do Player e bloqueia monstros.
    /// Também registra uma zona segura (bounds) consultada pela IA dos inimigos.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class MonsterBlocker : MonoBehaviour
    {
        private static readonly List<Collider> SafeZones = new List<Collider>();

        [SerializeField] private bool isSafeZoneVolume;
        private Collider _col;

        public void SetSafeZoneVolume(bool value)
        {
            isSafeZoneVolume = value;
            if (_col != null) _col.isTrigger = value;
        }

        private void Awake()
        {
            _col = GetComponent<Collider>();
            if (isSafeZoneVolume)
            {
                _col.isTrigger = true;
            }
        }

        private void OnEnable()
        {
            if (isSafeZoneVolume && _col != null && !SafeZones.Contains(_col))
                SafeZones.Add(_col);
        }

        private void OnDisable()
        {
            if (_col != null) SafeZones.Remove(_col);
        }

        private void Start()
        {
            if (isSafeZoneVolume) return;

            // Ignora colisão física apenas com o Player; inimigos continuam bloqueados.
            ThirdPersonMotor[] players = FindObjectsByType<ThirdPersonMotor>(FindObjectsSortMode.None);
            for (int i = 0; i < players.Length; i++)
            {
                Collider playerCol = players[i].GetComponent<Collider>();
                if (playerCol != null && _col != null)
                {
                    Physics.IgnoreCollision(_col, playerCol, true);
                }
            }
        }

        public static bool IsInsideSafeZone(Vector3 worldPos)
        {
            for (int i = 0; i < SafeZones.Count; i++)
            {
                Collider c = SafeZones[i];
                if (c != null && c.bounds.Contains(worldPos))
                    return true;
            }
            return false;
        }
    }
}
