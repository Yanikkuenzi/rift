// Maddie
using System;
using System.Numerics;
using DefaultEcs;
using Microsoft.Xna.Framework;

using Rift.Config;

namespace Rift.Components
{
    public class BombComponent
    {
        public Enums.BombTypes BombType { get; private set; }

        public Enums.BombEffects Effect { get; private set; } // we want to assign multiple possible effects to one bomb

        public Enums.Teams Team { get; private set; } // we want to assign a team to

        public float ExplosionRadius { get; private set; }

        public float TerrainDestructionRadius { get; private set; } = GameConfig.Bomb.TerrainDestructionRadius;
        public float EffectDuration { get; private set; }

        public float CountdownDuration { get; private set; }
        public float ExplosionDuration { get; private set; } = GameConfig.Bomb.ExplosionDuration;
        public Entity TargetEntity { get; set; } // Used to aim the bomb

        public string material = "SelectiveYellow";


        public BombComponent(Enums.BombTypes bombType, Entity targetEntity, Enums.Teams team)
        {
            BombType = bombType;
            TargetEntity = targetEntity;
            Team = team;
            SetAttributes(bombType);
        }

        private void SetAttributes(Enums.BombTypes bombType)
        {

            switch (bombType)
            {
                case Enums.BombTypes.StandardBomb:
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    CountdownDuration = GameConfig.Bomb.StandardBombCountdown;
                    EffectDuration = GameConfig.Bomb.StandardBombEffectDuration;
                    break;

                case Enums.BombTypes.RiverBomb:
                    ExplosionRadius = GameConfig.Bomb.RiverBombRadius;
                    CountdownDuration = GameConfig.Bomb.RiverBombCountdown;
                    EffectDuration = GameConfig.Bomb.RiverBombEffectDuration;
                    break;


                default:
                    ExplosionRadius = GameConfig.Bomb.StandardBombRadius;
                    CountdownDuration = GameConfig.Bomb.StandardBombCountdown;
                    EffectDuration = GameConfig.Bomb.StandardBombEffectDuration;
                    break;
            }
        }

    }
}