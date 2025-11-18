using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using ArbolesBinariosWebApp;

namespace ArbolesBinariosWebApp.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public int? Value { get; set; }

        [BindProperty]
        public int Operation { get; set; }

        public string Message { get; private set; } = "Bienvenido! Inserte un valor para comenzar.";
        public List<int> TreeData { get; private set; } = new List<int>();

        private BinarySearchTree GetTreeFromSession()
        {
            var tree = new BinarySearchTree();
            var valuesJson = HttpContext.Session.GetString("TreeValues");
            if (!string.IsNullOrEmpty(valuesJson))
            {
                var values = JsonSerializer.Deserialize<List<int>>(valuesJson);
                if (values != null)
                {
                    foreach (var val in values)
                    {
                        tree.Insert(val);
                    }
                }
            }
            return tree;
        }

        private void SaveTreeToSession(BinarySearchTree tree)
        {
            var values = tree.InOrderTraversal(); // Store in-order to rebuild consistently
            var valuesJson = JsonSerializer.Serialize(values);
            HttpContext.Session.SetString("TreeValues", valuesJson);
        }
        
        private void UpdateAndSaveTree(List<int> values)
        {
            var valuesJson = JsonSerializer.Serialize(values);
            HttpContext.Session.SetString("TreeValues", valuesJson);
            TreeData = values;
        }


        public void OnGet()
        {
            var tree = GetTreeFromSession();
            TreeData = tree.InOrderTraversal();
            if (!TreeData.Any())
            {
                 Message = "Árbol vacío. Inserte un valor para comenzar.";
            }
            else
            {
                Message = "Árbol cargado desde la sesión.";
            }
        }

        public IActionResult OnPost()
        {
            var tree = GetTreeFromSession();

            switch (Operation)
            {
                case 1: // Insertar
                    if (Value.HasValue)
                    {
                        tree.Insert(Value.Value);
                        SaveTreeToSession(tree);
                        Message = $"Valor {Value.Value} insertado.";
                    }
                    else
                    {
                        Message = "Por favor, ingrese un valor para insertar.";
                    }
                    break;
                case 2: // Buscar
                    if (Value.HasValue)
                    {
                        bool found = tree.Search(Value.Value);
                        Message = found ? $"El valor {Value.Value} SÍ se encontró." : $"El valor {Value.Value} NO se encontró.";
                    }
                    else
                    {
                        Message = "Por favor, ingrese un valor para buscar.";
                    }
                    break;
                case 3: // Borrar
                    if (Value.HasValue)
                    {
                        tree.Delete(Value.Value);
                        SaveTreeToSession(tree);
                        Message = $"Valor {Value.Value} eliminado (si existía).";
                    }
                    else
                    {
                        Message = "Por favor, ingrese un valor para eliminar.";
                    }
                    break;
                case 4: // Recorrido Inorden
                    TreeData = tree.InOrderTraversal();
                    Message = "Recorrido Inorden (de menor a mayor).";
                    break;
                case 5: // Recorrido Preorden
                    TreeData = tree.PreOrderTraversal();
                    Message = "Recorrido Preorden.";
                    break;
                case 6: // Recorrido Postorden
                    TreeData = tree.PostOrderTraversal();
                    Message = "Recorrido Postorden.";
                    break;
                case 7: // Recorrido Amplitud (BFS)
                    TreeData = tree.BreadthFirstTraversal();
                    Message = "Recorrido por Amplitud (BFS).";
                    break;
                case 8: // Altura del Árbol
                    int height = tree.GetHeight();
                    Message = $"La altura del árbol es: {height}.";
                    break;
                case 9: // Nivel de un Nodo
                     if (Value.HasValue)
                    {
                        int level = tree.GetNodeLevel(Value.Value);
                        Message = level != -1 ? $"El nivel del nodo {Value.Value} es: {level}." : $"El nodo {Value.Value} no se encontró.";
                    }
                    else
                    {
                        Message = "Por favor, ingrese un valor para encontrar su nivel.";
                    }
                    break;
                case 10: // Imprimir (usa Inorden)
                    TreeData = tree.InOrderTraversal();
                    Message = "Elementos del árbol (Inorden).";
                    break;
                case 11: // Contar Nodos
                    int count = tree.CountNodes();
                    Message = $"El número total de nodos es: {count}.";
                    break;
                case 12: // Encontrar Máximo
                    int? max = tree.FindMaximum();
                    Message = max.HasValue ? $"El valor máximo en el árbol es: {max.Value}." : "El árbol está vacío.";
                    break;
                case 13: // Limpiar Árbol
                    HttpContext.Session.Clear();
                    tree = new BinarySearchTree();
                    Message = "El árbol ha sido limpiado.";
                    break;
            }

            if (TreeData.Count == 0 && Operation != 4 && Operation != 5 && Operation != 6 && Operation != 7 && Operation != 10)
            {
                TreeData = tree.InOrderTraversal();
            }

            return Page();
        }
    }
}