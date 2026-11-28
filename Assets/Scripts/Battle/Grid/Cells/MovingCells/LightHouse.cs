using System;
using System.Collections.Generic;
using System.Linq;
using Battle.Modifiers;
using Other;
using UnityEngine;

namespace Battle.Grid.Cells.MovingCells
{
    public class LightHouse : MovingCell
    {
        [SerializeField] private int count;
        [SerializeField] private int xBonus;

        private readonly Dictionary<IModifierAble, int> _givenBonuses = new();

        private List<Cell> _currentNeighbours = new();

        private int XBonus =>
            Grid.Instance.GetCellNeighbours(this)
                .Exists(cell => cell != this && cell.IsSameType(this))
                ? xBonus
                : xBonus * xBonus;

        public override string Description =>
            descriptionKeyRef.Value.IndexErrorProtectedFormat(count, xBonus);

        public void OnEnable()
        {
            if (Grid.Instance == null) return;

            Grid.Instance.OnChanged += UpdateNeighbours;

            UpdateNeighbours();
        }

        public void OnDisable()
        {
            if (Grid.Instance != null)
                Grid.Instance.OnChanged -= UpdateNeighbours;
        }

        private void UpdateNeighbours()
        {
            List<Cell> neighbours;
            try
            {
                neighbours = Grid.Instance.GetCellNeighbours(this);
            }
            catch (InvalidOperationException)
            {
                // The cell is not placed in the grid yet (e.g. pool instantiation).
                return;
            }

            var oldNeighbours =
                _currentNeighbours.Where(cell => !neighbours.Contains(cell));
            var newNeighbours =
                neighbours.Where(cell => !_currentNeighbours.Contains(cell));

            GiveBonus(newNeighbours);
            DeleteBonus(oldNeighbours);

            _currentNeighbours = neighbours.ToList();
        }

        private void GiveBonus(IEnumerable<Cell> cells)
        {
            foreach (var cell in cells.OfType<IModifierAble>())
            {
                _givenBonuses.Add(cell, cell.Value * (XBonus - 1));
                cell.Modifiers.Add(new AddIntMod(cell.Value * (XBonus - 1)));
            }
        }

        private void DeleteBonus(IEnumerable<Cell> cells)
        {
            foreach (var cell in cells.OfType<IModifierAble>())
            {
                cell.Modifiers.Add(new AddIntMod(-_givenBonuses[cell]));
                _givenBonuses.Remove(cell);
            }
        }

        public override bool BoxIsStable(Cell[,] box) =>
            Tools.MultiDimToOne(box).Count(IsSameType) == Grid.Instance.Size / 22;

        public override bool IsSameType(Cell other) => other is LightHouse;
    }
}