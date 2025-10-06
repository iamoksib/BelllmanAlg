using System;
using System.Collections.Generic;
using System.Linq;

namespace Algorhytm
{
    public class Edge
    {
        public string Source { get; set; }
        public string Destination { get; set; }
        public int Weight { get; set; }

        public Edge(string source, string destination, int weight)
        {
            Source = source;
            Destination = destination;
            Weight = weight;
        }
    }

    public class OptimalPolicy
    {
        public string Vertex { get; set; }
        public int Distance { get; set; }
        public string Predecessor { get; set; }
        public string Path { get; set; }
        public string PathWithWeights { get; set; }

        public OptimalPolicy(string vertex, int distance, string predecessor, string path, string pathWithWeights)
        {
            Vertex = vertex;
            Distance = distance;
            Predecessor = predecessor;
            Path = path;
            PathWithWeights = pathWithWeights;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Алгоритм Беллмана");
            
            var edges = new List<Edge>
            {
                new Edge("A", "B", 4),
                new Edge("A", "C", 2),
                new Edge("B", "C", 3),
                new Edge("B", "D", 2),
                new Edge("C", "D", 4),
                new Edge("C", "B", 1)
            };

            var vertices = GetVertices(edges);
            PrintGraphInfo(edges, vertices);

            Console.Write("\nВведите стартовую вершину: ");
            string startVertex = Console.ReadLine().ToUpper();

            if (!vertices.Contains(startVertex))
            {
                Console.WriteLine("Ошибка: вершина не найдена в графе!");
                return;
            }

            Console.Write("Введите конечную вершину (или нажмите Enter для всех вершин): ");
            string targetVertex = Console.ReadLine().ToUpper();

            bool hasTarget = !string.IsNullOrEmpty(targetVertex);
            if (hasTarget && !vertices.Contains(targetVertex))
            {
                Console.WriteLine("Ошибка: конечная вершина не найдена в графе!");
                return;
            }
            
            var policy = RunBellmanWithPolicy(edges, vertices, startVertex);

            //Результаты
            if (hasTarget)
            {
                PrintSingleResult(policy, startVertex, targetVertex);
            }
            else
            {
                PrintAllResults(policy, startVertex);
            }
        }

        static List<string> GetVertices(List<Edge> edges)
        {
            var vertices = new HashSet<string>();
            foreach (var edge in edges)
            {
                vertices.Add(edge.Source);
                vertices.Add(edge.Destination);
            }
            return vertices.ToList();
        }

        static void PrintGraphInfo(List<Edge> edges, List<string> vertices)
        {
            Console.WriteLine("\nГраф:");
            foreach (var edge in edges)
            {
                Console.WriteLine($"  {edge.Source} -> {edge.Destination} (вес: {edge.Weight})");
            }
            Console.WriteLine($"Вершины: {string.Join(", ", vertices)}");
        }

        static List<OptimalPolicy> RunBellmanWithPolicy(
            List<Edge> edges, List<string> vertices, string startVertex)
        {
            var distances = new Dictionary<string, int>();
            var predecessors = new Dictionary<string, string>();

            // Инициализация
            foreach (var vertex in vertices)
            {
                distances[vertex] = int.MaxValue;
                predecessors[vertex] = null;
            }
            distances[startVertex] = 0;

            // Основной алгоритм
            for (int i = 1; i < vertices.Count; i++)
            {
                bool updated = false;

                foreach (var edge in edges)
                {
                    if (distances[edge.Source] != int.MaxValue)
                    {
                        int newDist = distances[edge.Source] + edge.Weight;
                        if (newDist < distances[edge.Destination])
                        {
                            distances[edge.Destination] = newDist;
                            predecessors[edge.Destination] = edge.Source;
                            updated = true;
                        }
                    }
                }

                if (!updated) break;
            }

            // Объекты оптимальной политики
            return CreateOptimalPolicy(edges, distances, predecessors, startVertex);
        }

        static List<OptimalPolicy> CreateOptimalPolicy(
            List<Edge> edges,
            Dictionary<string, int> distances,
            Dictionary<string, string> predecessors,
            string startVertex)
        {
            var policy = new List<OptimalPolicy>();

            foreach (var vertex in distances.Keys)
            {
                string path = GetPath(vertex, predecessors, startVertex);
                string pathWithWeights = GetPathWithWeights(edges, vertex, predecessors, startVertex);
                string pred = predecessors[vertex] ?? "-";
                
                policy.Add(new OptimalPolicy(vertex, distances[vertex], pred, path, pathWithWeights));
            }

            return policy;
        }

        static void PrintAllResults(List<OptimalPolicy> policy, string startVertex)
        {
            Console.WriteLine("\nОптимальная политика");
            Console.WriteLine("Вершина (Расстояние) | Предшественник | Путь");

            foreach (var p in policy.Where(p => p.Vertex != startVertex).OrderBy(p => p.Vertex))
            {
                if (p.Distance == int.MaxValue)
                {
                    Console.WriteLine($"{p.Vertex} -> Недостижима | - | -");
                }
                else
                {
                    Console.WriteLine($"{p.Vertex} ({p.Distance}) | {p.Predecessor} | {p.Path}");
                }
            }

            // Вывод путей с весами
            Console.WriteLine("\nПути с весами:");
            foreach (var p in policy.Where(p => p.Vertex != startVertex && p.Distance != int.MaxValue).OrderBy(p => p.Vertex))
            {
                Console.WriteLine($"В {p.Vertex}: {p.PathWithWeights} = {p.Distance}");
            }
        }

        static void PrintSingleResult(List<OptimalPolicy> policy, string startVertex, string targetVertex)
        {
            var targetPolicy = policy.FirstOrDefault(p => p.Vertex == targetVertex);
            
            if (targetPolicy == null || targetPolicy.Distance == int.MaxValue)
            {
                Console.WriteLine($"Вершина {targetVertex} недостижима из {startVertex}!");
                return;
            }

            Console.WriteLine($"\nПолитика для вершины {targetVertex}");
            Console.WriteLine($"Расстояние: {targetPolicy.Distance}");
            Console.WriteLine($"Предшественник: {targetPolicy.Predecessor}");
            Console.WriteLine($"Полный путь: {targetPolicy.Path}");
            Console.WriteLine($"Путь с весами: {targetPolicy.PathWithWeights} = {targetPolicy.Distance}");
        }

        static string GetPath(string target, Dictionary<string, string> predecessors, string start)
        {
            var path = new List<string>();
            string current = target;

            while (current != null)
            {
                path.Insert(0, current);
                current = predecessors[current];
            }

            return string.Join(" -> ", path);
        }

        static string GetPathWithWeights(List<Edge> edges, string target, Dictionary<string, string> predecessors, string start)
        {
            var path = new List<string>();
            string current = target;

            // Собираем путь в обратном порядке
            while (current != null)
            {
                path.Insert(0, current);
                current = predecessors[current];
            }

            // Формируем путь с весами
            var pathWithWeights = new List<string>();
            for (int i = 0; i < path.Count - 1; i++)
            {
                string from = path[i];
                string to = path[i + 1];
                
                // Находим вес ребра
                var edge = edges.FirstOrDefault(e => e.Source == from && e.Destination == to);
                int weight = edge?.Weight ?? 0;
                
                pathWithWeights.Add($"{from}({weight})");
            }
            pathWithWeights.Add(path[path.Count - 1]);

            return string.Join("->", pathWithWeights);
        }

        static void SavePolicy(List<OptimalPolicy> policy, string startVertex)
        {
            Console.WriteLine($"   Всего записей: {policy.Count}");       
        }
    }
}