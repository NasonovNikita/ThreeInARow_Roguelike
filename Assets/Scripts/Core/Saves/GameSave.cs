using System;
using System.Collections.Generic;
using System.Linq;
using Battle.Items;
using Battle.Units;
using Map.Nodes.Managers;
using Other;
using Shop;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using Cell = Battle.Grid.Cell;
using Item = Battle.Items.Item;
using Spell = Battle.Spells.Spell;

namespace Core.Saves
{
    /// <summary>
    ///     Contains data about last game run
    ///     (map position, player, and last rooms data to be able to load instantly).
    /// </summary>
    /// <remarks>
    ///     Assets are persisted by name and resolved from <c>Resources</c> on load.
    ///     Unity's JSON serializer cannot restore <see cref="ScriptableObject"/> references
    ///     across sessions (it writes instance ids), so storing references directly loses
    ///     the player's inventory after a restart.
    /// </remarks>
    [Serializable]
    public class GameSave : SaveObject
    {
        private const string Path = "/Game.dat";

        /// <summary>
        ///     Bump on every incompatible layout change. Old files are rejected instead of
        ///     being half-applied and silently corrupting the run.
        /// </summary>
        private const int CurrentVersion = 2;

        private static readonly string[] KnownScenes =
            { "MainMenu", "Map", "Battle", "Shop", "Treasure", "Settings" };

        [SerializeField] private int version = CurrentVersion;

        [SerializeField] private int currentVertex = -1;
        [SerializeField] private bool noNodeIsChosen = true;
        [SerializeField] private string scene = "Map";

        [SerializeField] private int seed;
        [SerializeField] private int hp = -1;
        [SerializeField] private int mana = -1;
        [SerializeField] private int money = -1;
        [SerializeField] private int gridSizeX;
        [SerializeField] private int gridSizeY;

        [SerializeField] private string[] itemNames = Array.Empty<string>();
        [SerializeField] private string[] spellNames = Array.Empty<string>();
        [SerializeField] private string[] cellNames = Array.Empty<string>();

        [SerializeField] private string enemyGroupName = string.Empty;
        [SerializeField] private string treasureName = string.Empty;
        [SerializeField] private string[] goodsNames = Array.Empty<string>();

        private bool _isEmptySave;

        private static LootItem[] _lootItems;
        private static Cell[] _cells;
        private static Good[] _goods;
        private static EnemyGroup[] _enemyGroups;

        private static LootItem[] AllLootItems =>
            _lootItems ??= Resources.LoadAll<LootItem>(string.Empty);

        private static Cell[] AllCells =>
            _cells ??= Resources.LoadAll<Cell>(string.Empty);

        private static Good[] AllGoods =>
            _goods ??= Resources.LoadAll<Good>("Goods");

        private static EnemyGroup[] AllEnemyGroups =>
            _enemyGroups ??= Resources.LoadAll<EnemyGroup>("EnemyGroups");

        public static void Save()
        {
            var data = new GameSave
            {
                currentVertex = NodeController.Instance != null
                    ? NodeController.Instance.CurrentNodeIndex
                    : -1,
                noNodeIsChosen = NodeController.Instance == null ||
                                 NodeController.Instance.NoNodeIsChosen,
                scene = UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().name
            };

            if (Globals.Instance != null)
            {
                data.seed = Globals.Instance.seed;
                data.gridSizeX = Globals.Instance.GridSize.Item1;
                data.gridSizeY = Globals.Instance.GridSize.Item2;
            }

            if (Player.Data != null)
            {
                data.hp = Player.Data.hp.Value;
                data.mana = Player.Data.mana.Value;
                data.money = Player.Data.money;
                data.itemNames = NamesOf(Player.Data.items);
                data.spellNames = NamesOf(Player.Data.spells);
                data.cellNames = NamesOf(Player.Data.cells);
            }

            if (Battle.SceneManager.EnemyGroup != null)
                data.enemyGroupName = Battle.SceneManager.EnemyGroup.name;

            if (Treasure.SceneManager.Treasure != null)
                data.treasureName = Treasure.SceneManager.Treasure.name;

            data.goodsNames = NamesOf(Shop.SceneManager.Goods);

            SavesManager.Save(data, Path);
        }

        /// <summary>
        ///     Loads the save. Returns <c>null</c> when no compatible save exists.
        /// </summary>
        public static GameSave Load() => SavesManager.Load<GameSave>(Path);

