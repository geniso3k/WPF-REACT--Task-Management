using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;

namespace DesktopHost
{
    internal class TasksService
    {
        private readonly string path = "data/tasks.json";
       
        public List<TaskItem> LoadTasks()
        {
            if (!File.Exists(path)) return new();
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();

        }
        public void addTasks(string texte)
        {
            var tasks = LoadTasks();
            var newTask = new TaskItem
            {
                Id = tasks.Count + 1,
                Title = texte
            };

            tasks.Add(newTask);

            var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }

        public void DeleteTask(string oldid)
        {

            var id = int.Parse(oldid);
            var tasks = LoadTasks();

            // supprimer la tâche avec l'id correspondant
            tasks.RemoveAll(t => t.Id == id);

            // sauvegarder le fichier
            var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(path, json);
        }

    }
}
