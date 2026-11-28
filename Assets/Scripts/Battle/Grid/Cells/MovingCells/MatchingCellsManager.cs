using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Battle.Grid.Cells.MovingCells.MatchingCells;
using Battle.Units;
using Other;
using UnityEngine;

namespace Battle.Grid.Cells.MovingCells
{
    public class MatchingCellsManager : MonoBehaviour
    {
        private List<(int, int)> _cellsCoordinates = new();

        private SmartCoroutine _onMoveDoneProcess;
        private List<MatchingCell> _rowedCells;

        public void Start()
        {
            if (_onMoveDoneProcess != null) return;

            _onMoveDoneProcess = new SmartCoroutine(this, ProcessAllCells,
                GetCellsToUse,
                RefillGrid);

            Grid.Instance.OnChanged += Process;
            return;

            void GetCellsToUse()
            {
                _rowedCells = new List<MatchingCell>();
                foreach (var cell in Player.Data.cells.Where(cell => cell is MatchingCell))
                {
                    _rowedCells.AddRange(((MatchingCell)cell).GetCellsToUse());
                }
                _rowedCells = new List<MatchingCell>(new HashSet<MatchingCell>(_rowedCells));
                
                _cellsCoordinates = GetCellsCoordinates();
            }
        }

        private void Process() => BattleFlowManager.Instance.AddProcess(_onMoveDoneProcess.TryRestart());


        private IEnumerator ProcessAllCells()
        {
            // ReSharper disable once ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
            foreach (var cell in _rowedCells) yield return cell.Process();
        }

        private void RefillGrid()
        {
            try
            {
                GridGenerator.Instance.ReplaceCellsByCoordinates(
                    _cellsCoordinates);
            }
            catch (OperationCanceledException)
            {
                // No stable replacement was found; rebuild the whole grid instead
                // of leaving it in the last tried state.
                GridGenerator.Instance.Init();
            }
        }

        private List<(int, int)> GetCellsCoordinates() =>
            _rowedCells.Where(cell => cell is not Battery).Select(cell => Grid.Instance.FindCell(cell)).ToList();
    }
}