        public override void Apply()
        {
            if (version != CurrentVersion)
                throw new InvalidOperationException(
                    $"Unsupported save version {version} (expected {CurrentVersion})");

            var preset = Resources.Load<PlayerData>("NewGamePreset");
            if (preset == null)
                throw new InvalidOperationException("NewGamePreset is missing");

            RestorePlayer(preset);
            RestoreWorld();

            var targetScene = KnownScenes.Contains(scene) &&
                              Application.CanStreamedLevelBeLoaded(scene)
                ? scene
                : "Map";

            // A battle cannot start without its enemy group; never load into a
            // scene that would throw on the next Awake.
            if (targetScene == "Battle" && Battle.SceneManager.EnemyGroup == null)
                targetScene = "Map";

            UnityEngine.SceneManagement.SceneManager.LoadScene(targetScene);
        }

        public static GameSave CreateEmptySave() => new()
        {
            version = CurrentVersion,
            currentVertex = -1,
            noNodeIsChosen = true,
            scene = "Map",
            seed = Globals.Instance != null && Globals.Instance.randomSeed
                ? Random.Range(0, (int)Math.Pow(10, 6))
                : Globals.Instance != null
                    ? Globals.Instance.seed
                    : 0,
            _isEmptySave = true
        };

        private void RestorePlayer(PlayerData preset)
        {
            var oldData = Player.Data;
            var data = Object.Instantiate(preset);
            Player.Data = data;

            if (oldData != null) Object.Destroy(oldData);

            if (_isEmptySave)
            {
                foreach (var item in data.items)
                    if (item != null)
                        item.OnGet();

                return;
            }

            data.items = Resolve(itemNames, AllLootItems.OfType<Item>().ToArray());
            data.spells = Resolve(spellNames, AllLootItems.OfType<Spell>().ToArray());

            var cells = Resolve(cellNames, AllCells);
            if (cells.Count > 0) data.cells = cells;

            // Items are the source of truth for permanent stats/statuses: replaying their
            // effects on a clean preset rebuilds the exact state that was saved.
            foreach (var item in data.items) item.OnGet();

            if (money >= 0) data.money = money;
            if (hp >= 0) data.hp.ChangeValue(hp - data.hp.Value);
            if (mana >= 0) data.mana.ChangeValue(mana - data.mana.Value);
        }

        private void RestoreWorld()
        {
            if (Globals.Instance != null)
            {
                Globals.Instance.seed = seed;
                Globals.Instance.GridSize = (gridSizeX, gridSizeY);
            }

            var nodeController = NodeController.Instance;
            if (nodeController != null)
            {
                nodeController.RegenerateNodes();

                nodeController.CurrentNodeIndex =
                    Mathf.Clamp(currentVertex, -1, nodeController.NodeCount - 1);
                nodeController.NoNodeIsChosen =
                    nodeController.CurrentNodeIndex < 0 || noNodeIsChosen;
            }

            Battle.SceneManager.EnemyGroup = FindEnemyGroup(enemyGroupName);
            Treasure.SceneManager.Treasure = FindLootItem(treasureName);
            Shop.SceneManager.Goods = Resolve(goodsNames, AllGoods);
        }

        private static string[] NamesOf<T>(IEnumerable<T> assets) where T : Object =>
            assets == null
                ? Array.Empty<string>()
                : assets.Where(asset => asset != null)
                    .Select(asset => SavedName(asset))
                    .ToArray();

        /// <summary>
        ///     Removes the <c>(Clone)</c> suffix Unity adds to instantiated assets,
        ///     so a name written back to disk can still be resolved in Resources.
        /// </summary>
        private static string SavedName(Object asset) =>
            asset.name.Replace("(Clone)", string.Empty).Trim();

        private static List<T> Resolve<T>(IEnumerable<string> names,
            IReadOnlyCollection<T> assets) where T : Object
        {
            var result = new List<T>();

            foreach (var name in names)
            {
                var found = FindAsset(assets, name);

                if (found != null)
                    result.Add(found);
                else
                    Debug.LogWarning(
                        $"Saved asset '{name}' could not be found in Resources");
            }

            return result;
        }

        private static LootItem FindLootItem(string name) =>
            string.IsNullOrEmpty(name) ? null : FindAsset(AllLootItems, name);

        private static EnemyGroup FindEnemyGroup(string name) =>
            string.IsNullOrEmpty(name) ? null : FindAsset(AllEnemyGroups, name);

        private static T FindAsset<T>(IReadOnlyCollection<T> assets, string name)
            where T : Object =>
            assets.FirstOrDefault(asset => asset != null && asset.name == name);
    }
}
