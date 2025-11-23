using HRManagement.DAL; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace HRManagement.BLL
{
    public class PositionService
    {
        private readonly FileStorageService<Position> _storage;
        private readonly List<Position> _positions;
        private const string FILE_PATH = "positions.json";
        private int _nextId;

        public PositionService()
        {
            _storage = new FileStorageService<Position>();
            _positions = _storage.Load(FILE_PATH);
            _nextId = (_positions.Count > 0) ? _positions.Max(p => p.Id) + 1 : 1;
        }

        public void SaveChanges()
        {
            _storage.Save(FILE_PATH, _positions);
        }

        public List<Position> GetAllPositions()
        {
            return new List<Position>(_positions);
        }

        public Position GetPositionById(int id)
        {
            var pos = _positions.FirstOrDefault(p => p.Id == id);
            if (pos == null)
            {
                throw new PositionNotFoundException($"Position with ID {id} not found.");
            }
            return pos;
        }

        public void AddPosition(Position position)
        {
            if (position == null) throw new ArgumentNullException(nameof(position));
            position.Id = _nextId++;
            _positions.Add(position);
        }

        public void UpdatePosition(Position updatedPosition)
        {
            var existing = GetPositionById(updatedPosition.Id);
            existing.Name = updatedPosition.Name;
            existing.BaseSalary = updatedPosition.BaseSalary;
            existing.MonthlyWorkingHours = updatedPosition.MonthlyWorkingHours;
        }

        public List<Position> GetMostAttractivePositions(int count)
        {
            return _positions
                .OrderByDescending(p => (p.MonthlyWorkingHours > 0) ? (p.BaseSalary / p.MonthlyWorkingHours) : 0)
                .Take(count)
                .ToList();
        }

        public List<Position> SearchPositions(string keyword)
        {
            string lowerKeyword = keyword.ToLower();
            return _positions
                .Where(p => p.Name.ToLower().Contains(lowerKeyword))
                .ToList();
        }
    }
}