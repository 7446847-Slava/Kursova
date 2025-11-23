using HRManagement.DAL; 
using System;
using System.Collections.Generic;
using System.Linq;

namespace HRManagement.BLL
{
    public class ProjectService
    {
        private readonly FileStorageService<Project> _storage;
        private readonly List<Project> _projects;
        private const string FILE_PATH = "projects.json";
        private int _nextId;

        public ProjectService()
        {
            _storage = new FileStorageService<Project>();
            _projects = _storage.Load(FILE_PATH);
            _nextId = (_projects.Count > 0) ? _projects.Max(p => p.Id) + 1 : 1;
        }
        
        public void SaveChanges()
        {
            _storage.Save(FILE_PATH, _projects);
        }

        public void AddProject(Project project)
        {
            if (project == null) throw new ArgumentNullException(nameof(project));
            project.Id = _nextId++;
            _projects.Add(project);
        }

        public List<Project> GetAllProjects()
        {
            return new List<Project>(_projects);
        }

        public Project GetProjectById(int id)
        {
            var project = _projects.FirstOrDefault(p => p.Id == id);
            if (project == null)
            {
                throw new ProjectNotFoundException($"Проект з ID {id} не знайдено.");
            }
            return project;
        }
        
        public List<Project> SearchProjects(string keyword)
        {
            string lowerKeyword = keyword.ToLower();
            return _projects
                .Where(p => p.Name.ToLower().Contains(lowerKeyword))
                .ToList();
        }
    }
}