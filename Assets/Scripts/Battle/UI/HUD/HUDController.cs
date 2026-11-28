using System;
using System.Collections.Generic;
using Battle.Units.Stats;
using UnityEngine;

namespace Battle.UI.HUD
{
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private HUDSpawner hudSpawner;
        [SerializeField] private StatHUDDataContainer statHUDDataContainer;

        [SerializeField] private float statChangeBufferTime;
        private readonly Dictionary<Stat, StatHUDData> _hudDataByStat = new();

        private readonly Dictionary<Stat, float> _lastChangeTime = new();
        private readonly Dictionary<Stat, int> _statValueChangeBuffer = new();

        private readonly List<(Stat stat, Action<int> handler)> _statHandlers = new();
        private readonly List<Stat> _statsToDeleteBuffer = new();

        public void Start()
        {
            foreach (var (stat, statHUDData) in statHUDDataContainer
                         .StatHUDDataList)
            {
                _hudDataByStat.Add(stat, statHUDData);

                void Handler(int value) => CollectStatChangeData(stat, value);

                _statHandlers.Add((stat, Handler));
                stat.OnValueChanged += Handler;
            }
        }

        public void Update()
        {
            _statsToDeleteBuffer.Clear();

            foreach (var (stat, time) in _lastChangeTime)
            {
                if (Time.time - time < statChangeBufferTime) continue;

                SpawnStatHUD(_statValueChangeBuffer[stat],
                    _hudDataByStat[stat]);
                _statsToDeleteBuffer.Add(stat);
            }

            foreach (var stat in _statsToDeleteBuffer)
                DeleteStatBufferData(stat);
        }

        private void OnDestroy()
        {
            foreach (var (stat, handler) in _statHandlers)
                if (stat is not null)
                    stat.OnValueChanged -= handler;

            _statHandlers.Clear();
        }

        private void DeleteStatBufferData(Stat stat)
        {
            _lastChangeTime.Remove(stat);
            _statValueChangeBuffer.Remove(stat);
        }

        private void CollectStatChangeData(Stat stat, int value)
        {
            if (_lastChangeTime.TryAdd(stat, Time.time))
            {
                _statValueChangeBuffer.Add(stat, value);
            }
            else
            {
                _lastChangeTime[stat] = Time.time;
                _statValueChangeBuffer[stat] += value;
            }
        }

        private void SpawnStatHUD(int statValueChange, StatHUDData hudData)
        {
            hudSpawner.SpawnHUD(statValueChange.ToString(),
                hudData.ColorByStatValueChange(statValueChange),
                hudData.HUDMoveDirectionByStatValueChange(statValueChange));
        }
    }
}