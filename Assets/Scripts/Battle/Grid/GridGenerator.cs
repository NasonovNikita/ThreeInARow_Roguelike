using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Battle.Units;
using Other;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Battle.Grid
{
    /// Generates a normalized (correct/stable) box of Cells for Grid
    public class GridGenerator : MonoBehaviour
    {
        public static GridGenerator Instance { get; private set; }

        private static Cell RandomCell =>
            CellPool.Instance.Acquire(Tools.Random.RandomChoose(Player.Data.cells));

        private static bool BoxIsStable =>
            Player.Data.cells.Aggregate(true,
                (prev, cell) => prev && cell.BoxIsStable(Grid.Instance.Box));
        
        [SerializeField] private float refillTime;

        public void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void Init()
        {
            Generate();

            Grid.Instance.InitGrid();
        }

        /// Generates and sets a random but appropriate box of Cells in
        /// <see cref="Grid"/>
        /// .
        /// <seealso cref="ReplaceCellsByCoordinates"/>
        private void Generate()
        {
            const int maxTries = 1000;

            Grid.Instance.CreateEmptyBox();

            var tries = 0;
            do
            {
                for (var i = 0; i < Grid.Instance.sizeY; i++)
                for (var j = 0; j < Grid.Instance.sizeX; j++)
                    Grid.Instance.SetCell(RandomCell, i, j);

                if (tries++ <= maxTries) continue;

                throw new OperationCanceledException(
                    "Couldn't generate a stable grid. Too many attempts");
            } while (!BoxIsStable);
        }

        [Obsolete("Method was deprecated. Use ReplaceCellsByCoordinates instead")]
        public void Refill()
        {
            const int maxTries = 1000;
            var tries = 0;

            do
            {
                tries++;
                for (var i = 0; i < Grid.Instance.sizeY; i++)
                for (var j = 0; j < Grid.Instance.sizeX; j++)
                    if (!Grid.Instance.Box[i, j].isActiveAndEnabled)
                        Grid.Instance.SetCell(RandomCell, i, j);

                if (tries <= maxTries) continue;

                throw new OperationCanceledException(
                    "Couldn't refill the grid. Too many attempts");
            } while (!BoxIsStable);

            Grid.Instance.InitGrid();
        }

        /// <summary>
        ///     Replaces/sets cells in <see cref="Grid"/> with new ones by coordinates in
        ///     its <see cref="Grid.Box">box</see>.
        ///     The combinations are guaranteed to be appropriate for cells logic as in
        ///     <see cref="Generate">first time generation func</see>.
        /// </summary>
        /// <param name="coordinates">
        ///     Coordinates of cells in Grid box that are to be replaced.
        /// </param>
        /// <exception cref="OperationCanceledException">
        ///     No possible appropriate variants of replacement found or
        ///     finding one was taking too long (see other exception).
        /// </exception>
        /// <exception cref="WarningException">
        ///     The function only checks 10000 variants of cells combination.
        ///     It skips to choosing one of them after reaching that limit.
        /// </exception>
        public void ReplaceCellsByCoordinates(List<(int, int)> coordinates)
        {
            const int maxTries = 1000;
            const int successVariantsToCollect = 20;

            var cellTypes = Player.Data.cells.ToArray();
            var successVariants = new List<Cell[]>();

            for (var tries = 0;
                 tries < maxTries && successVariants.Count < successVariantsToCollect;
                 tries++)
            {
                var variant = new Cell[coordinates.Count];
                for (var i = 0; i < variant.Length; i++)
                    variant[i] = cellTypes[Random.Range(0, cellTypes.Length)];

                ApplyVariant(variant, coordinates);

                if (BoxIsStable) successVariants.Add(variant);
            }

            if (successVariants.Count == 0)
                throw new OperationCanceledException("Grid refill fail");


            var chosenVariant = Tools.Random.RandomChoose(successVariants);

            ApplyVariant(chosenVariant, coordinates);

            Grid.Instance.InitGrid();
        }

        private static void ApplyVariant(IReadOnlyList<Cell> variant,
            IReadOnlyList<(int, int)> coordinates)
        {
            for (var i = 0; i < coordinates.Count; i++)
                Grid.Instance.SetCell(CellPool.Instance.Acquire(variant[i]),
                    coordinates[i].Item1, coordinates[i].Item2);
        }

        public Cell CellToShuffleWith(Cell cell)
        {
            var successVariants = new List<(int, int)>();

            foreach (var y in Enumerable.Range(0, Grid.Instance.sizeY))
            {
                foreach (var x in Enumerable.Range(0, Grid.Instance.sizeX))
                {
                    if (!Grid.Instance.Box[y, x].IsInGridBox || Grid.Instance.Box[y, x].IsSameType(cell)) continue;
                    
                    var second = Grid.Instance.Box[y, x];
                    Grid.Instance.SwitchCellsMuted(cell, second);
                    if (BoxIsStable)
                        successVariants.Add((y, x));
                    Grid.Instance.SwitchCellsMuted(cell, second);
                }
            }

            if (successVariants.Count == 0)
            {
                throw new OperationCanceledException("Shuffle fail");
            }
            
            var chosenVariant = Tools.Random.RandomChoose(successVariants);

            return Grid.Instance.Box[chosenVariant.Item1, chosenVariant.Item2];
        }
    }
}